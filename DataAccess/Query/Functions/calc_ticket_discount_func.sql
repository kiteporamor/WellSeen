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
    
    RETURN v_discount;
END;
$$ LANGUAGE plpgsql;
