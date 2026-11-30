<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { loginUser } from '../api/tickets.js' // Импортируем функцию логина

const router = useRouter()
const email = ref('')
const password = ref('')
const error = ref('')
const isSubmitting = ref(false)

async function handleLogin() {
  error.value = ''
  isSubmitting.value = true
  try {
    await loginUser(email.value, password.value)
    router.push('/') // После успеха переходим на главную
  } catch (err) {
    error.value = err.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Вход в систему</h2>
    <form class="form" @submit.prevent="handleLogin">
      
      <label for="email">Email</label>
      <input id="email" v-model="email" type="email" autofocus required>

      <label for="password">Пароль</label>
      <input id="password" v-model="password" type="password" required>

      <div v-if="error" class="error">{{ error }}</div>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим...' : 'Войти' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.form { display: flex; flex-direction: column; max-width: 400px; gap: 6px; }
.form label { font-weight: 500; margin-top: 10px; }
.form input { padding: 8px 12px; border: 1px solid #E0E0E0; border-radius: 4px; }
.form button { margin-top: 16px; padding: 10px; background: #C92627; color: #FEFEFE; border: none; border-radius: 4px; cursor: pointer; }
</style>