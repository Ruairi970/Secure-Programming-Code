#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
test_dir=$(mktemp -d)
app_pid=
cleanup() {
    if [[ -n "$app_pid" ]]; then kill "$app_pid" 2>/dev/null || true; wait "$app_pid" 2>/dev/null || true; fi
    rm -rf "$test_dir"
}
trap cleanup EXIT

dotnet build
openssl req -x509 -newkey rsa:2048 -nodes -days 1 -subj /CN=localhost \
    -addext subjectAltName=DNS:localhost -keyout "$test_dir/key.pem" -out "$test_dir/cert.pem" 2>/dev/null
export SERC_TEST_CA="$test_dir/cert.pem"
export SERC_TEST_DB="$test_dir/data/loans.db"
export SERC_TEST_URL="https://localhost:${SERC_TEST_PORT:-7443}"
export Loans__DataPath="$test_dir/data"
export Loans__StaffUser="demo-staff"
export Loans__StaffPassword="Aa1!$(openssl rand -hex 16)"
export SERC_TEST_BORROWER_PASSWORD="Aa1!$(openssl rand -hex 16)"
export ASPNETCORE_URLS="$SERC_TEST_URL"
export ASPNETCORE_Kestrel__Certificates__Default__Path="$test_dir/cert.pem"
export ASPNETCORE_Kestrel__Certificates__Default__KeyPath="$test_dir/key.pem"
export Logging__LogLevel__Default=Warning

start_app() {
    dotnet bin/Debug/net8.0/EquipmentLoans.dll > "$test_dir/app.log" 2>&1 &
    app_pid=$!
    for _ in {1..50}; do
        if curl -fsS --cacert "$SERC_TEST_CA" "$SERC_TEST_URL/" >/dev/null 2>&1; then return; fi
        sleep .2
    done
    cat "$test_dir/app.log"
    return 1
}

start_app
if ! python3 checks/verify.py; then
    cat "$test_dir/app.log"
    exit 1
fi
kill "$app_pid"
wait "$app_pid" 2>/dev/null || true
app_pid=
start_app
python3 - <<'PY'
import os
import sqlite3

with sqlite3.connect(os.environ["SERC_TEST_DB"]) as database:
    assert database.execute('SELECT Count(*) FROM "Loans"').fetchone() == (3,)
    assert database.execute('SELECT Count(*) FROM "AspNetUsers"').fetchone() == (3,)
print("Passed: loans and accounts survived an app restart.")
PY
