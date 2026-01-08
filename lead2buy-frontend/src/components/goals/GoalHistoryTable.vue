<template>
  <table class="table">
    <thead>
      <tr>
        <th>Usuário</th>
        <th>Período</th>
        <th>Leads</th>
        <th>Oportunidades</th>
        <th>Convertidos</th>
        <th>Receita</th>
        <th>Taxa (%)</th>
      </tr>
    </thead>

    <tbody>
      <tr v-for="item in history" :key="item.id">
        <td>{{ getUserName(item.userId) }}</td>
        <td>{{ item.period }}</td>
        <td>{{ item.leads }}</td>
        <td>{{ item.opportunities }}</td>
        <td>{{ item.converted }}</td>
        <td>R$ {{ item.revenue }}</td>
        <td>{{ item.conversionRate }}</td>
      </tr>

      <tr v-if="history.length === 0">
        <td colspan="7" class="empty">Nenhum registro encontrado.</td>
      </tr>
    </tbody>
  </table>
</template>

<script setup>
const props = defineProps({
  history: Array,
  users: Array,
})

function getUserName(id) {
  return props.users.find((u) => u.id === id)?.name ?? '—'
}
</script>

<style scoped>
.table {
  width: 100%;
  border-collapse: collapse;
}
.table th,
.table td {
  padding: 0.5rem;
  border-bottom: 1px solid var(--ui-border);
}
.empty {
  text-align: center;
  padding: 1rem;
}
</style>
