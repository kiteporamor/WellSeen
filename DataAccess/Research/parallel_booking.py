import psycopg2
import uuid
import time
import matplotlib.pyplot as plt
from concurrent.futures import ThreadPoolExecutor
import threading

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

            # Создание 100 тестовых пользователей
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
        # Получаем список всех пользователей (уже есть 100 в тестовых данных)
        cur.execute('SELECT id FROM "user" LIMIT 500')
        user_ids = [row[0] for row in cur.fetchall()]

        # Получаем активный сеанс
        cur.execute('SELECT id FROM session LIMIT 1')
        session_id = cur.fetchone()[0]

    return user_ids, session_id

def get_available_seats(conn, session_id, count):
    with conn.cursor() as cur:
        cur.execute("""
            SELECT ss.seat_id
            FROM session_seat ss
            WHERE ss.session_id = %s AND ss.status = 0
            LIMIT %s
            FOR UPDATE SKIP LOCKED 
        """, (session_id, count))
        return [row[0] for row in cur.fetchall()]

def book_ticket_for_user(conn_params, user_id, session_id, seat_id, price):
    try:
        conn = psycopg2.connect(**conn_params)
        with conn:
            with conn.cursor() as cur:
                booking_id = uuid.uuid4()
                cur.execute("CALL book_ticket(%s, %s, %s, %s, %s)", (
                    str(user_id), str(session_id), str(seat_id), price, str(booking_id)
                ))
        return True
    except Exception as e:
        print(f"Ошибка бронирования для пользователя {user_id}: {str(e)}")
        return False
    finally:
        if conn:
            conn.close()

def test_concurrent_bookings(dbname, user, password, user_count, num_runs=15):
    conn_params = {
        'dbname': dbname,
        'user': user,
        'password': password
    }

    durations = []
    success_rates = []

    for run in range(num_runs):
        conn = psycopg2.connect(**conn_params)
        try:
            user_ids, session_id = get_test_data(conn)
            seat_ids = get_available_seats(conn, session_id, user_count)

            if len(seat_ids) < user_count:
                raise Exception(f"Не хватает мест: нужно {user_count}, есть {len(seat_ids)}")

            reset_bookings(conn)  # Сбрасываем перед каждым замером

            start_time = time.perf_counter()

            with ThreadPoolExecutor(max_workers=user_count) as executor:
                futures = [
                    executor.submit(
                        book_ticket_for_user,
                        conn_params,
                        user_ids[i],
                        session_id,
                        seat_ids[i],
                        500.0
                    )
                    for i in range(user_count)
                ]
                results = [f.result() for f in futures]

            end_time = time.perf_counter()
            success_count = sum(results)

            durations.append(end_time - start_time)
            success_rates.append(success_count / user_count * 100)  # Процент успешных

            # print(f"Замер {run + 1}/{num_runs}: {user_count} пользователей, "
            #       f"Успешно: {success_count}/{user_count} ({success_rates[-1]:.1f}%), "
            #       f"Время: {durations[-1]:.4f} сек")

        finally:
            conn.close()

    # Считаем средние значения
    avg_duration = sum(durations) / num_runs
    avg_success_rate = sum(success_rates) / num_runs

    print(f"Итог для {user_count} пользователей (среднее): "
          f"Время: {avg_duration:.4f} сек, "
          f"Успешно: {avg_success_rate:.1f}%")

    return avg_duration, avg_success_rate

def reset_bookings(conn):
    with conn:
        with conn.cursor() as cur:
            # Отменяем все бронирования
            cur.execute("UPDATE booking SET status = 1 WHERE status = 0")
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
    
    index = int(input("Индексирование? Да - 1, Нет - 0: "))
    if index:
        run_sql_script(dbname, user, password,
                       '/Users/ekaterinaparamonova/RiderProjects/WellSeen/DataAccess/Research/index.sql')
    
    print("Генерация тестовых данных...")
    conn = psycopg2.connect(dbname=dbname, user=user, password=password)
    generate_test_data(conn)
    conn.close()

    results = []

    print("Начинаем тестирование...")
    for user_count in range(139, 501):
        duration, success_count = test_concurrent_bookings(dbname, user, password, user_count)
        results.append((user_count, duration, success_count))

    # --- Первый график: общее время бронирования ---
    plt.figure(figsize=(6, 4))
    x, y, _ = zip(*results)
    plt.plot(x, y, marker='o')
    plt.xlabel('Количество одновременно бронирующих пользователей')
    plt.ylabel('Общее время выполнения (с)')
    plt.title('Общее время бронирования от количества пользователей')
    plt.grid(True)

    # --- Второй график: среднее время на одно бронирование ---
    plt.figure(figsize=(6, 4))
    count = list(range(1, 501))
    avg_per_user = []
    for i in range(500):  # индексы от 0 до 49
        total_time = results[i][1]  # второй элемент кортежа
        user_count = count[i]
        avg_per_user.append(total_time / user_count)
    plt.plot(x, avg_per_user, marker='s', color='green')
    plt.xlabel('Количество одновременно бронирующих пользователей')
    plt.ylabel('Среднее время на одно бронирование (с)')
    plt.title('Среднее время одного бронирования от количества пользователей')
    plt.grid(True)

    plt.show()


if __name__ == "__main__":
    main()