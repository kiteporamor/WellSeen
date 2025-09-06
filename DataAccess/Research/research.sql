-- 1 Таблица пользователей
CREATE TABLE IF NOT EXISTS "user" (
                                      id UUID PRIMARY KEY,
                                      name VARCHAR(256) NOT NULL,
                                      birthday DATE NOT NULL CHECK (birthday <= CURRENT_DATE),
                                      login VARCHAR(50) NOT NULL UNIQUE CHECK (LENGTH(login) >= 5),
                                      password VARCHAR(256) NOT NULL CHECK (LENGTH(password) >= 8),
                                      bonus_points DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (bonus_points >= 0)
);

-- 2 Таблица кинотеатров
CREATE TABLE IF NOT EXISTS cinema (
                                      id UUID PRIMARY KEY,
                                      title VARCHAR(256) NOT NULL,
                                      address VARCHAR(512) NOT NULL
);

-- 3 Таблица администраторов
CREATE TABLE IF NOT EXISTS admin (
                                     id UUID PRIMARY KEY,
                                     cinema_id UUID NOT NULL REFERENCES cinema(id) ON DELETE CASCADE,
                                     name VARCHAR(256) NOT NULL,
                                     login VARCHAR(50) NOT NULL UNIQUE CHECK (LENGTH(login) >= 5),
                                     password VARCHAR(256) NOT NULL CHECK (LENGTH(password) >= 8)
);

-- 4 Таблица залов
CREATE TABLE IF NOT EXISTS hall (
                                    id UUID PRIMARY KEY,
                                    cinema_id UUID NOT NULL REFERENCES cinema(id) ON DELETE CASCADE,
                                    title VARCHAR(50) NOT NULL,
                                    row_amount INT NOT NULL CHECK (row_amount > 0),
                                    row_length INT NOT NULL CHECK (row_length > 0)
);

-- 5 Таблица мест
CREATE TABLE IF NOT EXISTS seat (
                                    id UUID PRIMARY KEY,
                                    hall_id UUID NOT NULL REFERENCES hall(id) ON DELETE CASCADE,
                                    row_number INT NOT NULL CHECK (row_number > 0),
                                    seat_number INT NOT NULL CHECK (seat_number > 0),
                                    UNIQUE (hall_id, row_number, seat_number)
);

-- 6 Таблица фильмов
CREATE TABLE IF NOT EXISTS movie (
                                     id UUID PRIMARY KEY,
                                     title VARCHAR(256) NOT NULL,
                                     director VARCHAR(256) NOT NULL,
                                     rating DECIMAL(3, 1) NOT NULL CHECK (rating BETWEEN 0.0 AND 10.0),
                                     age_limit INT CHECK (age_limit IN (0, 6, 12, 16, 18)),
                                     genre VARCHAR(100) NOT NULL,
                                     description TEXT NOT NULL,
                                     duration INT NOT NULL CHECK (duration > 0)
);

-- 7 Таблица сеансов
CREATE TABLE IF NOT EXISTS session (
                                       id UUID PRIMARY KEY,
                                       movie_id UUID NOT NULL REFERENCES movie(id) ON DELETE CASCADE,
                                       hall_id UUID NOT NULL REFERENCES hall(id) ON DELETE CASCADE,
                                       start_time TIMESTAMP NOT NULL CHECK (start_time >= CURRENT_DATE)
);

-- 8 Таблица мест на сеансе
CREATE TABLE IF NOT EXISTS session_seat (
                                            id UUID PRIMARY KEY,
                                            session_id UUID NOT NULL REFERENCES session(id) ON DELETE CASCADE,
                                            seat_id UUID NOT NULL REFERENCES seat(id) ON DELETE CASCADE,
                                            status INT NOT NULL CHECK (status IN (0, 1)), -- 0-свободно, 1-занято
                                            UNIQUE (session_id, seat_id)
);

-- 9 Таблица билетов
CREATE TABLE IF NOT EXISTS ticket (
                                      id UUID PRIMARY KEY,
                                      session_seat_id UUID NOT NULL REFERENCES session_seat(id) ON DELETE CASCADE,
                                      session_id UUID NOT NULL REFERENCES session(id) ON DELETE CASCADE,
                                      price DECIMAL(10, 2) NOT NULL CHECK (price > 0),
                                      status INT NOT NULL CHECK (status IN (0, 1)) -- 0-доступен, 1-забронирован
);

