-- 1. Create Users
-- These passwords come from the psql variables (e.g., :'owner_password')
CREATE USER fb_owner WITH LOGIN PASSWORD :'owner_password' NOSUPERUSER NOCREATEDB;
CREATE USER fb_ddl_flyway WITH LOGIN PASSWORD :'ddl_password' NOSUPERUSER NOCREATEDB;
CREATE USER fb_dml_api WITH LOGIN PASSWORD :'dml_password' NOSUPERUSER NOCREATEDB;

-- 2. Create Database
-- The database name also comes from a psql variable
CREATE DATABASE fbdb OWNER fb_owner;

-- 3. Grant Connect
-- Allow the new users to connect to the new database
GRANT CONNECT ON DATABASE fbdb TO fb_ddl_flyway, fb_dml_api;


-- 4. Switch connection to the new database to set schema permissions
\c fbdb

-- 5. Grant DDL Permissions (Structure)
-- Allows the flyway user to access and create objects in the public schema
GRANT USAGE, CREATE ON SCHEMA public TO fb_ddl_flyway;


-- 6. Grant DML Permissions (Data)
-- A. On existing objects (if any)
GRANT USAGE ON SCHEMA public TO fb_dml_api;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO fb_dml_api;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO fb_dml_api;

-- B. On future objects (created by the DDL user)
ALTER DEFAULT PRIVILEGES FOR ROLE fb_ddl_flyway IN SCHEMA public
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO fb_dml_api;

ALTER DEFAULT PRIVILEGES FOR ROLE fb_ddl_flyway IN SCHEMA public
GRANT USAGE ON SEQUENCES TO fb_dml_api;
