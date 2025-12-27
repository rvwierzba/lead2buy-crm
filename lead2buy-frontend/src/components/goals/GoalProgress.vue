<template>
  <div class="goal-progress">
    <div class="header">
      <span class="label">{{ label }}</span>
      <span class="value">
        {{ currentLabel }} / {{ goalLabel }}
      </span>
    </div>

    <div class="bar">
      <div
        class="fill"
        :class="statusClass"
        :style="{ width: percent + '%' }"
      ></div>
    </div>

    <div class="footer">
      <span class="percent">{{ percent }}%</span>
      <span class="status" :class="statusClass">
        {{ statusText }}
      </span>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  label: { type: String, required: true },
  current: { type: Number, default: 0 },
  goal: { type: Number, default: 0 },
  isCurrency: { type: Boolean, default: false }
})

const percent = computed(() => {
  if (!props.goal || props.goal === 0) return 0
  return Math.min(999, Math.round((props.current / props.goal) * 100))
})

const statusClass = computed(() => {
  if (percent.value === 0 && !props.goal) return ''
  if (percent.value >= 100) return 'ok'
  if (percent.value >= 70) return 'warn'
  return 'bad'
})

const statusText = computed(() => {
  if (!props.goal || props.goal === 0) return 'Sem meta'
  if (percent.value >= 100) return 'Meta atingida'
  if (percent.value >= 70) return 'Próximo da meta'
  return 'Abaixo da meta'
})

const currentLabel = computed(() => {
  if (props.isCurrency) return `R$ ${props.current ?? 0}`
  return props.current ?? 0
})

const goalLabel = computed(() => {
  if (!props.goal || props.goal === 0) return '-'
  if (props.isCurrency) return `R$ ${props.goal}`
  return props.goal
})
</script>

<style scoped>
.goal-progress {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.header {
  display: flex;
  justify-content: space-between;
  font-size: 0.9rem;
}

.label {
  font-weight: 600;
}

.value {
  color: var(--text-color-muted);
}

.bar {
  width: 100%;
  height: 8px;
  background: var(--ui-muted-bg, #eee);
  border-radius: 999px;
  overflow: hidden;
}

.fill {
  height: 100%;
  border-radius: 999px;
  transition: width 0.25s ease;
}

.fill.ok {
  background: #22c55e;
}

.fill.warn {
  background: #eab308;
}

.fill.bad {
  background: #ef4444;
}

.footer {
  display: flex;
  justify-content: space-between;
  font-size: 0.8rem;
}

.percent {
  font-weight: 500;
}

.status {
  font-weight: 500;
}

.status.ok {
  color: #16a34a;
}

.status.warn {
  color: #ca8a04;
}

.status.bad {
  color: #dc2626;
}
</style>
