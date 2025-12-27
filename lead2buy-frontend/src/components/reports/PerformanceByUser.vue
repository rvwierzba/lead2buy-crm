<template>
  <div class="card">
    <h3>Performance por Responsável</h3>

    <div v-if="loading" class="loading">Carregando...</div>

    <ul v-else class="list">
      <li v-for="(u, index) in ranked" :key="index" class="item">
        <div class="left">
          <div class="rank">#{{ index + 1 }}</div>

          <div>
            <strong>{{ u.user }}</strong>
            <div class="muted">
              {{ u.leads }} leads — {{ u.conversionRate.toFixed(1) }}%
            </div>
            <div class="muted">
              Receita: R$ {{ u.revenue.toLocaleString('pt-BR') }}
            </div>
          </div>
        </div>

        <div class="right">
          <div class="bar">
            <div class="bar-fill" :style="{ width: u.percent + '%' }"></div>
          </div>

          <span :class="'status ' + u.status">
            {{ u.statusLabel }}
          </span>
        </div>
      </li>

      <li v-if="ranked.length === 0" class="empty">
        Nenhum responsável encontrado.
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
  if (!store.performanceByUser.length) return []

  const max = Math.max(...store.performanceByUser.map(u => u.score))

  return store.performanceByUser.map(u => {
    return {
      ...u,
      percent: max > 0 ? (u.score / max) * 100 : 0,
      statusLabel:
        u.status === 'bom'
          ? 'Bom'
          : u.status === 'ruim'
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
  gap: 0.8rem;
}

.rank {
  font-weight: bold;
  font-size: 1.1rem;
  width: 30px;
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
