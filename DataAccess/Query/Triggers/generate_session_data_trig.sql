CREATE OR REPLACE FUNCTION generate_session_data()
    RETURNS TRIGGER AS $$
BEGIN
    WITH inserted_seats AS (
        INSERT INTO session_seat (id, session_id, seat_id, status)
            SELECT
                gen_random_uuid(),
                NEW.id,
                s.id,
                0 
            FROM seat s
            WHERE s.hall_id = NEW.hall_id
            RETURNING id, seat_id
    )
    INSERT INTO ticket (id, session_seat_id, session_id, price, status)
    SELECT
        gen_random_uuid(),
        ins.id,
        NEW.id,
        GREATEST(100, LEAST(1000, 300 + (10 - s.row_number) * 50)),
        0 
    FROM inserted_seats ins
             JOIN seat s ON ins.seat_id = s.id;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER after_session_insert_complex
    AFTER INSERT ON session
    FOR EACH ROW
EXECUTE FUNCTION generate_session_data();

