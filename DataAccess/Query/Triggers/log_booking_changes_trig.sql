CREATE OR REPLACE FUNCTION get_session_id_by_ticket(p_ticket_id UUID)
    RETURNS UUID AS $$
DECLARE
    v_session_id UUID;
BEGIN
    SELECT session_id INTO v_session_id
    FROM ticket
    WHERE id = p_ticket_id;

    RETURN v_session_id;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION log_booking_changes()
    RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'DELETE' THEN
        INSERT INTO booking_history (
            id, booking_id, user_id, session_id,
            old_status, new_status, change_time
        ) VALUES (
                     gen_random_uuid(),
                     OLD.id,
                     OLD.user_id,
                     get_session_id_by_ticket(OLD.ticket_id),
                     OLD.status,
                     NULL,
                     CURRENT_TIMESTAMP
                 );
        
    ELSIF TG_OP = 'INSERT' THEN
        INSERT INTO booking_history (
            id, booking_id, user_id, session_id,
            old_status, new_status, change_time
        ) VALUES (
                     gen_random_uuid(),
                     NEW.id,
                     NEW.user_id,
                     get_session_id_by_ticket(NEW.ticket_id),
                     NULL,
                     NEW.status,
                     NEW.booking_time
                 );

    ELSIF OLD.status <> NEW.status THEN
        INSERT INTO booking_history (
            id, booking_id, user_id, session_id,
            old_status, new_status, change_time
        ) VALUES (
                     gen_random_uuid(),
                     NEW.id,
                     NEW.user_id,
                     get_session_id_by_ticket(NEW.ticket_id),
                     OLD.status,
                     NEW.status,
                     CURRENT_TIMESTAMP
                 );
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER booking_audit_trigger
    AFTER INSERT OR UPDATE OR DELETE ON booking
    FOR EACH ROW
EXECUTE FUNCTION log_booking_changes();
