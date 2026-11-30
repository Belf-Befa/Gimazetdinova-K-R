<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'

const router = useRouter()

// Обновляем поля под наш бэкенд
const newOrder = ref({
  equipmentName: '', 
  customer: '',      
  assemblerId: 1,    // По умолчанию назначаем Иванова (ID=1)
  notes: ''          
})

const errors = ref({ equipmentName: '', customer: '', notes: '' })
const serverError = ref('')
const isSubmitting = ref(false)

async function createOrder() {
  if (isSubmitting.value) return
  
  errors.value = { equipmentName: '', customer: '', notes: '' }
  serverError.value = ''
  
  let isValid = true

  // Валидация
  const eqNum = Number(newOrder.value.equipmentName)
  if (isNaN(eqNum) || eqNum <= 0) {
    errors.value.equipmentName = 'Укажите ID оборудования (число > 0)'
    isValid = false
  }

  const custNum = Number(newOrder.value.customer)
  if (isNaN(custNum) || custNum <= 0) {
    errors.value.customer = 'Укажите ID заказчика (число > 0)'
    isValid = false
  }

  const cleanDesc = newOrder.value.notes.trim()
  if (cleanDesc.length < 10) {
    errors.value.notes = 'Описание должно быть от 10 символов'
    isValid = false
  }

  if (!isValid) return

  isSubmitting.value = true
  try {
    await createTicket({
      equipmentName: eqNum,
      customer: custNum,
      assemblerId: Number(newOrder.value.assemblerId),
      notes: cleanDesc
    })
    
    router.push('/')
  } catch (error) {
    serverError.value = error.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Добавление нового заказа</h2>
    
    <form class="form" @submit.prevent="createOrder">
      
      <label for="equipmentName">Оборудование (ID, например: 1 — ТРМ-1)</label>
      <input id="equipmentName" type="number" v-model.number="newOrder.equipmentName" autofocus>
      <span class="error" v-if="errors.equipmentName">{{ errors.equipmentName }}</span>

      <label for="customer">Заказчик (ID, например: 1 — Ромашка)</label>
      <input id="customer" type="number" v-model.number="newOrder.customer">
      <span class="error" v-if="errors.customer">{{ errors.customer }}</span>

      <label for="assemblerId">ID Сборщика (1 — Иванов, 2 — Петров)</label>
      <input id="assemblerId" type="number" v-model.number="newOrder.assemblerId">

      <label for="notes">Описание (мин. 10 символов)</label>
      <textarea id="notes" v-model="newOrder.notes"></textarea>
      <span class="error" v-if="errors.notes">{{ errors.notes }}</span>

      <div class="server-error" v-if="serverError">{{ serverError }}</div>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём...' : 'Сохранить' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.form { display: flex; flex-direction: column; max-width: 400px; gap: 6px; }
.form label { font-weight: 500; margin-top: 10px; }
.form input, .form textarea { padding: 8px 12px; border: 1px solid #E0E0E0; border-radius: 4px; font-family: inherit; }
.form textarea { min-height: 80px; resize: vertical; }
.form button { margin-top: 16px; padding: 10px; background: #C92627; color: #FEFEFE; border: none; border-radius: 4px; cursor: pointer; font-size: 14px; }
.form button:disabled { background: #ccc; cursor: not-allowed; }

.error { color: #C92627; font-size: 13px; margin-top: -2px; margin-bottom: 5px; }
.server-error { color: #C92627; padding: 10px; background: #FDE8EA; border-radius: 4px; margin-top: 10px; border-left: 3px solid #C92627; }
</style>