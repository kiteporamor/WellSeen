import uuid
import random
from datetime import datetime, timedelta
import psycopg2
from psycopg2 import extras
from faker import Faker

fake = Faker('ru_RU')

DB_CONFIG = {
    'dbname': 'WellSeen',
    'user': 'postgres',
    'password': 'postgres',
    'host': 'localhost',
    'port': '5432'
}

def get_db_connection():
    conn = psycopg2.connect(**DB_CONFIG)
    psycopg2.extras.register_uuid()
    return conn

def disable_triggers(conn):
    """Отключаем триггеры для избежания конфликтов"""
    cur = conn.cursor()
    cur.execute("ALTER TABLE session DISABLE TRIGGER ALL;")
    cur.execute("ALTER TABLE booking DISABLE TRIGGER ALL;")
    conn.commit()

def enable_triggers(conn):
    """Включаем триггеры обратно после вставки данных"""
    cur = conn.cursor()
    cur.execute("ALTER TABLE session ENABLE TRIGGER ALL;")
    cur.execute("ALTER TABLE booking ENABLE TRIGGER ALL;")
    conn.commit()

def generate_cinemas(conn):
    cur = conn.cursor()
    cities = ["Москва", "Санкт-Петербург", "Новосибирск"]

    # Генерируем ровно 3 кинотеатра
    for i in range(3):
        cur.execute(
            "INSERT INTO cinema (id, title, address) VALUES (%s, %s, %s)",
            (uuid.uuid4(), f"Кинотеатр {i+1}", f"{cities[i]}, ул. {fake.street_name()}"))
    conn.commit()
    print("Добавлено 3 кинотеатра")

def generate_halls(conn):
    cur = conn.cursor()
    cur.execute("SELECT id FROM cinema")
    cinema_ids = [row[0] for row in cur.fetchall()]

    # Для каждого кинотеатра создаем по 1 залу
    for cinema_id in cinema_ids:
        cur.execute(
            "INSERT INTO hall (id, cinema_id, title, row_amount, row_length) VALUES (%s, %s, %s, %s, %s)",
            (uuid.uuid4(), cinema_id, "Основной зал" + fake.word(), 10, 15))  # 10 рядов по 15 мест
    conn.commit()
    print(f"Добавлено {len(cinema_ids)} залов")

def generate_seats(conn):
    cur = conn.cursor()
    cur.execute("SELECT id, row_amount, row_length FROM hall")
    halls = cur.fetchall()

    total_seats = 0
    for hall_id, row_amount, row_length in halls:
        for row in range(1, row_amount + 1):
            for seat in range(1, row_length + 1):
                cur.execute(
                    "INSERT INTO seat (id, hall_id, row_number, seat_number) VALUES (%s, %s, %s, %s)",
                    (uuid.uuid4(), hall_id, row, seat))
                total_seats += 1
    conn.commit()
    print(f"Добавлено {total_seats} мест")

def generate_movies(conn):
    cur = conn.cursor()
    genres = ["боевик", "комедия", "драма", "фантастика", "ужасы", "триллер", "мультфильм"]

    # Генерируем 3 фильма (по одному на каждый сеанс)
    for i in range(3):
        rating = round(random.uniform(5, 9.5), 1)
        cur.execute(
            """INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration) 
            VALUES (%s, %s, %s, %s, %s, %s, %s, %s)""",
            (uuid.uuid4(), f"Фильм {i+1}", fake.name(),
             rating, random.choice([0, 6, 12, 16]),
             random.choice(genres), fake.text(), random.randint(90, 150)))
    conn.commit()
    print("Добавлено 3 фильма")

def generate_sessions(conn):
    disable_triggers(conn)
    cur = conn.cursor()

    # Получаем фильмы и их длительности
    cur.execute("SELECT id, duration FROM movie")
    movies = {row[0]: row[1] for row in cur.fetchall()}

    # Получаем залы
    cur.execute("SELECT id FROM hall")
    halls = [row[0] for row in cur.fetchall()]

    total_sessions = 0
    days_to_generate = 1  # Генерируем сеансы на сегодня

    # Для каждого зала создаем 3 сеанса
    for hall_id in halls:
        # Выбираем 3 случайных фильма
        selected_movies = random.sample(list(movies.items()), 3)

        # Времена начала сеансов с интервалом 3 часа
        start_times = [
            datetime.now().replace(hour=10, minute=0, second=0, microsecond=0),
            datetime.now().replace(hour=13, minute=0, second=0, microsecond=0),
            datetime.now().replace(hour=16, minute=0, second=0, microsecond=0)
        ]

        for movie_id, duration in selected_movies:
            start_time = start_times.pop(0)
            end_time = start_time + timedelta(minutes=duration)

            cur.execute(
                "INSERT INTO session (id, movie_id, hall_id, start_time) VALUES (%s, %s, %s, %s)",
                (uuid.uuid4(), movie_id, hall_id, start_time))
            total_sessions += 1

    conn.commit()
    enable_triggers(conn)
    print(f"Добавлено {total_sessions} сеансов")

