CREATE OR REPLACE FUNCTION get_booking_details(p_booking_id UUID)
    RETURNS TABLE (
                      id UUID,
                      session_start TIMESTAMP,
                      movie_title VARCHAR(256),
                      hall_title VARCHAR(50),
                      seat_row INT,
                      seat_number INT,
                      base_price DECIMAL(10,2),
                      calculated_discount DECIMAL(10,2),
                      bonus_discount DECIMAL(10,2),
                      final_price DECIMAL(10,2),
                      status INT,
                      is_active BOOLEAN
                  )
AS $$
DECLARE
    v_user_id UUID;
    v_base_price DECIMAL(10,2);
    v_discount DECIMAL(10,2);
    v_bonus_used DECIMAL(10,2);
    v_final_price DECIMAL(10,2);
    v_has_bonus BOOLEAN;
    v_booking_status INT;
    v_is_active BOOLEAN;
BEGIN
    SELECT
        b.user_id,
        t.price,
        (u.bonus_points > 0) AS has_bonus,
        b.status,
        (b.status = 0 AND s.start_time > CURRENT_TIMESTAMP) AS is_active
    INTO
        v_user_id,
        v_base_price,
        v_has_bonus,
        v_booking_status,
        v_is_active
    FROM booking b
             JOIN ticket t ON b.ticket_id = t.id
             JOIN "user" u ON b.user_id = u.id
             JOIN session s ON t.session_id = s.id
    WHERE b.id = p_booking_id;

    CALL calculate_ticket_price(
            p_user_id => v_user_id,
            p_base_price => v_base_price,
            p_use_bonus => v_has_bonus,
            p_final_price => v_final_price,
            p_discount_amount => v_discount,
            p_bonus_used => v_bonus_used
         );

    RETURN QUERY
        SELECT
            b.id AS id,
            s.start_time AS session_start,
            m.title AS movie_title,
            h.title AS hall_title,
            st.row_number AS seat_row,
            st.seat_number,
            v_base_price AS base_price,
            v_discount AS calculated_discount,
            v_bonus_used AS bonus_discount,
            v_final_price AS final_price,
            v_booking_status AS status,
            v_is_active AS is_active
        FROM booking b
                 JOIN ticket t ON b.ticket_id = t.id
                 JOIN session_seat ss ON t.session_seat_id = ss.id
                 JOIN seat st ON ss.seat_id = st.id
                 JOIN session s ON t.session_id = s.id
                 JOIN movie m ON s.movie_id = m.id
                 JOIN hall h ON s.hall_id = h.id
        WHERE b.id = p_booking_id;
END;
$$ LANGUAGE plpgsql;
