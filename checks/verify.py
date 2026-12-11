"""Run against a fresh local test app. Uses only the Python standard library."""
import concurrent.futures
from html.parser import HTMLParser
from http.cookiejar import CookieJar
import os
import sqlite3
import ssl
from urllib.error import HTTPError
from urllib.parse import urlencode, urlsplit
from urllib.request import (
    build_opener, HTTPCookieProcessor, HTTPRedirectHandler, HTTPSHandler, Request,
)


class FormTokens(HTMLParser):
    token = None

    def handle_starttag(self, tag, attributes):
        attrs = dict(attributes)
        if tag == "input" and attrs.get("name") == "__RequestVerificationToken":
            self.token = attrs["value"]


class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


class Browser:
    def __init__(self):
        self.client = build_opener(
            HTTPCookieProcessor(CookieJar()), NoRedirect(),
            HTTPSHandler(context=ssl.create_default_context(cafile=os.environ.get("SERC_TEST_CA"))),
        )

    def send(self, path, values=None):
        data = None if values is None else urlencode(values).encode()
        request = Request(os.environ["SERC_TEST_URL"].rstrip("/") + path, data=data)
        try:
            response = self.client.open(request, timeout=15)
        except HTTPError as error:
            response = error
        with response:
            return response.status, response.headers, response.read().decode()

    def form(self, path, values, source=None):
        status, _, page = self.send(source or path)
        assert status == 200, (path, status)
        parser = FormTokens()
        parser.feed(page)
        assert parser.token, path
        return self.send(path, {**values, "__RequestVerificationToken": parser.token})


def sign_in(browser, username, password):
    return browser.form("/SignIn", {"Input.Username": username, "Input.Password": password})


def register(browser, username, password):
    status, headers, _ = browser.form(
        "/Register", {"Input.Username": username, "Input.Password": password}
    )
    assert status == 302 and headers["Location"] == "/SignIn"


def request(item, name, note=""):
    return {"Input.EquipmentId": item, "Input.BorrowerName": name, "Input.Note": note}


def database_rows(sql):
    with sqlite3.connect(os.environ["SERC_TEST_DB"]) as database:
        return database.execute(sql).fetchall()


