CREATE OR REPLACE FUNCTION check_hall_availability()
    RETURNS TRIGGER AS $$
DECLARE
    movie_duration_minutes INT;
    session_end TIMESTAMP;
    conflicting_sessions INT;
BEGIN
    SELECT duration INTO movie_duration_minutes FROM movie WHERE id = NEW.movie_id;

    session_end := NEW.start_time + (movie_duration_minutes * INTERVAL '1 minute');

    SELECT COUNT(*) INTO conflicting_sessions
    FROM session s
             JOIN movie m ON s.movie_id = m.id
    WHERE s.hall_id = NEW.hall_id
      AND s.id != NEW.id
      AND (
        (NEW.start_time BETWEEN s.start_time AND (s.start_time + (m.duration * INTERVAL '1 minute')))
            OR (session_end BETWEEN s.start_time AND (s.start_time + (m.duration * INTERVAL '1 minute')))
            OR (s.start_time BETWEEN NEW.start_time AND session_end)
        );

    IF conflicting_sessions > 0 THEN
        RAISE EXCEPTION 'Зал % уже занят в это время', NEW.hall_id;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER before_session_insert
    BEFORE INSERT ON session
    FOR EACH ROW
EXECUTE FUNCTION check_hall_availability();
