-- 1. Фильтр и сортировка
SELECT number, serial_number, status, created_at
FROM assembly
WHERE status = 1 -- (ID статуса New)
ORDER BY created_at DESC;

-- 2. JOIN
SELECT a.number, em.name AS equipment, c.name AS customer, s.name AS status
FROM assembly AS a
JOIN customers AS c ON c.id = a.customer
JOIN equipment_models AS em ON em.id = a.equipment_id
JOIN statuses AS s ON s.id = a.status
ORDER BY a.created_at DESC;

-- 3. GROUP BY
SELECT s.name AS status, COUNT(*) AS count
FROM assembly AS a
JOIN statuses AS s ON s.id = a.status
GROUP BY s.name
ORDER BY s.name;

-- 4. Проверка CHECK
DO $$
BEGIN
    INSERT INTO statuses (name) VALUES ('Done');
    RAISE NOTICE 'Ошибка: вставка статуса Done прошла успешно (CHECK не сработал!)';
EXCEPTION
    WHEN check_violation THEN
        RAISE NOTICE 'OK: CHECK сработал, статус Done не добавлен';
END $$;

-- 5. Проверка FK
DO $$
BEGIN
    INSERT INTO assembly (number, equipment_id, customer, status, created_by_user_id)
    VALUES (999, 999, 1, 1, 1);
    RAISE NOTICE 'Ошибка: вставка заказа с несуществующим оборудованием прошла (FK не сработал!)';
EXCEPTION
    WHEN foreign_key_violation THEN
        RAISE NOTICE 'OK: FK сработал, заказ с id=999 не добавлен';
END $$;

-- 6. Контроль: после проверок данные не изменились
SELECT COUNT(*) AS total_assemblies FROM assembly;
