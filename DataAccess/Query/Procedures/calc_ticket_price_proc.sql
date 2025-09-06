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