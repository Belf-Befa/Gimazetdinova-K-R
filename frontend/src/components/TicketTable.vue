<script setup>
defineProps({
  items: { type: Array, required: true }
})
</script>

<template>
  <table class="table">
    <thead>
      <tr>
        <th>№</th>
        <th>Оборудование</th>
        <th>Заказчик</th>
        <th>Статус</th>
        <th>Сборщик</th>
        <th>Примечания</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="order in items" :key="order.id">
        <td>{{ order.number }}</td>
        <td>{{ order.equipmentName || 'Не указано' }}</td>
        <td>{{ order.customerName || 'Не указано' }}</td>
        <td>{{ order.statusNameRu || 'Нет' }}</td>
        <td>{{ order.assigneeName || 'Не назначен' }}</td>
        <td>{{ order.notes }}</td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
.table {
    width: 100%;
    border-collapse: collapse;
    background: #FEFEFE;
}
.table th {
    background: #C92627;
    color: #FEFEFE;
    padding: 8px;
    text-align: left;
}
.table td {
    padding: 8px;
    border-bottom: 1px solid #E0E0E0;
}
</style>