def main():
    visitor, Jamie, Alex, staff = (Browser() for _ in range(4))
    password = os.environ["SERC_TEST_BORROWER_PASSWORD"]
    assert "Digital camera" in visitor.send("/")[2]
    status, headers, _ = visitor.send("/Requests")
    assert status == 302 and urlsplit(headers["Location"]).path == "/SignIn"
    assert visitor.send("/Staff")[0] == 302

    register(Jamie, "demo-jamie", password)
    register(Alex, "demo-alex", password)
    status, headers, _ = sign_in(Jamie, "demo-jamie", password)
    assert status == 302 and headers["Location"] == "/Requests"
    auth_cookie = next(cookie for cookie in headers.get_all("Set-Cookie") if cookie.startswith("__Host-SercLoans="))
    for attribute in ("; secure", "; httponly", "; samesite=lax", "; path=/"):
        assert attribute in auth_cookie.lower()
    assert sign_in(Alex, "demo-alex", password)[0] == 302
    assert urlsplit(Jamie.send("/Staff")[1]["Location"]).path == "/Denied"
    assert Jamie.send("/Denied")[0] == 403

    assert Jamie.form("/Requests", request(99, "Jamie O'Neill"))[0] == 200
    assert Jamie.form("/Requests", request(2, "   "))[0] == 200
    assert Jamie.send("/Requests", request(1, "Jamie O'Neill"))[0] == 400
    assert database_rows('SELECT Id FROM "Requests"') == []

    assert Jamie.form("/Requests", request(1, "Jamie O'Neill", "<b>Jamie</b>"))[0] == 302
    assert Alex.form("/Requests", request(1, "Alex Morgan"))[0] == 302
    assert Alex.form("/Requests", request(2, "Alex Morgan"))[0] == 302
    assert Alex.send("/Requests?id=1")[0] == 404
    assert Jamie.send("/Requests?id=1")[0] == 200
    status, headers, _ = Jamie.form("/Staff?handler=Approve", {"id": 1}, "/Requests")
    assert status == 302 and urlsplit(headers["Location"]).path == "/Denied"
    assert database_rows('SELECT Id FROM "Loans"') == []

    staff_user = os.environ["Loans__StaffUser"]
    staff_password = os.environ["Loans__StaffPassword"]
    assert sign_in(staff, staff_user, staff_password)[1]["Location"] == "/Staff"
    staff_page = staff.send("/Staff")[2]
    assert "&lt;b&gt;Jamie&lt;/b&gt;" in staff_page
    assert "<b>Jamie</b>" not in staff_page
    assert "Jamie O&#x27;Neill" in staff_page
    assert database_rows('SELECT BorrowerName FROM "Requests" WHERE Id = 1') == [("Jamie O'Neill",)]

    assert staff.form("/Staff?handler=Approve", {"id": 1}, "/Staff")[0] == 302
    assert staff.form("/Staff?handler=Approve", {"id": 2}, "/Staff")[0] == 302
    assert "The request is still pending." in staff.send("/Staff")[2]
    assert database_rows('SELECT Status FROM "Requests" WHERE Id = 2') == [("Pending",)]
    assert "Digital camera" not in visitor.send("/")[2]
    assert "Jamie" not in visitor.send("/")[2]

    assert staff.form("/Staff?handler=Decline", {"id": 3}, "/Staff")[0] == 302
    assert "Declined" in Alex.send("/Requests?id=3")[2]
    assert staff.form("/Staff?handler=Return", {"id": 1}, "/Staff")[0] == 302
    assert "Returned" in Jamie.send("/Requests?id=1")[2]
    assert "Digital camera" in visitor.send("/")[2]
    assert staff.form("/Staff?handler=Approve", {"id": 2}, "/Staff")[0] == 302
    assert database_rows('SELECT RequestId, ReturnedAt IS NULL FROM "Loans" ORDER BY Id') == [(1, 0), (2, 1)]

    assert Jamie.form("/Requests", request(2, "Jamie O'Neill"))[0] == 302
    assert Alex.form("/Requests", request(2, "Alex Morgan"))[0] == 302
    staff_two = Browser()
    assert sign_in(staff_two, staff_user, staff_password)[0] == 302
    with concurrent.futures.ThreadPoolExecutor() as pool:
        jobs = [
            pool.submit(browser.form, "/Staff?handler=Approve", {"id": item}, "/Staff")
            for browser, item in ((staff, 4), (staff_two, 5))
        ]
        assert all(job.result()[0] == 302 for job in jobs)
    assert database_rows('SELECT COUNT(*) FROM "Loans" WHERE EquipmentId = 2 AND ReturnedAt IS NULL') == [(1,)]
    assert database_rows('SELECT Status FROM "Requests" WHERE Id IN (4, 5) ORDER BY Status') == [
        ("Approved",), ("Pending",)
    ]

    assert Jamie.form("/SignOut", {}, "/Requests")[0] == 302
    assert urlsplit(Jamie.send("/Requests")[1]["Location"]).path == "/SignIn"
    for _ in range(5):
        assert "Sign-in failed" in sign_in(Jamie, "demo-jamie", password + "-wrong")[2]
    assert "Sign-in failed" in sign_in(Jamie, "demo-jamie", password)[2]
    assert database_rows('SELECT COUNT(*) FROM "AspNetUsers" WHERE LockoutEnd IS NOT NULL') == [(1,)]
    print("Passed: public access, registration, borrower ownership, staff access, validation,")
    print("antiforgery, parameter binding, output encoding, cookie settings, sign-out,")
    print("login lockout, approval rollback, concurrent approval, decline, and return.")


if __name__ == "__main__":
    main()
