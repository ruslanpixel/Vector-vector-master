FROM microsoft/dotnet:2.2-aspnetcore-runtime AS base
WORKDIR /app
EXPOSE 80

FROM microsoft/dotnet:2.2-sdk AS build-backend
WORKDIR /build
COPY . .
WORKDIR /build/MeisterSoft.Vector.The1c.Api
RUN apt-get update \
    && apt-get install -y nuget \
    && nuget sources Add -Name "liget.meistersoft" -Source http://nuget.meistersoft.ru:9011/api/v3/index.json
RUN dotnet restore --configfile ~/.config/NuGet/NuGet.Config
RUN dotnet publish -c Release -o /app

FROM alpine as obfuscator
RUN apk update && \
    apk add zip curl
WORKDIR /app
COPY --from=build-backend /app .
ARG OBFUSCATE
ARG OBFUSCATION_HOST
ARG OBFUSCATION_FILE_NAME
RUN if  [[ "${OBFUSCATE}" == "true" ]]; \
     then \
      zip -v -9 "${OBFUSCATION_FILE_NAME}" *; \
      find . ! -name "${OBFUSCATION_FILE_NAME}.zip" -type f -exec rm -f {} +; \
      curl -X POST "http://${OBFUSCATION_HOST}/api/Obfuscator/" --output obfuscated.zip -H "accept: application/json" -H "Content-Type: multipart/form-data" -F "archive=@${OBFUSCATION_FILE_NAME}.zip;type=application/x-zip-compressed"; \
      unzip obfuscated.zip; \
     fi

FROM base AS final
WORKDIR /app
COPY --from=build-backend /app .
COPY --from=obfuscator /app .
RUN rm -f Map.xml obfuscated.zip ForObfuscator.zip obfuscator.xml appsettings.Development.json
ENTRYPOINT ["dotnet", "MeisterSoft.Vector.The1c.Api.dll"]
