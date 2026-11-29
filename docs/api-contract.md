# Таблица API:

| Метод и путь | Тело | Успех | Возможная ошибка |
|--------------|------|-------|------------------|
| `GET /api/assembly` | — | `200`, массив или `[]` | — |
| `GET /api/assembly/{id}` | — | `200`, объект | `404` |
| `POST /api/assembly` | `equipmentName`, `customer`, `orderDate`, `notes` | `201`, объект `AssemblyResponse` | `400` |
| `PATCH /api/assembly/{id}/assignee` | `assigneeUserId` (int) | `200`, `AssemblyResponse` | `400`, `404` |
| `PATCH /api/assembly/{id}/status` | `status` (int: 1-New, 2-InProgress, 3-Closed, 4-Cancelled) | `200`, `AssemblyResponse` | `400`, `404`, `409` |

Статусы передаются числовыми ID для ускорения фильтрации и сортировки.
