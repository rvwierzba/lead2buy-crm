<template>
  <div class="card">
    <h3>Performance Detalhada por Usuário</h3>

    <table class="perf-table">
      <thead>
        <tr>
          <th>Usuário</th>
          <th>Leads</th>
          <th>Oportunidades</th>
          <th>Vendas</th>
          <th>Conversão</th>
          <th>Receita</th>
          <th>Ticket Médio</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="u in sorted" :key="u.user">
          <td class="clickable" @click="$emit('select-user', u)">{{ u.user }}</td>
          <td>{{ u.leads }}</td>
          <td>{{ u.opportunities }}</td>
          <td>{{ u.converted }}</td>
          <td>{{ u.conversionRate.toFixed(1) }}%</td>
          <td>R$ {{ u.revenue.toLocaleString('pt-BR') }}</td>
          <td>
            R$
            {{
              u.converted > 0
                ? (u.revenue / u.converted).toLocaleString('pt-BR')
                : '0'
            }}
          </td>
        </tr>
      </tbody>
    </table>

    <p v-if="sorted.length === 0" class="empty">
      Nenhum dado encontrado para este período.
    </p>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

// Ordena por receita (desc)
const sorted = computed(() => {
  return [...(store.performanceByUser || [])].sort(
    (a, b) => b.revenue - a.revenue
  )
})
</script>

<style scoped>
.perf-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 1rem;
}

.perf-table th,
.perf-table td {
  padding: 0.6rem;
  text-align: left;
  border-bottom: 1px solid var(--ui-border);
}

.perf-table th {
  background: var(--ui-bg-alt);
  color: var(--text-color);
  font-weight: 600;
}

.perf-table tr:hover {
  background: var(--ui-bg-alt);
}

.empty {
  margin-top: 1rem;
  color: var(--text-color-muted);
  font-style: italic;
}

.clickable {
  cursor: pointer;
  color: var(--primary-color);
  font-weight: 600;
}

.clickable:hover {
  opacity: 0.8;
}

</style>
