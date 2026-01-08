<template>
  <div class="ranking-card" :class="{ top1: index === 1 }">
    <div class="header">
      <h4>#{{ index }} — {{ item.name }}</h4>
      <span class="score">Score {{ item.score }}</span>
    </div>

    <div class="metrics">
      <div class="metric">
        <span class="label">Leads</span>
        <strong>{{ item.leads }}</strong>
      </div>

      <div class="metric">
        <span class="label">Convertidos</span>
        <strong>{{ item.converted }}</strong>
      </div>

      <div class="metric">
        <span class="label">Conversão</span>
        <strong>{{ item.conversion }}%</strong>
      </div>

      <div class="metric">
        <span class="label">Receita</span>
        <strong>R$ {{ format(item.revenue) }}</strong>
      </div>
    </div>

    <div class="footer">
      <span class="badge" :class="statusClass">{{ statusLabel }}</span>
      <span class="compare">
        vs média do time:
        <strong :class="compareClass">
          {{ item.diffTeam > 0 ? '+' : '' }}{{ item.diffTeam }}%
        </strong>
      </span>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  item: { type: Object, required: true },
  index: { type: Number, required: true },
})

function format(value) {
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
}

const statusClass = computed(() => {
  if (props.item.conversion >= 20) return 'excellent'
  if (props.item.conversion >= 10) return 'good'
  return 'bad'
})

const statusLabel = computed(() => {
  if (props.item.conversion >= 20) return 'Excelente'
  if (props.item.conversion >= 10) return 'Bom'
  return 'Abaixo'
})

const compareClass = computed(() => {
  return props.item.diffTeam >= 0 ? 'positive' : 'negative'
})
</script>

<style scoped>
.ranking-card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.ranking-card.top1 {
  border-left: 4px solid #16a34a;
  background: rgba(22, 163, 74, 0.08);
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.score {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}

.metrics {
  display: flex;
  justify-content: space-between;
}

.metric {
  display: flex;
  flex-direction: column;
  gap: 0.1rem;
}

.label {
  font-size: 0.75rem;
  color: var(--text-color-muted);
}

.footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.badge {
  padding: 0.2rem 0.5rem;
  border-radius: 999px;
  font-size: 0.75rem;
  color: #fff;
}

.badge.excellent {
  background: #16a34a;
}
.badge.good {
  background: #f59e0b;
}
.badge.bad {
  background: #dc2626;
}

.positive {
  color: #16a34a;
}
.negative {
  color: #dc2626;
}
</style>
