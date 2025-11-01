-- create-limited-user.sql
-- Create a new user (role) with LOGIN, a password, and no superuser/database creation privileges
CREATE USER fbowner WITH LOGIN PASSWORD 'strong-password' NOSUPERUSER NOCREATEDB;
CREATE USER fbddl_flyway WITH LOGIN PASSWORD 'strong-password' NOSUPERUSER NOCREATEDB;
CREATE USER fbdml_app WITH LOGIN PASSWORD 'strong-password' NOSUPERUSER NOCREATEDB;

-- Optionally, create a database for this user to own or use
CREATE DATABASE fbdb OWNER fbowner;

GRANT USAGE ON SCHEMA public TO fbddl_flyway;
GRANT CREATE ON SCHEMA public TO fbddl_flyway;

GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO dml_user;

GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO fbdml_app;


-- B. Permissions on FUTURE Tables (Crucial Step)
-- Set default privileges so that any NEW table created by ddl_user
-- will automatically grant DML rights to dml_user.
ALTER DEFAULT PRIVILEGES IN SCHEMA public
TO fbddl_flyway -- This must be the user creating the objects
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO fbdml_app;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
TO fbdml_app
GRANT USAGE ON SEQUENCES TO fbdml_app;


-- Optional: Grant CONNECT to the database itself
-- GRANT CONNECT ON DATABASE your_database_name TO dml_user;