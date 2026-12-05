CREATE ROLE gybna_admin LOGIN PASSWORD 'change-me';

GRANT CONNECT ON DATABASE gybna TO gybna_admin;
GRANT USAGE ON SCHEMA public TO gybna_admin;

GRANT SELECT ON activity_logs TO gybna_admin;
GRANT SELECT (id, name, email) ON users TO gybna_admin;
