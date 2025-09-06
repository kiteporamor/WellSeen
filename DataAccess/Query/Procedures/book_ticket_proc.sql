CREATE OR REPLACE FUNCTION book_ticket(
    p_user_id UUID,
    p_session_seat_id UUID
) RETURNS TABLE (
                    booking_id UUID,
                    ticket_id UUID,
                    user_id UUID,
                    booking_time TIMESTAMP,
                    status INTEGER
                ) AS $$
DECLARE
    v_ticket_id UUID;
    v_booking_id UUID;
    v_seat_id UUID;
    v_is_available BOOLEAN;
BEGIN
    SELECT seat_id INTO v_seat_id
    FROM session_seat
    WHERE id = p_session_seat_id;

    v_is_available := check_seat_availability(p_session_seat_id, v_seat_id);

    IF NOT v_is_available THEN
        RAISE EXCEPTION 'Место уже занято';
    END IF;

    SELECT t.id INTO v_ticket_id
    FROM ticket t
    WHERE t.session_seat_id = p_session_seat_id
      AND t.status = 0
    LIMIT 1;

    IF v_ticket_id IS NULL THEN
        RAISE EXCEPTION 'Билет для указанного места не найден';
    END IF;

    INSERT INTO booking (id, ticket_id, user_id, status)
    VALUES (gen_random_uuid(), v_ticket_id, p_user_id, 0)
    RETURNING id INTO v_booking_id;

    RETURN QUERY
        SELECT b.id, b.ticket_id, b.user_id, b.booking_time, b.status
        FROM booking b
        WHERE b.id = v_booking_id;
END;
$$ LANGUAGE plpgsql;


CREATE OR REPLACE PROCEDURE book_ticket_proc(
    p_user_id UUID,
    p_session_seat_id UUID,
    INOUT p_booking_id UUID DEFAULT NULL,
    INOUT p_ticket_id UUID DEFAULT NULL,
    INOUT p_user_id_out UUID DEFAULT NULL,
    INOUT p_booking_time TIMESTAMP DEFAULT NULL,
    INOUT p_status INTEGER DEFAULT NULL
) AS $$
DECLARE
    v_seat_id UUID;
    v_is_available BOOLEAN;
BEGIN
    SELECT seat_id INTO v_seat_id
    FROM session_seat
    WHERE id = p_session_seat_id;

    v_is_available := check_seat_availability(p_session_seat_id, v_seat_id);

    IF NOT v_is_available THEN
        RAISE EXCEPTION 'Место уже занято';
    END IF;

    SELECT t.id INTO p_ticket_id
    FROM ticket t
    WHERE t.session_seat_id = p_session_seat_id
      AND t.status = 0
    LIMIT 1;

    IF p_ticket_id IS NULL THEN
        RAISE EXCEPTION 'Билет для указанного места не найден';
    END IF;

    INSERT INTO booking (id, ticket_id, user_id, status)
    VALUES (gen_random_uuid(), p_ticket_id, p_user_id, 0)
    RETURNING id, user_id, booking_time, status
        INTO p_booking_id, p_user_id_out, p_booking_time, p_status;
END;
$$ LANGUAGE plpgsql;