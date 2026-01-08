<template>
  <div class="origin-card" :class="statusClass">
    <div class="header">
      <h4>{{ origin.name }}</h4>
      <span class="badge" :class="statusClass">{{ statusLabel }}</span>
    </div>

    <div class="metrics">
      <div class="metric">
        <span class="label">Leads</span>
        <strong>{{ origin.leads }}</strong>
      </div>

      <div class="metric">
        <span class="label">Crescimento</span>
        <strong :class="growthClass">
          {{ origin.growth > 0 ? '+' : '' }}{{ origin.growth }}%
        </strong>
      </div>

      <div class="metric">
        <span class="label">Receita</span>
        <strong>R$ {{ format(origin.revenue) }}</strong>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  origin: { type: Object, required: true },
})

function format(value) {
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
}

const statusClass = computed(() => {
  if (props.origin.status === 'good') return 'good'
  if (props.origin.status === 'neutral') return 'neutral'
  return 'bad'
})

const statusLabel = computed(() => {
  if (props.origin.status === 'good') return 'Bom'
  if (props.origin.status === 'neutral') return 'Neutro'
  return 'Ruim'
})

const growthClass = computed(() => {
  return props.origin.growth >= 0 ? 'positive' : 'negative'
})
</script>

<style scoped>
.origin-card {
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
  background: var(--ui-bg);
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.origin-card.good {
  border-left: 4px solid #16a34a;
}
.origin-card.neutral {
  border-left: 4px solid #f59e0b;
}
.origin-card.bad {
  border-left: 4px solid #dc2626;
}

.header {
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

.badge.good {
  background: #16a34a;
}
.badge.neutral {
  background: #f59e0b;
}
.badge.bad {
  background: #dc2626;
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

.positive {
  color: #16a34a;
}
.negative {
  color: #dc2626;
}
</style>
