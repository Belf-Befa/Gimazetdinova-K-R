# ЛР8: REST — создание, чтение, назначение и статус

## Маршруты

| Метод и путь | Успех | Назначение |
|---|---|---|
| GET /api/assembly | 200 | список, включая `[]` |
| GET /api/assembly/{id} | 200 / 404 | одна запись |
| POST /api/assembly | 201 / 400 | создание, сервер задаёт `id`, `number`, `status=1 (New)` |
| PATCH /api/assembly/{id}/assignee | 200 / 400 / 404 | назначение исполнителя |
| PATCH /api/assembly/{id}/status | 200 / 400 / 404 / 409 | смена статуса |

## Коды отказов

| Код | Когда |
|---|---|
| 400 | не прошла валидация, внешнего ключа не существует |
| 404 | записи с таким `id` нет |
| 409 | переход статуса противоречит процессу |
| 500 | необработанный сбой |

## Коллекция

`docs/api-collection/assembly.postman_collection.json`

1. GET список — 200
   <img width="737" height="703" alt="{4080BEA6-054B-4920-B59C-496F258245D4}" src="https://github.com/user-attachments/assets/387f9164-c99c-41bd-8eaa-a77303d6c3db" />

2. GET по id — 200
   <img width="740" height="574" alt="{7BCE5DE3-99EE-443A-8997-D83D85BC37FC}" src="https://github.com/user-attachments/assets/cbd6c4c6-373f-43b2-b17c-da2e476273bf" />

3. GET несуществующего — 404
   <img width="734" height="393" alt="{5DA382E1-3597-42DA-85B2-7CFEBCECC33B}" src="https://github.com/user-attachments/assets/dc13311d-a71d-4454-96b4-df5c9f01a775" />

4. POST успешный — 201
   <img width="734" height="570" alt="{84650939-3767-489A-B1EF-E3CEB594B769}" src="https://github.com/user-attachments/assets/2f363384-c381-4e72-a06c-569e438d6066" />

5. POST с некорректным телом — 400
   <img width="735" height="504" alt="{A04D38DB-45DC-4FCC-8204-06722FB1338E}" src="https://github.com/user-attachments/assets/de6a94fc-9ffd-4341-ae66-1c6865280b80" />

6. PATCH /assignee — 200
   <img width="736" height="565" alt="{F525685C-0C04-45F8-8F52-9AAD587F422C}" src="https://github.com/user-attachments/assets/489f453c-5e42-46aa-8640-c49cf7fde631" />

7. PATCH /status InProgress — 200
   <img width="734" height="562" alt="{D9A31A93-BC68-479A-9FB9-42C6A3152AAD}" src="https://github.com/user-attachments/assets/88ae2ea6-1540-4b4c-98fa-7565a1e684b8" />

8. PATCH /status конфликт — 409
   <img width="734" height="349" alt="{BAB1BBFA-83A2-48A3-A1B3-A24DC41B3838}" src="https://github.com/user-attachments/assets/f4b6d135-a2ed-45d9-945e-90d4c34de14d" />
