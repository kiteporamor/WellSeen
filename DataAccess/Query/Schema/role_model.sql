DROP OWNED BY visitor CASCADE;
DROP OWNED BY user_role CASCADE;
DROP OWNED BY admin_role CASCADE;

DROP ROLE IF EXISTS visitor;
DROP ROLE IF EXISTS user_role;
DROP ROLE IF EXISTS admin_role;

CREATE ROLE visitor WITH
    NOSUPERUSER
    NOCREATEDB
    NOCREATEROLE
    LOGIN
    CONNECTION LIMIT 100;

CREATE ROLE user_role WITH
    NOSUPERUSER
    NOCREATEDB
    NOCREATEROLE
    LOGIN
    CONNECTION LIMIT 100;

CREATE ROLE admin_role WITH
    SUPERUSER
    CREATEDB
    CREATEROLE
    LOGIN
    CONNECTION LIMIT -1;

GRANT SELECT ON TABLE cinema, movie, session, "user", "admin" TO visitor;
GRANT INSERT ON TABLE "user", TO visitor;

GRANT SELECT ON TABLE cinema, movie, session, ticket, session_seat, seat, hall, booking, booking_history, "user" 
    TO user_role;

GRANT SELECT (seat_id) ON TABLE session_seat TO user_role;
-- GRANT SELECT ON TABLE session_seat TO user_role;

GRANT SELECT (title) ON TABLE hall TO user_role;
-- GRANT SELECT ON TABLE hall TO user_role;

GRANT INSERT, UPDATE ON TABLE booking, booking_history TO user_role;
GRANT UPDATE (status) ON TABLE ticket, session_seat TO user_role;
GRANT INSERT, UPDATE ON TABLE "user" TO user_role; 

GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO admin_role;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO admin_role;
GRANT ALL PRIVILEGES ON ALL FUNCTIONS IN SCHEMA public TO admin_role;

-- GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE 
--     cinema, movie, session, session_seat, seat, hall, ticket, user, booking 
-- TO admin_role;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
    GRANT ALL PRIVILEGES ON TABLES TO admin_role;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
    GRANT SELECT ON TABLES TO visitor;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
    GRANT SELECT ON TABLES TO user_role;