-- 10 Таблица бронирований
CREATE TABLE IF NOT EXISTS booking (
                                       id UUID PRIMARY KEY,
                                       ticket_id UUID NOT NULL REFERENCES ticket(id) ON DELETE CASCADE,
                                       user_id UUID NOT NULL REFERENCES "user"(id) ON DELETE CASCADE,
                                       booking_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                       status INT NOT NULL CHECK (status IN (0, 1, 2)) -- 0-активно, 1-отменено, 2-истекло
);

-- 11 Таблица истории бронирований
CREATE TABLE IF NOT EXISTS booking_history (
                                               id UUID PRIMARY KEY,
                                               booking_id UUID NOT NULL REFERENCES booking(id) ON DELETE CASCADE,
                                               user_id UUID NOT NULL REFERENCES "user"(id) ON DELETE CASCADE,
                                               session_id UUID NOT NULL REFERENCES session(id) ON DELETE CASCADE,
                                               old_status INT CHECK (old_status IN (0, 1, 2)),
                                               new_status INT NOT NULL CHECK (new_status IN (0, 1, 2)),
                                               change_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE OR REPLACE PROCEDURE book_ticket(
    p_user_id UUID,
    p_session_id UUID,
    p_seat_id UUID,
    p_price DECIMAL(10,2),
    INOUT p_booking_id UUID DEFAULT NULL)
AS $$
DECLARE
    v_session_seat_id UUID;
    v_ticket_id UUID;
BEGIN
    BEGIN
        SELECT ss.id INTO v_session_seat_id
        FROM session_seat ss
                 JOIN seat s ON ss.seat_id = s.id
        WHERE ss.session_id = p_session_id
          AND ss.seat_id = p_seat_id
          AND ss.status = 0  
            FOR UPDATE; 

        IF v_session_seat_id IS NULL THEN
            RAISE EXCEPTION 'Место уже занято или не существует';
        END IF;

        SELECT t.id INTO v_ticket_id
        FROM ticket t
        WHERE t.session_seat_id = v_session_seat_id
            FOR UPDATE;

        UPDATE ticket SET
                          price = p_price,
                          status = 1 
        WHERE id = v_ticket_id;

        UPDATE session_seat SET status = 1 
        WHERE id = v_session_seat_id;

        INSERT INTO booking (id, ticket_id, user_id, status)
        VALUES (gen_random_uuid(), v_ticket_id, p_user_id, 0) 
        RETURNING id INTO p_booking_id;
    END;
END;
$$ LANGUAGE plpgsql;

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

CREATE OR REPLACE PROCEDURE calculate_ticket_price(
    p_user_id UUID,
    p_base_price DECIMAL(10, 2),
    p_use_bonus BOOLEAN,
    OUT p_final_price DECIMAL(10, 2),
    OUT p_discount_amount DECIMAL(10, 2),
    OUT p_bonus_used DECIMAL(10, 2)
) AS $$
BEGIN
    p_discount_amount := calc_ticket_discount(p_user_id, p_base_price);

    IF p_use_bonus THEN
        SELECT LEAST(bonus_points, (p_base_price - p_discount_amount) * 0.3)
        INTO p_bonus_used
        FROM "user" WHERE id = p_user_id;
    ELSE
        p_bonus_used := 0;
    END IF;

    p_final_price := p_base_price - p_discount_amount - p_bonus_used;

    IF p_final_price < 0.01 THEN
        p_final_price := 0.01;
    END IF;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION calc_ticket_discount(
    p_user_id UUID,
    p_base_price DECIMAL(10, 2))
    RETURNS DECIMAL(10, 2) AS $$
DECLARE
    v_user_age INT;
    v_discount DECIMAL(10, 2) := 0.0;
BEGIN
    SELECT EXTRACT(YEAR FROM AGE(CURRENT_DATE, birthday)) INTO v_user_age
    FROM "user" WHERE id = p_user_id;

    IF v_user_age < 12 OR v_user_age >= 60 THEN
        v_discount := v_discount + (p_base_price * 0.15);
    END IF;

    IF v_discount > (p_base_price * 0.5) THEN
        v_discount := p_base_price * 0.5;
    END IF;

    IF v_discount < 0 THEN
        v_discount := 0;
    END IF;

    RETURN v_discount;
END;
$$ LANGUAGE plpgsql;
