<template>
  <div class="card">
    <h3>Performance por Origem</h3>

    <div v-if="loading" class="loading">Carregando...</div>

    <ul v-else class="list">
      <li v-for="(s, index) in ranked" :key="index" class="item">
        <div class="left">
          <strong>{{ s.source }}</strong>
          <div class="muted">
            {{ s.leads }} leads — {{ s.conversionRate.toFixed(1) }}%
          </div>
          <div class="muted">
            Receita: R$ {{ s.revenue.toLocaleString('pt-BR') }}
          </div>
        </div>

        <div class="right">
          <div class="bar">
            <div class="bar-fill" :style="{ width: s.percent + '%' }"></div>
          </div>

          <span :class="'status ' + s.status">
            {{ s.statusLabel }}
          </span>
        </div>
      </li>

      <li v-if="ranked.length === 0" class="empty">
        Nenhuma origem encontrada.
      </li>
    </ul>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

const loading = computed(() => store.loading)

const ranked = computed(() => {
  if (!store.performanceBySource.length) return []

  const max = Math.max(...store.performanceBySource.map(s => s.converted))
  const avg = store.performanceBySource.reduce((a, b) => a + b.converted, 0) / store.performanceBySource.length

  return store.performanceBySource.map(s => {
    let status = s.status

    return {
      ...s,
      percent: max > 0 ? (s.converted / max) * 100 : 0,
      status,
      statusLabel:
        status === 'bom'
          ? 'Bom'
          : status === 'ruim'
          ? 'Ruim'
          : 'Neutro'
    }
  })
})
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}

.list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.item {
  display: flex;
  justify-content: space-between;
  padding: 0.6rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.left {
  display: flex;
  flex-direction: column;
}

.right {
  width: 180px;
  text-align: right;
}

.bar {
  background: #eee;
  height: 6px;
  border-radius: 4px;
  margin-bottom: 4px;
}

.bar-fill {
  background: var(--primary-color);
  height: 6px;
  border-radius: 4px;
}

.status {
  font-size: 0.8rem;
  padding: 2px 6px;
  border-radius: 4px;
}

.status.bom {
  background: #27ae60;
  color: #fff;
}

.status.neutro {
  background: #bdc3c7;
  color: #fff;
}

.status.ruim {
  background: #c0392b;
  color: #fff;
}

.empty {
  padding: 0.5rem;
  color: var(--text-color-muted);
}
</style>
