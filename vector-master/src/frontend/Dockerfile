FROM node:14-slim as build-frontend

WORKDIR /build/frontend
COPY . .
RUN yarn install --frozen-lockfile --ignore-scripts --ignore-optional
RUN yarn run lint:inspect && yarn run lint:codestyle && yarn run build

FROM nginx:1.15.0 as final
RUN apt-get update \
    && apt-get install -y curl \
    && rm -rf /var/lib/apt/lists/*

RUN rm -f /etc/nginx/conf.d/default.conf
COPY --from=build-frontend /build/frontend/dist/vector/ /app/
COPY nginx.conf /etc/nginx/conf.d/site.conf
COPY docker-entrypoint.sh /usr/local/bin/docker-entrypoint.sh
ARG GIT_COMMIT
ARG BRANCH_NAME
ARG BUILD_FULL_VERSION
RUN echo "{\"GIT_COMMIT\": \"${GIT_COMMIT}\", \"BRANCH_NAME\": \"${BRANCH_NAME}\", \"BUILD_FULL_VERSION\": \"${BUILD_FULL_VERSION}\"}" > /app/version.json

EXPOSE 80
ENTRYPOINT [ "/usr/local/bin/docker-entrypoint.sh" ]
