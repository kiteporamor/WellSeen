import psycopg2
import uuid
import time
import matplotlib.pyplot as plt
import random
from faker import Faker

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

def generate_test_data(conn, num_users=5000, num_movies=5000, sessions_per_movie=5000):
    fake = Faker('ru_RU')
    with conn:
        with conn.cursor() as cur:
            # 1. Кинотеатр
            cur.execute("""
                INSERT INTO cinema (id, title, address)
                VALUES (gen_random_uuid(), 'Тестовый кинотеатр', 'ул. Тестовая, 1');
            """)

            # 2. Зал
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

            # 3. Места в зале
            cur.execute("""
                DO $$
                DECLARE
                    v_hall_id UUID := (SELECT id FROM hall LIMIT 1);
                BEGIN
                    FOR r IN 1..20 LOOP
                        FOR s IN 1..200 LOOP
                            INSERT INTO seat (id, hall_id, row_number, seat_number)
                            VALUES (gen_random_uuid(), v_hall_id, r, s);
                        END LOOP;
                    END LOOP;
                END $$;
            """)

            # 4. Фильмы
            for i in range(num_movies):
                cur.execute("""
                    INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration)
                    VALUES (
                        gen_random_uuid(),
                        %s,
                        %s,
                        %s,
                        %s,
                        %s,
                        %s,
                        %s
                    );
                """, (
                    fake.catch_phrase(),
                    fake.name(),
                    round(random.uniform(3.0, 9.5), 1),
                    random.choice([0, 6, 12, 16, 18]),
                    random.choice(['Драма', 'Комедия', 'Боевик', 'Фантастика', 'Триллер']),
                    fake.text(max_nb_chars=100),
                    random.randint(80, 180)
                ))

            # 5. Сеансы
            for _ in range(num_movies * sessions_per_movie):
                cur.execute("""
                    INSERT INTO session (id, movie_id, hall_id, start_time)
                    VALUES (
                        gen_random_uuid(),
                        (SELECT id FROM movie ORDER BY RANDOM() LIMIT 1),
                        (SELECT id FROM hall LIMIT 1),
                        NOW() + INTERVAL '%s minutes'
                    );
                """, (random.randint(0, 30*24*60),))

            # 6. Пользователи
            cur.execute(f"""
                DO $$
                BEGIN
                    FOR i IN 1..{num_users} LOOP
                        INSERT INTO "user" (id, name, birthday, login, password, bonus_points)
                        VALUES (
                            gen_random_uuid(),
                            'Пользователь ' || i,
                            CASE 
                                WHEN i % 3 = 0 THEN '2010-01-01 00:21:11.406197'::timestamp
                                WHEN i % 3 = 1 THEN '1980-01-01 00:21:11.406197'::timestamp
                                ELSE '1950-01-01'
                            END,
                            'user' || i,
                            'password' || i,
                            CASE WHEN i % 2 = 0 THEN 100 ELSE 0 END
                        );
                    END LOOP;
                END $$;
            """)

def create_bookings(conn, num_bookings):
    with conn:
        with conn.cursor(name="booking_cursor") as cur:
            cur.execute("SELECT id FROM \"user\" ORDER BY RANDOM() LIMIT %s", (num_bookings,))
            user_ids = [row[0] for row in cur.fetchall()]

        with conn.cursor(name="session_cursor") as cur:
            cur.execute("SELECT id FROM session ORDER BY RANDOM() LIMIT %s", (num_bookings,))
            session_ids = [row[0] for row in cur.fetchall()]

        with conn.cursor() as cur:
            for i in range(num_bookings):
                if i % 1000 == 0 and num_bookings > 1000:
                    print(f"{i}/{num_bookings} бронирований...")

                user_id = user_ids[i % len(user_ids)]
                session_id = session_ids[i % len(session_ids)]

                cur.execute("""
                    SELECT ss.id, ss.seat_id
                    FROM session_seat ss
                    WHERE ss.session_id = %s AND ss.status = 0
                    LIMIT 1
                """, (session_id,))
                result = cur.fetchone()

                if result:
                    session_seat_id, seat_id = result
                    try:
                        cur.execute("""
                            CALL book_ticket(%s, %s, %s, %s)
                        """, (user_id, session_id, seat_id, random.uniform(300.0, 1000.0)))
                    except Exception as e:
                        conn.rollback()
                        print(f"Ошибка при бронировании: {e}")

