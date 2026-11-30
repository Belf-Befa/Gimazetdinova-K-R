<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const userName = ref('')
const role = ref('')

onMounted(() => {
  userName.value = localStorage.getItem('name') || ''
  role.value = localStorage.getItem('role') || ''
})

function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('role')
  localStorage.removeItem('name')
  router.push('/login')
}
</script>

<template>
  <header class="header">
    <h1>Учёт сборки оборудования</h1>
    <nav class="actions">
      <router-link to="/">Список</router-link>
      <router-link to="/new">Создать</router-link>
      <router-link to="/login" v-if="!userName">Вход</router-link>
      
      <!-- Если вошел, показываем имя и кнопку выхода -->
      <span v-if="userName" style="margin-left: 20px; font-size: 14px;">
        ({{ userName }} | {{ role }})
        <button @click="logout" style="margin-left: 10px; cursor: pointer; background: none; border: 1px solid white; color: white; border-radius: 4px;">Выйти</button>
      </span>
    </nav>
  </header>
</template>

<style scoped>
.header {
    background: #C92627;
    color: #FEFEFE;
    padding: 18px 60px;
    display: flex;
    justify-content: space-between;
    align-items: center;
}
.actions a {
    color: #FEFEFE;
    text-decoration: none;
    font-size: 14px;
    text-transform: uppercase;
    margin-left: 20px;
}
.actions a:hover {
    text-decoration: underline;
}
</style>