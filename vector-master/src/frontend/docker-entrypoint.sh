#!/bin/bash

log_message () {
    echo $1
}

log_error () {
    >&2 echo $1
}

start_health_check_loop () {
    local SERVICE_NAME="$1"
    local SERVICE_URL="$2"

    log_message "Enable health check for service ${SERVICE_NAME} (${SERVICE_URL})"
    
    while [ $true -eq $true ]
    do  
        sleep 30
        STATUS_CODE=$(curl --connect-timeout 10 --silent --output /dev/null --write-out "%{http_code}" ${SERVICE_URL})        
        if [[ "${STATUS_CODE}" -ne 200 ]] ; then
            log_error echo "Health check failed: status code ${STATUS_CODE}, service ${SERVICE_NAME}, url ${SERVICE_URL}"
            log_message "Nginx reloading ..."
            nginx -s reload            
            log_message "Nginx reloaded."            
        fi
    done
}

# Run health checks in background
start_health_check_loop "webapi" "http://localhost/webapi-health" &
sleep 1

nginx -g 'daemon off;'
