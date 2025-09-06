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
    new_status INT CHECK (new_status IN (0, 1, 2)),
    change_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
