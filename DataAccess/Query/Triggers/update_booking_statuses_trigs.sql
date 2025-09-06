CREATE OR REPLACE FUNCTION process_booking_changes()
    RETURNS TRIGGER AS $$
DECLARE
    v_session_id UUID;
    v_ticket_price DECIMAL(10,2);
BEGIN
    SELECT t.session_id, t.price INTO v_session_id, v_ticket_price
    FROM ticket t WHERE t.id = NEW.ticket_id;

    IF TG_OP = 'INSERT' THEN
        UPDATE ticket SET status = 1 WHERE id = NEW.ticket_id;

        UPDATE session_seat ss
        SET status = 1
        FROM ticket t
        WHERE t.id = NEW.ticket_id AND ss.id = t.session_seat_id;

        PERFORM add_user_bonus(NEW.user_id, NEW.ticket_id);

    ELSIF TG_OP = 'UPDATE' AND NEW.status <> OLD.status THEN
        IF (NEW.status = 1 OR NEW.status = 2) AND OLD.status = 0 THEN
            UPDATE ticket SET status = 0 WHERE id = NEW.ticket_id;

            UPDATE session_seat ss
            SET status = 0
            FROM ticket t
            WHERE t.id = NEW.ticket_id AND ss.id = t.session_seat_id;

            IF NEW.status = 1 THEN
                PERFORM remove_user_bonus(NEW.user_id, NEW.ticket_id);
            END IF;
        END IF;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Триггер для обработки создания бронирования
CREATE OR REPLACE TRIGGER after_booking_insert
    AFTER INSERT ON booking
    FOR EACH ROW
EXECUTE FUNCTION process_booking_changes();

-- Триггер для обработки изменений статуса бронирования
CREATE OR REPLACE TRIGGER after_booking_update
    AFTER UPDATE OF status ON booking
    FOR EACH ROW
EXECUTE FUNCTION process_booking_changes();

CREATE OR REPLACE FUNCTION check_booking_expiration()
    RETURNS TRIGGER AS $$
BEGIN
    RAISE NOTICE 'Проверка истечения бронирований...';

    UPDATE booking b
    SET status = 2
    FROM ticket t, session s
    WHERE b.ticket_id = t.id
      AND t.session_id = s.id
      AND s.start_time < CURRENT_TIMESTAMP
      AND b.status = 0;

    RAISE NOTICE 'Обновлено % бронирований', (SELECT COUNT(*) FROM booking WHERE status = 2);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER expire_old_bookings
    AFTER INSERT ON booking
    FOR EACH STATEMENT
EXECUTE FUNCTION check_booking_expiration();