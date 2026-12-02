// Данные для мока
let mockDb = [
  { 
    id: 1, 
    number: 101, 
    equipmentName: 'ТРМ-1', 
    customerName: 'ООО Ромашка', 
    statusNameRu: 'Не начато', 
    notes: 'Сборка линии розлива',
    assigneeName: 'Иванов Иван'
  },
  { 
    id: 2, 
    number: 102, 
    equipmentName: 'А-500', 
    customerName: 'АО Пиво', 
    statusNameRu: 'Сборка', 
    notes: 'Проверка электрики',
    assigneeName: 'Петров Петр'
  }
]

let nextId = 3

const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms))

export async function mockGetTickets() {
  await delay(500)
  return { ok: true, status: 200, data: [...mockDb] }
}

export async function mockCreateTicket(body) {
  await delay(500)

  if (!body.equipmentId || body.equipmentId <= 0) {
    return { ok: false, status: 400, data: { message: 'Укажите оборудование' } }
  }

  const newTicket = {
    id: nextId,
    number: 100 + nextId,
    equipmentName: `Оборудование ${body.equipmentId}`,
    customerName: `Заказчик ${body.customer}`,
    statusNameRu: 'Не начато',
    notes: body.notes,
    assigneeName: null
  }
  
  mockDb.push(newTicket)
  nextId++
  
  return { ok: true, status: 201, data: newTicket }
}
