CREATE OR REPLACE FUNCTION check_seat_availability(
    p_session_seat_id UUID,
    p_seat_id UUID
) RETURNS BOOLEAN AS $$
DECLARE
    v_status INT;
    v_availability BOOLEAN;
BEGIN
    SELECT status INTO v_status
    FROM session_seat
    WHERE id = p_session_seat_id AND seat_id = p_seat_id;

    IF v_status IS NULL THEN
        RETURN FALSE;
    END IF;

    IF v_status = 0 THEN
        v_availability := TRUE;  
    ELSE
        v_availability := FALSE; 
    END IF;

    RETURN v_availability;
END;
$$ LANGUAGE plpgsql;

