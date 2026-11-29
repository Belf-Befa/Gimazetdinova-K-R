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

3. Задать строку подключения локально (пароль не попадает в Git):
   `cd backend`  
   `dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_assembly;Username=postgres;Password=ВАШ_ПАРОЛЬ"`

4. Запустить API:
   `dotnet run`
