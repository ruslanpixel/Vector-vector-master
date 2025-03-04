FROM microsoft/dotnet:2.2-aspnetcore-runtime AS base
WORKDIR /app
EXPOSE 80

FROM microsoft/dotnet:2.2-sdk AS build-backend
ENV DOTNET_USE_POLLING_FILE_WATCHER=true
WORKDIR /build
COPY . .
WORKDIR /build/MeisterSoft.Vector.Api
RUN apt-get update \
    && apt-get install -y nuget \
    && nuget sources Add -Name "liget.meistersoft" -Source http://nuget.meistersoft.ru:9011/api/v3/index.json 
RUN dotnet restore --configfile ~/.config/NuGet/NuGet.Config
RUN dotnet publish -c Release -o /app

FROM build-backend as apitestrunner
ARG API_TESTS_RESULTS
RUN echo $API_TESTS_RESULTS
WORKDIR /build/MeisterSoft.Vector.IntegrationTests
RUN dotnet test --filter Category=Isolated --logger:"junit;LogFilePath=${API_TESTS_RESULTS}"
# tagging test image for extract test result
ARG BUILD_JOB_ID
LABEL meistersoft.build.job.id=${BUILD_JOB_ID}
LABEL meistersoft.test.type=api
LABEL meistersoft.test.service=webapi

FROM build-backend as unittestrunner
ARG UNIT_TESTS_RESULTS
WORKDIR /build/MeisterSoft.Vector.Tests
RUN dotnet test --logger:"junit;LogFilePath=${UNIT_TESTS_RESULTS}"
# tagging test image for extract test result
ARG BUILD_JOB_ID
LABEL meistersoft.build.job.id=${BUILD_JOB_ID}
LABEL meistersoft.test.type=unit
LABEL meistersoft.test.service=webapi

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

# https://github.com/dotnet/dotnet-docker/blob/master/documentation/scenarios/using-system-drawing-common.md
# install System.Drawing native dependencies
RUN apt-get update \
    && apt-get install -y --allow-unauthenticated \
        libc6-dev \
        libgdiplus \
        libx11-dev \
     && rm -rf /var/lib/apt/lists/*

ENTRYPOINT ["dotnet", "MeisterSoft.Vector.Api.dll"]
