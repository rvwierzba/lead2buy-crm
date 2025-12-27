<template>
  <div class="card">
    <h3>Mapa Geográfico (Estados & Cidades)</h3>

    <div v-if="loading">Carregando...</div>

    <div v-else>
      <div class="totals">
        <div><strong>Estados:</strong> {{ g.totals.totalStates }}</div>
        <div><strong>Cidades:</strong> {{ g.totals.totalCities }}</div>
        <div><strong>Vendas:</strong> {{ g.totals.totalSales }}</div>
        <div><strong>Receita:</strong> R$ {{ g.totals.totalRevenue.toLocaleString('pt-BR') }}</div>
      </div>

      <h4>Top Estados</h4>
      <ul class="list">
        <li v-for="(s, i) in g.states" :key="i" class="item">
          <strong>#{{ i + 1 }} {{ s.state }}</strong>
          <div class="muted">{{ s.sales }} vendas — R$ {{ s.revenue.toLocaleString('pt-BR') }}</div>
        </li>
      </ul>

      <h4>Top Cidades</h4>
      <ul class="list">
        <li v-for="(c, i) in g.cities" :key="i" class="item">
          <strong>#{{ i + 1 }} {{ c.city }}, {{ c.state }}</strong>
          <div class="muted">{{ c.sales }} vendas — R$ {{ c.revenue.toLocaleString('pt-BR') }}</div>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

const loading = computed(() => store.loading)
const g = computed(() => store.geoMap || { totals: {}, states: [], cities: [] })
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}

.totals {
  display: flex;
  gap: 1rem;
  margin-bottom: 1rem;
}

.list {
  list-style: none;
  padding: 0;
}

.item {
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.muted {
  color: var(--text-color-muted);
}
</style>
