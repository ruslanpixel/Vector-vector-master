#! /bin/bash

set -e

IMAGES_FILE=${IMAGES_FILE:-images.list}
TARGET_FILE=${TARGET_FILE:-images.tar.gz}

xargs -a ${IMAGES_FILE} -I % docker pull %
xargs -a ${IMAGES_FILE} bash -c 'docker image save ${@}'| gzip -c > ${TARGET_FILE}
