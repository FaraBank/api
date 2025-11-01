#!/bin/bash
set -e

# This script calls psql and passes all the environment variables as
# psql variables, which can then be referenced in the .sql file.
psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
     -v owner_password="$POSTGRES_FB_OWNER_PASSWORD" \
     -v ddl_password="$POSTGRES_FB_DDL_FLYWAY_PASSWORD" \
     -v dml_password="$POSTGRES_FB_DML_API_PASSWORD" \
     -f /docker-entrypoint-initdb.d/create-limited-user.sql