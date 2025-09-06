CREATE OR REPLACE FUNCTION add_user_bonus(
    p_user_id UUID,
    p_ticket_id UUID
) RETURNS VOID AS $$
DECLARE
    v_ticket_price DECIMAL(10,2);
    v_bonus_points DECIMAL(10,2);
BEGIN
    SELECT price INTO v_ticket_price
    FROM ticket
    WHERE id = p_ticket_id;

    v_bonus_points := v_ticket_price * 0.05;

    UPDATE "user"
    SET bonus_points = bonus_points + v_bonus_points
    WHERE id = p_user_id;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION remove_user_bonus(
    p_user_id UUID,
    p_ticket_id UUID
) RETURNS VOID AS $$
DECLARE
    v_ticket_price DECIMAL(10,2);
    v_bonus_points DECIMAL(10,2);
BEGIN
    SELECT price INTO v_ticket_price
    FROM ticket
    WHERE id = p_ticket_id;

    v_bonus_points := v_ticket_price * 0.05;

    UPDATE "user"
    SET bonus_points = GREATEST(bonus_points - v_bonus_points, 0)
    WHERE id = p_user_id;
END;
$$ LANGUAGE plpgsql;
