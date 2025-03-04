#! /bin/bash

set -x
set -e

. environment
export $(tail -n +2 environment | cut -d= -f1)

docker-compose -f docker-compose.yml config > docker-compose.deploy.effective.yml
docker-compose -f docker-compose.deploy.effective.yml up --no-build
