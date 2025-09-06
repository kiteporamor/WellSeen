CREATE INDEX idx_booking_user_id ON booking(user_id);
CREATE INDEX idx_booking_ticket_id ON booking(ticket_id);
CREATE INDEX idx_user_bonus_points ON "user"(bonus_points) WHERE bonus_points > 50;
CREATE INDEX idx_ticket_session_id ON ticket(session_id);
CREATE INDEX idx_session_movie_id ON session(movie_id);