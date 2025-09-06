CREATE OR REPLACE FUNCTION expire_old_bookings_on_session_update()
    RETURNS TRIGGER AS $$
DECLARE
    v_booking_record RECORD;
BEGIN
    IF TG_OP = 'UPDATE' AND NEW.start_time = OLD.start_time THEN
        RETURN NEW;
    END IF;

    IF NEW.start_time < CURRENT_TIMESTAMP THEN
        FOR v_booking_record IN
            SELECT b.id, b.user_id
            FROM booking b
                     JOIN ticket t ON b.ticket_id = t.id
            WHERE t.session_id = NEW.id
              AND b.status = 0 
            LOOP
                UPDATE booking
                SET status = 1 
                WHERE id = v_booking_record.id;
            END LOOP;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER session_time_update
    AFTER UPDATE OF start_time ON session
    FOR EACH ROW
    WHEN (NEW.start_time < CURRENT_TIMESTAMP)
EXECUTE FUNCTION expire_old_bookings_on_session_update();
