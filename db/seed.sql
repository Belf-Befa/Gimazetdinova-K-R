-- 1. Пользователи
-- Пароль для всех: Passw0rd! (хэши сгенерированы через ASP.NET Identity PasswordHasher)
INSERT INTO users (email, password_hash, name, role) VALUES 
('admin@example.com',  'AQAAAAIAAYagAAAAEE6EXNrxI4KjYo8qi6RGCLCkX1eF/2sZqMizzwignPzKWbbcSQp1QJBaUVkdegahCg==', 'Администратор', 'admin'),
('editor@example.com', 'AQAAAAIAAYagAAAAEE6EXNrxI4KjYo8qi6RGCLCkX1eF/2sZqMizzwignPzKWbbcSQp1QJBaUVkdegahCg==', 'Редактор', 'editor'),
('ivanov@example.com', 'AQAAAAIAAYagAAAAEE6EXNrxI4KjYo8qi6RGCLCkX1eF/2sZqMizzwignPzKWbbcSQp1QJBaUVkdegahCg==', 'Иванов Иван', 'reader'),
('petrov@example.com', 'AQAAAAIAAYagAAAAEE6EXNrxI4KjYo8qi6RGCLCkX1eF/2sZqMizzwignPzKWbbcSQp1QJBaUVkdegahCg==', 'Петров Петр', 'reader')
ON CONFLICT (email) DO NOTHING;

-- 2. Категории и модели оборудования
INSERT INTO equipment_categories (name, color_id) VALUES 
('ТРМ', 1),
('Автомат выдува', 2)
ON CONFLICT (name) DO NOTHING;

INSERT INTO equipment_models (category_id, name) VALUES 
(1, 'ТРМ-1'),
(1, 'ТРМ-2'),
(2, 'А-500')
ON CONFLICT (name) DO NOTHING;

-- 3. Заказчики
INSERT INTO customers (name) VALUES 
('ООО Ромашка'),
('АО Пиво')
ON CONFLICT (name) DO NOTHING;

-- 4. Сборщики (привязка к пользователям по email)
-- Иванов -> reader (id=3), Петров -> reader (id=4)
INSERT INTO assemblers (name, user_id) 
SELECT 'Иванов Иван', id FROM users WHERE email = 'ivanov@example.com'
ON CONFLICT (name) DO UPDATE SET user_id = EXCLUDED.user_id;

INSERT INTO assemblers (name, user_id) 
SELECT 'Петров Петр', id FROM users WHERE email = 'petrov@example.com'
ON CONFLICT (name) DO UPDATE SET user_id = EXCLUDED.user_id;

-- 5. Электрики
INSERT INTO electricians (name) VALUES 
('Сидоров Сидор')
ON CONFLICT (name) DO NOTHING;

-- 6. Статусы
INSERT INTO statuses (name) VALUES 
('New'), 
('InProgress'), 
('Closed'), 
('Cancelled')
ON CONFLICT (name) DO NOTHING;

-- 7. Заказы (assembly)
-- Заказ 1: назначен Иванов (assembler_id=1), статус New
-- Заказ 2: назначен Петров (assembler_id=2), статус InProgress
INSERT INTO assembly (number, equipment_name, order_date, customer, status, assembler_id, created_by_user_id) VALUES 
(101, 1, '2026-10-01', 1, 1, 1, 1), 
(102, 3, '2026-10-02', 2, 2, 2, 1);