def generate_session_seats(conn):
    cur = conn.cursor()
    cur.execute("SELECT id, hall_id FROM session")
    sessions = [(row[0], row[1]) for row in cur.fetchall()]

    total_session_seats = 0
    for session_id, hall_id in sessions:
        cur.execute("SELECT id FROM seat WHERE hall_id = %s", (hall_id,))
        seats = [row[0] for row in cur.fetchall()]

        for seat_id in seats:
            # Все места изначально свободны (status = 0)
            cur.execute(
                "INSERT INTO session_seat (id, session_id, seat_id, status) VALUES (%s, %s, %s, %s)",
                (uuid.uuid4(), session_id, seat_id, 0))
            total_session_seats += 1
    conn.commit()
    print(f"Добавлено {total_session_seats} мест на сеансах")

def generate_tickets(conn):
    cur = conn.cursor()
    # Выбираем ВСЕ места на ВСЕХ сеансах
    cur.execute("SELECT id, session_id FROM session_seat")
    session_seats = [(row[0], row[1]) for row in cur.fetchall()]

    total_tickets = 0
    for session_seat_id, session_id in session_seats:
        price = round(random.uniform(300, 1000), 2)
        # Все билеты доступны (status = 1)
        cur.execute(
            "INSERT INTO ticket (id, session_seat_id, session_id, price, status) VALUES (%s, %s, %s, %s, %s)",
            (uuid.uuid4(), session_seat_id, session_id, price, 1))
        total_tickets += 1
    conn.commit()
    print(f"Добавлено {total_tickets} билетов")
 
def generate_users(conn):
    cur = conn.cursor()
    count = min(MAX_RECORDS, 50)
    for _ in range(count):
        user_id = uuid.uuid4()
        cur.execute(
            "INSERT INTO \"user\" (id, name, birthday, login, password) VALUES (%s, %s, %s, %s, %s)",
            (user_id, fake.name(), fake.date_of_birth(), fake.user_name(), '$2a$12$SALTANDHASHEDVALUE'))
    conn.commit()
    print(f"Добавлено {count} пользователей")

def generate_admins(conn):
    cur = conn.cursor()
    cur.execute("SELECT id FROM cinema")
    cinema_ids = [row[0] for row in cur.fetchall()]
    
    for cinema_id in cinema_ids:
        cur.execute(
            "INSERT INTO admin (id, cinema_id, name, login, password) VALUES (%s, %s, %s, %s, %s)",
            (uuid.uuid4(), cinema_id, fake.name(), fake.user_name(), '$2a$12$SALTANDHASHEDVALUE'))
    conn.commit()
    print(f"Добавлено {len(cinema_ids)} администраторов")

def generate_bookings(conn):
    disable_triggers(conn)
    cur = conn.cursor()
    cur.execute("SELECT id FROM \"user\"")
    user_ids = [row[0] for row in cur.fetchall()]
    cur.execute("SELECT id, session_id FROM ticket WHERE status = 1")
    tickets = [(row[0], row[1]) for row in cur.fetchall()]
    
    total_bookings = 0
    for ticket_id, session_id in tickets:
        if total_bookings >= MAX_RECORDS:
            break
        
        # Генерируем UUID для бронирования
        booking_id = uuid.uuid4()
        booking_time = datetime.now() - timedelta(days=random.randint(1, 30))
        status = random.choices([0, 1, 2], weights=[0.7, 0.2, 0.1])[0]
        
        # Вставляем бронирование
        cur.execute(
            "INSERT INTO booking (id, ticket_id, user_id, booking_time, status) VALUES (%s, %s, %s, %s, %s)",
            (booking_id, ticket_id, random.choice(user_ids), booking_time, status))
        
        # Генерируем UUID для истории бронирования
        history_id = uuid.uuid4()
        user_id = random.choice(user_ids)
        
        # Вставляем историю бронирования
        cur.execute(
            """INSERT INTO booking_history 
            (id, booking_id, user_id, session_id, old_status, new_status, change_time) 
            VALUES (%s, %s, %s, %s, %s, %s, %s)""",
            (history_id, booking_id, user_id, session_id, 
             random.choice([0, 1, 2]), status, booking_time))
        
        total_bookings += 1
    
    conn.commit()
    enable_triggers(conn)
    print(f"Добавлено {total_bookings} бронирований")

def main():
    conn = get_db_connection()
    try:
        # generate_users(conn)
        generate_cinemas(conn)
        # generate_admins(conn)
        generate_halls(conn)
        generate_seats(conn)
        generate_movies(conn)
        # generate_sessions(conn)
        # generate_session_seats(conn)
        # generate_tickets(conn)
        # generate_bookings(conn)
        print("Генерация данных завершена успешно!")
    except Exception as e:
        print(f"Ошибка: {e}")
    finally:
        conn.close()

if __name__ == "__main__":
    main()