#! /bin/bash

set -x
set -e

. environment
export $(tail -n +2 environment | cut -d= -f1)

RESULT_DIR=/build/reports
TARGET_RESULT_DIR=reports
mkdir -p ${TARGET_RESULT_DIR}
for image in $(docker image ls --filter "label=tests=true" --filter "label=GIT_COMMIT=${GIT_COMMIT}" --filter "label=BRANCH_NAME=${BRANCH_NAME}" -q)
do
    for file in $(docker run --rm ${image} sh -c "ls ${RESULT_DIR}")
    do        
        docker run --rm ${image} bash -c "cat '${RESULT_DIR}/${file}'" > "${TARGET_RESULT_DIR}/${file}"
    done  
done
