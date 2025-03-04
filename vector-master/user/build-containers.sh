#!/bin/bash
docker stop $(docker ps -a -q)
docker rm $(docker ps -a -q)
docker rmi $(docker images -q)
docker system prune --volumes -f
./build.sh
docker-compose -f docker-compose.deploy.effective.yml up -d --no-build
read -n 1 -p "Done"
