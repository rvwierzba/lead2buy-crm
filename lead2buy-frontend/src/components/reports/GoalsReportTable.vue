<template>
  <table class="table">
    <thead>
      <tr>
        <th>Mês</th>
        <th>Leads</th>
        <th>Oportunidades</th>
        <th>Convertidos</th>
        <th>Receita</th>
        <th>Taxa (%)</th>
      </tr>
    </thead>

    <tbody>
      <tr v-for="(m, i) in labels" :key="i">
        <td>{{ m }}</td>
        <td>{{ leads[i] }}</td>
        <td>{{ opportunities[i] }}</td>
        <td>{{ converted[i] }}</td>
        <td>R$ {{ revenue[i] }}</td>
        <td>{{ conversionRate[i] }}</td>
      </tr>
    </tbody>
  </table>
</template>

<script setup>
const props = defineProps({
  labels: Array,
  leads: Array,
  opportunities: Array,
  converted: Array,
  revenue: Array,
  conversionRate: Array,
})
</script>

<style scoped>
.table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 1rem;
}
.table th,
.table td {
  padding: 0.5rem;
  border-bottom: 1px solid var(--ui-border);
}
</style>
