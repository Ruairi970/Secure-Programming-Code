#!/bin/sh
set -eu
umask 077
mkdir -p /var/lib/serc
chown app:app /var/lib/serc
chmod 700 /var/lib/serc
exec setpriv --reuid=app --regid=app --init-groups -- dotnet /app/EquipmentLoans.dll
