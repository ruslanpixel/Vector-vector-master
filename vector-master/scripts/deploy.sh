#! /bin/bash

function docker-compose-cmd 
{
    if [ -z "$TARGET_HOST" ]; then
        docker-compose -f ${DEPLOY_YML} --project-name ${ENV_PREFIX} ${@}
    else
        FILE=id_rsa
        if [ -f "id_rsa" ]; then            
            cat ${DEPLOY_YML} | ssh -i id_rsa -o "UserKnownHostsFile=/dev/null" -o "StrictHostKeyChecking=no" ${TARGET_USER}@${TARGET_HOST} "docker-compose -f - --project-name ${ENV_PREFIX} ${@}"
        else
            echo "File id_rsa (identity_file) does not exist. Will be ask password for ssh connection."
            cat ${DEPLOY_YML} | ssh ${TARGET_USER}@${TARGET_HOST} "docker-compose -f - --project-name ${ENV_PREFIX} ${@}"
        fi        
    fi
}

set -x
set -e
. environment
export $(tail -n +2 environment | cut -d= -f1)

DETACH_MODE=$1
DEPLOY_YML=${DEPLOY_YML:-docker-compose.deploy.effective.yml}
ENV_PREFIX=${ENV_PREFIX:-$(openssl rand -hex 2)}
TARGET_USER=${TARGET_USER:-tester}

SERVICES=${@:2}

if [[ ${DETACH_MODE} != "--detach" ]]; then
    # clean on exit
    trap "docker-compose-cmd \"down\"" EXIT
fi

# check LISTEN_IP
if [ -z "$LISTEN_IP" ]; then
    docker-compose -f docker-compose.yml config > ${DEPLOY_YML}
else
    docker-compose -f docker-compose.yml -f docker-compose.ports.yml config > ${DEPLOY_YML}
fi

# merge DEPLOY_YML and files from ADDITIONAL_YML_FILES
if [ -n "${ADDITIONAL_YML_FILES}" ]; then
    for yml_file in $(echo ${ADDITIONAL_YML_FILES} | tr ";" "\n")
    do
        docker-compose -f ${DEPLOY_YML} -f ${yml_file} config > temp-${DEPLOY_YML}
        rm ${DEPLOY_YML}
        mv temp-${DEPLOY_YML} ${DEPLOY_YML}
    done
fi

docker-compose-cmd "up -d --no-build ${SERVICES}"

counter=0
while [ "$(docker-compose-cmd 'ps' | tail -n +3 | grep -iv 'up' | wc -l)" -gt 0 ]
do
    counter=$((counter + 1))
    # raise error after repeats
    if [ $counter -eq 5 ]; then
        echo "Some containers failed to start" 1>&2;
        docker-compose-cmd "ps"
        exit 1
    fi
    sleep 5
done