def measure_simple_query(conn, runs=10):
    with conn.cursor() as cur:
        cur.execute("SELECT id FROM booking ORDER BY RANDOM() LIMIT 100")
        booking_ids = [row[0] for row in cur.fetchall()]

    if not booking_ids:
        raise Exception("Нет бронирований для тестирования")

    optimized_query = """
    SELECT u.name, m.title, s.start_time
    FROM booking b
    JOIN "user" u ON b.user_id = u.id
    JOIN ticket t ON b.ticket_id = t.id
    JOIN session s ON t.session_id = s.id
    JOIN movie m ON s.movie_id = m.id
    WHERE u.bonus_points > 50
      AND s.start_time > CURRENT_TIMESTAMP;
    """

    times = []
    for _ in range(runs):
        booking_id = random.choice(booking_ids)
        start = time.perf_counter()
        with conn.cursor() as cur:
            cur.execute(optimized_query, (booking_id,))
            cur.fetchall()
        end = time.perf_counter()
        times.append(end - start)

    return sum(times) / len(times)

def main():
    dbname = 'booking_performance_test'
    user = 'postgres'
    password = 'postgres'
    host = 'localhost'
    port = 5432

    booking_counts = [10, 50, 100, 300, 500, 1000, 2000, 3000, 4000, 5000]
    indexed_results = []
    non_indexed_results = []

    conn = psycopg2.connect(dbname=dbname, user=user, password=password, host=host, port=port)

    run_sql_script(dbname, user, password,
                   '/Users/ekaterinaparamonova/RiderProjects/WellSeen/DataAccess/Research/drop_index.sql', host, port)

    print("ТЕСТИРОВАНИЕ БЕЗ ИНДЕКСОВ")
    for num_bookings in booking_counts:
        print(f"\n {num_bookings} бронирований")
        avg_time = measure_simple_query(conn)
        non_indexed_results.append(avg_time)
        print(f"Без индексов: {avg_time:.6f} сек")
    conn.close()
    
    conn = psycopg2.connect(dbname=dbname, user=user, password=password, host=host, port=port)
    run_sql_script(dbname, user, password,
                   '/Users/ekaterinaparamonova/RiderProjects/WellSeen/DataAccess/Research/index.sql', host, port)

    print("\nТЕСТИРОВАНИЕ С ИНДЕКСАМИ")
    for num_bookings in booking_counts:
        print(f"\n{num_bookings} бронирований")
        avg_time = measure_simple_query(conn)
        indexed_results.append(avg_time)
        print(f"С индексами: {avg_time:.6f} сек")

    conn.close()

    plt.figure(figsize=(12, 6))

    x = range(len(booking_counts))
    width = 0.35

    bars1 = plt.bar(x, non_indexed_results, width, label='Без индексов', color='blue')
    bars2 = plt.bar([p + width for p in x], indexed_results, width, label='С индексами', color='green')

    plt.title("Сравнение времени выполнения запроса при разном количестве бронирований")
    plt.xlabel("Количество бронирований")
    plt.ylabel("Среднее время выполнения (сек)")

    plt.xticks([p + width/2 for p in x], booking_counts)

    plt.legend()
    plt.grid(True, axis='y', linestyle='--', alpha=0.7)

    def add_labels(bars):
        for bar in bars:
            height = bar.get_height()
            plt.text(bar.get_x() + bar.get_width()/2., height,
                     f'{height:.6f}',
                     ha='center', va='bottom')

    add_labels(bars1)
    add_labels(bars2)

    plt.tight_layout()
    plt.savefig('booking_performance_comparison_bar.png')
    plt.show()
    print("Диаграмма сохранена как 'booking_performance_comparison_bar.png'")

if __name__ == "__main__":
    main()
