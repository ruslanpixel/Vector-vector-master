# Vector — автономный запуск (standalone bring-up)

Этот режим позволяет поднять **основной Vector целиком из исходников**, без утраченных
приватных образов (`docker.meistersoft.ru`) и без сервиса аутентификации Auth (его
исходник в репозиториях — только декомпилят, который не пересобирается достоверно).

В режиме `VECTOR_STANDALONE_STUB=1` бэкенд:
- логинит **любого** пользователя как супер-админа (все роли + все права);
- сам выпускает JWT (подписывает собственным ключом валидации);
- пропускает стартовые шаги, которые ходили в Auth/License.

> ⚠️ **Только для локального запуска/демо/восстановления, НЕ для production.**
> Реальная аутентификация/авторизация требует рабочего сервиса Auth.

---

## Архитектура поднятого стенда

```
Браузер ──► Frontend (Angular 9, :4200) ──/api──► Vector WebApi (.NET Core 2.2, :8081)
                                                        │
                                          PostgreSQL :5432 · MinIO :9000 · Redis :6379
```

## Предусловия (Ubuntu 24.04, проверено)

- **.NET 8 SDK** — `sudo apt-get install -y dotnet-sdk-8.0` (собирает netcoreapp2.2 + восстанавливает рантайм 2.2 self-contained).
- **Node 14** — `https://nodejs.org/dist/v14.21.3/` (Angular 9; на Node ≥17 нужен `--openssl-legacy-provider`).
- **PostgreSQL 16**, **Redis**, **MinIO** (бинарь `https://dl.min.io/server/minio/release/linux-amd64/minio`).
- **libssl1.1** — рантайму .NET Core 2.2 нужен OpenSSL 1.1 (на 24.04 только OpenSSL 3):
  `http://archive.ubuntu.com/ubuntu/pool/main/o/openssl/libssl1.1_1.1.1f-1ubuntu2_amd64.deb` → распаковать и добавить в `LD_LIBRARY_PATH`.
- Приватные NuGet-пакеты `meistersoft.*` (репозиторий **Vector-packages**) — как локальный NuGet-фид.
- Приватные npm-пакеты `@meistersoft/*` (там же) — положить в `packages/npm/@meistersoft/`.

Удобный автоматический скрипт: **`./run-standalone.sh`** (в этой папке).

## Запуск вручную

### 1. Инфраструктура
```bash
# PostgreSQL: создать БД vectordb / роль zeus (пароль Zaq123456) — см. .env
createdb vectordb ; psql -c "CREATE ROLE zeus LOGIN PASSWORD 'Zaq123456' SUPERUSER;"
# Redis:
redis-server --daemonize yes
# MinIO (ключи как в docker-compose.yml: apiAccessKey/apiSecretKey):
MINIO_ROOT_USER=apiAccessKey MINIO_ROOT_PASSWORD=apiSecretKey minio server /tmp/minio-data --address 127.0.0.1:9000 &
```

### 2. Бэкенд (Vector WebApi)
```bash
cd src/backend
# локальный NuGet-фид из Vector-packages:
cat > nuget.config <<'XML'
<configuration><packageSources><clear/>
<add key="nuget.org" value="https://api.nuget.org/v3/index.json"/>
<add key="vector-local" value="/ПУТЬ/К/Vector-packages/nuget"/>
</packageSources></configuration>
XML
dotnet publish MeisterSoft.Vector.Api/MeisterSoft.Vector.Api.csproj -c Debug \
  -r linux-x64 --self-contained true -p:RuntimeFrameworkVersion=2.2.8 -o /tmp/vector-webapi

cd /tmp/vector-webapi
export LD_LIBRARY_PATH=/ПУТЬ/К/libssl1.1:/tmp/vector-webapi
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
export ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://0.0.0.0:8081
export DB_CONNECTION_STRING="User ID=zeus;Password=Zaq123456;Server=127.0.0.1;Port=5432;Database=vectordb;Pooling=true"
export API_MINIO_URL="http://127.0.0.1:9000" API_MINIO_BUCKET_NAME="files" \
       API_MINIO_ACCESS_KEY="apiAccessKey" API_MINIO_SECRET_KEY="apiSecretKey"
export Audience="http://frontend" Issuer="http://webapi"
export VECTOR_STANDALONE_STUB=1          # <─── ключевой флаг автономного режима
./MeisterSoft.Vector.Api
```
Проверка: `http://localhost:8081/swagger` (166 эндпоинтов).

### 3. Фронтенд (Angular)
```bash
cd src/frontend
# положить приватные npm-пакеты:
mkdir -p ../../packages/npm/@meistersoft
cp -r /ПУТЬ/К/Vector-packages/npm/@meistersoft/* ../../packages/npm/@meistersoft/
yarn install
node_modules/.bin/ng serve --host 0.0.0.0 --port 4200 \
  --proxy-config proxy.conf.json --disable-host-check
```

## Как войти
Открыть **http://localhost:4200**, на странице логина ввести **любые** логин/пароль
(например `admin`/`admin`) → вход как супер-админ со всеми правами. Можно вести проекты,
контрагентов, документы, задачи и т.д.

## Известные ограничения автономного режима
- Реального разграничения прав нет — все пользователи = супер-админ.
- Фичи, завязанные на крипто/лицензию (License service) и 1C, ограничены (некоторые
  эндпоинты вернут ошибку) — соответствующие сервисы утрачены/не запущены.
- Интеграции с внешними системами (LDAP, почта, изображения через отдельный сервис)
  работают только при наличии этих сервисов.
