CREATE OR REPLACE FUNCTION update_overlaps_bookings()
    RETURNS TRIGGER AS $$
DECLARE
    v_new_session_start TIMESTAMP;
    v_new_movie_duration INTERVAL;
    v_new_session_end TIMESTAMP;
    v_existing_session_start TIMESTAMP;
    v_existing_session_end TIMESTAMP;
    v_existing_booking RECORD;
BEGIN
    SELECT s.start_time, (m.duration * INTERVAL '1 minute')
    INTO v_new_session_start, v_new_movie_duration
    FROM session s
             JOIN movie m ON s.movie_id = m.id
             JOIN ticket t ON s.id = t.session_id
    WHERE t.id = NEW.ticket_id;

    v_new_session_end := v_new_session_start + v_new_movie_duration;

    FOR v_existing_booking IN
        SELECT b.id, b.status, s.start_time as session_start,
               (m.duration * INTERVAL '1 minute') as movie_duration,
               t.id as ticket_id 
        FROM booking b
                 JOIN ticket t ON b.ticket_id = t.id
                 JOIN session s ON t.session_id = s.id
                 JOIN movie m ON s.movie_id = m.id
        WHERE b.user_id = NEW.user_id
          AND b.status = 0 
          AND b.id != NEW.id
        LOOP
            v_existing_session_start := v_existing_booking.session_start;
            v_existing_session_end := v_existing_booking.session_start + v_existing_booking.movie_duration;

            IF (v_new_session_start, v_new_session_end) OVERLAPS (v_existing_session_start, v_existing_session_end) THEN
                UPDATE booking
                SET status = 1
                WHERE id = v_existing_booking.id;
            END IF;
        END LOOP;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER check_booking_overlaps
    AFTER INSERT ON booking
    FOR EACH ROW
EXECUTE FUNCTION update_overlaps_bookings();