// Убираем мок и импортируем работу с реальным API
const USE_MOCK = false 
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

// Вспомогательная функция для получения токена
function getAuthHeader() {
  const token = localStorage.getItem('token')
  return token ? { 'Authorization': `Bearer ${token}` } : {}
}

export async function getTickets() {
  const response = await fetch(`${baseUrl}/api/assembly`, {
    headers: {
      ...getAuthHeader()
    }
  })
  
  if (!response.ok) {
    if (response.status === 401) throw new Error('Вы не авторизованы. Войдите в систему.')
    throw new Error(`Ошибка HTTP: ${response.status}`)
  }
  return await response.json()
}

export async function createTicket(body) {
  const response = await fetch(`${baseUrl}/api/assembly`, {
    method: 'POST',
    headers: { 
      'Content-Type': 'application/json',
      ...getAuthHeader()
    },
    body: JSON.stringify(body)
  })
  
  if (!response.ok) {
    if (response.status === 401) throw new Error('Вы не авторизованы.')
    if (response.status === 403) throw new Error('У вас нет прав на создание заказа (нужна роль admin).')
    if (response.status === 400) {
      const errorData = await response.json()
      throw new Error(errorData.title || 'Проверьте поля')
    }
    throw new Error(`Ошибка HTTP: ${response.status}`)
  }
  return await response.json()
}

// Добавим функцию для логина
export async function loginUser(email, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password })
  })

  if (!response.ok) {
    throw new Error('Неверный email или пароль')
  }
  
  const data = await response.json()
  localStorage.setItem('token', data.token) // Сохраняем токен
  localStorage.setItem('role', data.role)
  localStorage.setItem('name', data.name)
  
  return data
}