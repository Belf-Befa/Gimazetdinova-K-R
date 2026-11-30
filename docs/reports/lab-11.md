# Лабораторная работа 11

## Скриншоты

### 1. Вход в систему (JWT)
В ответ на `POST /api/auth/login` сервер возвращает токен и роль.
<img width="735" height="399" alt="{BAD5FE50-7335-49FD-989C-7F6536C9E24E}" src="https://github.com/user-attachments/assets/1ef2d84e-a549-4157-bc54-0dbfde939506" />

### 2. Гость не может создать заказ (401 Unauthorized)
Без заголовка `Authorization` сервер отклоняет запрос.
<img width="1280" height="558" alt="image" src="https://github.com/user-attachments/assets/53174af0-fa5e-4b8a-98ca-f9259e1b1a0c" />

### 3. Сборщик не может создать заказ (403 Forbidden)
Пользователь `ivanov@example.com` (роль `reader`) пытается сделать POST. Сервер отказывает.
<img width="1280" height="520" alt="image" src="https://github.com/user-attachments/assets/39c13f88-8f8b-4099-b853-c0449431bdac" />

### 4. Сборщик меняет статус своего заказа (200 OK)
Иванов (`assembler_id = 1`) переводит свой заказ в `InProgress`.
<img width="1280" height="989" alt="image" src="https://github.com/user-attachments/assets/7547c8fb-421e-485d-b03e-fa49e6782401" />

### 5. Сборщик не может менять чужой заказ (403 Forbidden)
Иванов пытается изменить статус заказа Петрова (`assembler_id = 2`). Сервер отказывает.
<img width="1280" height="626" alt="image" src="https://github.com/user-attachments/assets/8c56d7f9-3ca3-4651-8229-f77d0023c59c" />

### 6. Защита от XSS
В примечании заказа сохранена строка `<script>alert(1)</script>`. Vue выводит её как текст, скрипт не выполняется.
<img width="1165" height="379" alt="image" src="https://github.com/user-attachments/assets/16db7c3f-1de2-4572-a088-533680bba458" />

### 7. Хэширование паролей
В таблице `users` в PostgreSQL лежат BCrypt-хэши, а не открытые пароли.
<img width="986" height="486" alt="image" src="https://github.com/user-attachments/assets/1cba495a-a214-47ab-a29d-aa81b7d3078f" />
