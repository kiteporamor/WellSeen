DO $$
DECLARE
    test_result BOOLEAN;
    test_count INT := 0;
    test_passed INT := 0;

    test_cinema_id UUID := 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11';
    test_hall_id UUID := 'b0eebc99-9c0b-4ef8-bb6d-6bb9bd380a22';
    test_seat_id UUID := 'c0eebc99-9c0b-4ef8-bb6d-6bb9bd380a33';
    test_seat_id2 UUID := 'c1eebc99-9c0b-4ef8-bb6d-6bb9bd380a33';
    test_movie_id UUID := 'd0eebc99-9c0b-4ef8-bb6d-6bb9bd380a44';
    test_session_id UUID := 'e0eebc99-9c0b-4ef8-bb6d-6bb9bd380a55';
    test_session_seat_id1 UUID := 'f0eebc99-9c0b-4ef8-bb6d-6bb9bd380a66';
    test_session_seat_id2 UUID := 'f1eebc99-9c0b-4ef8-bb6d-6bb9bd380a77';
BEGIN
    INSERT INTO cinema (id, title, address) VALUES (test_cinema_id, 'Тестовый кинотеатр', 'Тестовый адрес');
    INSERT INTO hall (id, cinema_id, title, seats_amount) VALUES (test_hall_id, test_cinema_id, 'Тестовый зал', 10);
    INSERT INTO seat (id, hall_id, row_number, seat_number) VALUES (test_seat_id, test_hall_id, 1, 1);
    INSERT INTO seat (id, hall_id, row_number, seat_number) VALUES (test_seat_id2, test_hall_id, 1, 2);
    INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration)
    VALUES (test_movie_id, 'Тестовый фильм', 'Режиссер', 8.5, 12, 'Драма', 'Описание', 120);
    INSERT INTO session (id, movie_id, hall_id, start_time)
    VALUES (test_session_id, test_movie_id, test_hall_id, CURRENT_TIMESTAMP + INTERVAL '1 day');
    INSERT INTO session_seat (id, session_id, seat_id, status) VALUES
                                                                   (test_session_seat_id1, test_session_id, test_seat_id, 0), -- Свободное
                                                                   (test_session_seat_id2, test_session_id, test_seat_id2, 1); -- Занятое

    -- Тест 1: Проверка свободного места
    test_count := test_count + 1;
    test_result := check_seat_availability(test_session_seat_id1, test_seat_id);
    IF test_result THEN
        test_passed := test_passed + 1;
        RAISE NOTICE 'Тест 1 пройден: Свободное место доступно';
    ELSE
        RAISE EXCEPTION 'Тест 1 не пройден: Свободное место должно быть доступно';
    END IF;

    -- Тест 2: Проверка занятого места
    test_count := test_count + 1;
    test_result := NOT check_seat_availability(test_session_seat_id2, test_seat_id2);
    IF test_result THEN
        test_passed := test_passed + 1;
        RAISE NOTICE 'Тест 2 пройден: Занятое место недоступно';
    ELSE
        RAISE EXCEPTION 'Тест 2 не пройден: Занятое место должно быть недоступно';
    END IF;

    -- Тест 3: Проверка несуществующего места
    test_count := test_count + 1;
    test_result := NOT check_seat_availability('00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000');
    IF test_result THEN
        test_passed := test_passed + 1;
        RAISE NOTICE 'Тест 3 пройден: Несуществующее место недоступно';
    ELSE
        RAISE EXCEPTION 'Тест 3 не пройден: Несуществующее место должно быть недоступно';
    END IF;

    RAISE NOTICE '----------------------------------';
    RAISE NOTICE 'Всего тестов: %, Успешно: %', test_count, test_passed;
    RAISE NOTICE '----------------------------------';
END $$;