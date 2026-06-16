#!/usr/bin/env bash
# Vector — автономный запуск из исходников (без утраченного Auth и приватных образов).
# Проверено на Ubuntu 24.04. НЕ для production (режим VECTOR_STANDALONE_STUB=1 = супер-админ).
#
# Требуется рядом репозиторий Vector-packages (приватные пакеты meistersoft.*/@meistersoft).
# Настройте путь:  VECTOR_PACKAGES=/путь/к/Vector-packages/packages-master ./run-standalone.sh
set -euo pipefail

ROOT="$(cd "$(dirname "$0")" && pwd)"                 # .../Vector-vector-master/vector-master
VECTOR_PACKAGES="${VECTOR_PACKAGES:-$ROOT/../../Vector-packages-master/packages-master}"
WORK="${WORK:-/tmp/vector-standalone}"
PUB="$WORK/webapi"; PGDATA="$WORK/pgdata"; MINIO_DATA="$WORK/minio"; SSL="$WORK/ssl11"
mkdir -p "$WORK"
log(){ echo -e "\n=== $* ==="; }

# ---------- 0. toolchain ----------
log "Проверка инструментов"
command -v dotnet >/dev/null || { echo "Поставьте .NET 8 SDK: sudo apt-get install -y dotnet-sdk-8.0"; exit 1; }
NODE=/opt/node14/bin/node
if [ ! -x "$NODE" ]; then
  log "Скачиваю Node 14"; curl -sSL https://nodejs.org/dist/v14.21.3/node-v14.21.3-linux-x64.tar.xz -o "$WORK/n14.tar.xz"
  sudo mkdir -p /opt/node14 && sudo tar -xJf "$WORK/n14.tar.xz" -C /opt/node14 --strip-components=1
fi
export PATH=/opt/node14/bin:$PATH
if [ ! -f "$SSL/usr/lib/x86_64-linux-gnu/libssl.so.1.1" ]; then
  log "Скачиваю libssl1.1 (нужен рантайму .NET Core 2.2)"
  curl -sSL http://archive.ubuntu.com/ubuntu/pool/main/o/openssl/libssl1.1_1.1.1f-1ubuntu2_amd64.deb -o "$WORK/libssl.deb"
  rm -rf "$SSL" && dpkg-deb -x "$WORK/libssl.deb" "$SSL"
fi
MINIO=/usr/local/bin/minio
[ -x "$MINIO" ] || { log "Скачиваю MinIO"; sudo curl -sSL https://dl.min.io/server/minio/release/linux-amd64/minio -o "$MINIO"; sudo chmod +x "$MINIO"; }

# ---------- 1. PostgreSQL ----------
log "PostgreSQL (vectordb / zeus)"
PGBIN="$(ls -d /usr/lib/postgresql/*/bin 2>/dev/null | sort -V | tail -1)"
id postgres >/dev/null 2>&1 || sudo useradd -m postgres
if [ ! -f "$PGDATA/PG_VERSION" ]; then
  sudo mkdir -p "$PGDATA" && sudo chown postgres "$PGDATA"
  sudo -u postgres "$PGBIN/initdb" -D "$PGDATA" -U postgres --auth-local=trust --auth-host=trust -E UTF8
  echo "listen_addresses='127.0.0.1'" | sudo tee -a "$PGDATA/postgresql.conf" >/dev/null
fi
sudo -u postgres "$PGBIN/pg_ctl" -D "$PGDATA" -l "$WORK/pg.log" -w start 2>/dev/null || true
psql -h 127.0.0.1 -U postgres -tc "SELECT 1 FROM pg_roles WHERE rolname='zeus'" | grep -q 1 || \
  psql -h 127.0.0.1 -U postgres -c "CREATE ROLE zeus LOGIN PASSWORD 'Zaq123456' SUPERUSER;"
psql -h 127.0.0.1 -U postgres -tc "SELECT 1 FROM pg_database WHERE datname='vectordb'" | grep -q 1 || \
  psql -h 127.0.0.1 -U postgres -c "CREATE DATABASE vectordb OWNER zeus;"

# ---------- 2. Redis + MinIO ----------
log "Redis + MinIO"
pgrep -x redis-server >/dev/null || redis-server --daemonize yes --bind 127.0.0.1 --port 6379
pgrep -f "minio server" >/dev/null || MINIO_ROOT_USER=apiAccessKey MINIO_ROOT_PASSWORD=apiSecretKey \
  "$MINIO" server "$MINIO_DATA" --address 127.0.0.1:9000 --console-address 127.0.0.1:9001 >"$WORK/minio.log" 2>&1 &

# ---------- 3. Backend (Vector WebApi) ----------
log "Сборка WebApi (self-contained .NET Core 2.2)"
cat > "$ROOT/src/backend/nuget.config" <<XML
<?xml version="1.0"?><configuration><packageSources><clear/>
<add key="nuget.org" value="https://api.nuget.org/v3/index.json"/>
<add key="vector-local" value="$VECTOR_PACKAGES/nuget"/>
</packageSources></configuration>
XML
( cd "$ROOT/src/backend" && dotnet publish MeisterSoft.Vector.Api/MeisterSoft.Vector.Api.csproj \
    -c Debug -r linux-x64 --self-contained true -p:RuntimeFrameworkVersion=2.2.8 -o "$PUB" )
log "Запуск WebApi на :8081 (standalone-stub)"
( cd "$PUB"
  export LD_LIBRARY_PATH="$SSL/usr/lib/x86_64-linux-gnu:$PUB"
  export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://0.0.0.0:8081
  export DB_CONNECTION_STRING="User ID=zeus;Password=Zaq123456;Server=127.0.0.1;Port=5432;Database=vectordb;Pooling=true"
  export API_MINIO_URL="http://127.0.0.1:9000" API_MINIO_BUCKET_NAME="files" API_MINIO_ACCESS_KEY="apiAccessKey" API_MINIO_SECRET_KEY="apiSecretKey"
  export Audience="http://frontend" Issuer="http://webapi" VECTOR_STANDALONE_STUB=1
  ./MeisterSoft.Vector.Api >"$WORK/webapi.log" 2>&1 & )
echo "WebApi log: $WORK/webapi.log  ·  Swagger: http://localhost:8081/swagger"

# ---------- 4. Frontend (Angular) ----------
log "Сборка фронтенда (Angular 9, Node 14)"
mkdir -p "$ROOT/packages/npm/@meistersoft"
cp -rn "$VECTOR_PACKAGES"/npm/@meistersoft/* "$ROOT/packages/npm/@meistersoft/" 2>/dev/null || true
( cd "$ROOT/src/frontend" && yarn install --network-timeout 600000 )
log "Запуск UI на :4200"
( cd "$ROOT/src/frontend" && node_modules/.bin/ng serve --host 0.0.0.0 --port 4200 \
    --proxy-config proxy.conf.json --disable-host-check )

echo "Открой http://localhost:4200 и войди ЛЮБЫМ логином/паролем (например admin/admin)."
