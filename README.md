Тема: Разработка web-приложения управления сборкой оборудования для промышленного предприятия  
ФИО: Гимазетдинова Камиля Равилевна  
Группа: ТРИС-1-23  
Стек: Vue 3 + ASP.NET Core + PostgreSQL  
Статус темы:  

## Запуск клиента (Vue 3)

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно http://localhost:5173

## Запуск сервера (C# ASP.NET Core)

```bash
cd backend
dotnet restore
dotnet run
```

API: http://localhost:5000  
Swagger: http://localhost:5000/swagger  
Health: http://localhost:5000/health  

## Развёртывание базы данных и настройка

1. Создать базу данных в PostgreSQL:  
   `createdb -U postgres course_assembly`

2. Применить SQL-скрипты из папки `db/`:  
   `psql -U postgres -d course_assembly -f db/schema.sql`  
   `psql -U postgres -d course_assembly -f db/seed.sql`

3. Задать строку подключения локально:
   `cd backend`  
   `dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_assembly;Username=postgres;Password=ВАШ_ПАРОЛЬ"`

4. Запустить API:
   `cd backend`  
   `dotnet restore`  
   `dotnet run`  

5. Запустить Vue 3:
   `cd frontend`   
   `npm install`  
   `npm run dev`  
   Открыть http://localhost:5173

## Учебные логины и пароли:

Пароль для всех: `Passw0rd!`  

Администратор: `admin@example.com`  
Редактор: `editor@example.com`  
Сборщики: `ivanov@example.com`, `petrov@example.com`  

## Проверочный сценарий

1. Войдите в UI как `admin@example.com`.

2. Создайте заказ (например, Оборудование: 1, Заказчик: 1, Сборщик: 1, Описание: "Проверочный сценарий").

3. Запомните номер заказа (ID) в таблице.

4. Войдите как `ivanov@example.com`. Измените статус созданного заказа на "Сборка" (через API или UI).

5. Убедитесь, что статус изменился.

6. Перезапустите сервер backend (Ctrl+C и dotnet run). Обновите страницу. Заказ и его статус должны сохраниться.

## Известные ограничения

Смотрите `docs/known-defects.md`.
