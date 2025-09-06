import psycopg2
import uuid
import time
import matplotlib.pyplot as plt


def create_database(dbname, user, password, host='localhost', port=5432):
    conn = psycopg2.connect(dbname='postgres', user=user, password=password, host=host, port=port)
    conn.autocommit = True
    with conn.cursor() as cur:
        cur.execute(f"DROP DATABASE IF EXISTS {dbname}")
        cur.execute(f"CREATE DATABASE {dbname}")
    conn.close()


def run_sql_script(dbname, user, password, script_path, host='localhost', port=5432):
    conn = psycopg2.connect(dbname=dbname, user=user, password=password, host=host, port=port)
    conn.autocommit = True
    with open(script_path, 'r', encoding='utf-8') as f:
        sql = f.read()
    with conn:
        with conn.cursor() as cur:
            cur.execute(sql)
    conn.close()


def generate_test_data(conn):
    with conn:
        with conn.cursor() as cur:
            # Создание тестового кинотеатра
            cur.execute("""
                INSERT INTO cinema (id, title, address)
                VALUES (gen_random_uuid(), 'Тестовый кинотеатр', 'ул. Тестовая, 1');
            """)

            # Создание тестового зала
            cur.execute("""
                INSERT INTO hall (id, cinema_id, title, row_amount, row_length)
                VALUES (
                    gen_random_uuid(),
                    (SELECT id FROM cinema LIMIT 1),
                    'Зал 1',
                    20,
                    20
                );
            """)

            # Создание мест в зале (20x20)
            cur.execute("""
                DO $$
                DECLARE
                    v_hall_id UUID := (SELECT id FROM hall LIMIT 1);
                BEGIN
                    FOR r IN 1..100 LOOP
                        FOR s IN 1..100 LOOP
                            INSERT INTO seat (id, hall_id, row_number, seat_number)
                            VALUES (gen_random_uuid(), v_hall_id, r, s);
                        END LOOP;
                    END LOOP;
                END $$;
            """)

            # Создание тестового фильма
            cur.execute("""
                INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration)
                VALUES (
                    gen_random_uuid(),
                    'Тестовый фильм',
                    'Режиссер',
                    8.5,
                    12,
                    'Драма',
                    'Описание',
                    120
                );
            """)

            # Создание сеанса
            cur.execute("""
                INSERT INTO session (id, movie_id, hall_id, start_time)
                VALUES (
                    gen_random_uuid(),
                    (SELECT id FROM movie LIMIT 1),
                    (SELECT id FROM hall LIMIT 1),
                    NOW() + INTERVAL '1 day'
                );
            """)

            # Создание 10000 тестовых пользователей
            cur.execute("""
                DO $$
                BEGIN
                    FOR i IN 1..1000 LOOP
                        INSERT INTO "user" (id, name, birthday, login, password)
                        VALUES (
                            gen_random_uuid(),
                            'Пользователь ' || i,
                            '2000-01-01',
                            'user' || i,
                            'password' || i
                        );
                    END LOOP;
                END $$;
            """)


def get_test_data(conn):
    with conn.cursor() as cur:
        # Получаем одного пользователя
        cur.execute('SELECT id FROM "user" LIMIT 1')
        user_id = cur.fetchone()[0]

        # Получаем активный сеанс
        cur.execute('SELECT id FROM session LIMIT 1')
        session_id = cur.fetchone()[0]

    return user_id, session_id

def get_available_seats(conn, session_id, count):
    with conn.cursor() as cur:
        cur.execute("""
            SELECT ss.seat_id
            FROM session_seat ss
            WHERE ss.session_id = %s AND ss.status = 0
            LIMIT %s
        """, (session_id, count))
        return [row[0] for row in cur.fetchall()]

def book_ticket(conn, user_id, session_id, seat_id, price):
    with conn:
        with conn.cursor() as cur:
            booking_id = uuid.uuid4()
            cur.execute("CALL book_ticket(%s, %s, %s, %s, %s)", (
                str(user_id), str(session_id), str(seat_id), price, str(booking_id)
            ))

def measure_booking_time(conn, user_id, session_id, price, count, runs=20):
    res = 0
    for _ in range(runs):
        # Получаем нужное количество свободных мест
        seat_ids = get_available_seats(conn, session_id, count)
        if len(seat_ids) < count:
            raise Exception(f"Недостаточно свободных мест: нужно {count}, доступно {len(seat_ids)}")
    
        start = time.perf_counter()
        for seat_id in seat_ids:
            book_ticket(conn, user_id, session_id, seat_id, price)
        end = time.perf_counter()
        res += end - start
        reset_bookings(conn)
    return res / runs

def reset_bookings(conn):
    with conn:
        with conn.cursor() as cur:
            # Отменяем все бронирования
            cur.execute("DELETE FROM booking")
            # Освобождаем места
            cur.execute("UPDATE session_seat SET status = 0 WHERE status = 1")
            # Возвращаем билеты в доступное состояние
            cur.execute("UPDATE ticket SET status = 0 WHERE status = 1")

def main():
    dbname = 'research_well_seen'
    user = 'postgres'
    password = 'postgres'

    # Создаём базу и запускаем скрипт
    create_database(dbname, user, password)
    run_sql_script(dbname, user, password,
                   '/Users/ekaterinaparamonova/RiderProjects/WellSeen/DataAccess/Research/research.sql')
    
    print("Генерация тестовых данных...")
    conn = psycopg2.connect(dbname=dbname, user=user, password=password)
    generate_test_data(conn)

    print("Получение ID для теста...")
    user_id, session_id = get_test_data(conn)

    price = 500.0
    results = []

    print("Начинаем тестирование...")
    try:
        for count in range(1, 1000):  # от 1 до 50 бронирований
            duration = measure_booking_time(conn, user_id, session_id, price, count)
            print(f"Забронировано {count} мест: {duration:.4f} с")
            results.append((count, duration))
    finally:
        conn.close()

    # Построение графика
    x, y = zip(*results)
    plt.plot(x, y, marker='o')
    plt.xlabel('Количество бронирований')
    plt.ylabel('Время (с)')
    plt.title('Зависимость времени бронирования мест от количества мест')
    plt.grid(True)
    plt.tight_layout()
    plt.show()

if __name__ == "__main__":
    main()