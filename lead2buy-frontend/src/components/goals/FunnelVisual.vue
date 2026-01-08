<template>
  <div class="funnel">
    <div class="stage" v-for="s in stages" :key="s.label">
      <div class="label">{{ s.label }}</div>
      <div class="bar">
        <div class="fill" :style="{ width: s.percent + '%' }"></div>
      </div>
      <div class="value">{{ s.value }} ({{ s.percent }}%)</div>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  leads: Number,
  opportunities: Number,
  converted: Number,
})

function pct(a, b) {
  if (!a || a === 0) return 0
  return Number(((b / a) * 100).toFixed(1))
}

const stages = [
  {
    label: 'Leads',
    value: props.leads,
    percent: 100,
  },
  {
    label: 'Oportunidades',
    value: props.opportunities,
    percent: pct(props.leads, props.opportunities),
  },
  {
    label: 'Convertidos',
    value: props.converted,
    percent: pct(props.leads, props.converted),
  },
]
</script>

<style scoped>
.funnel {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.stage .label {
  font-weight: 600;
}

.bar {
  height: 10px;
  background: var(--ui-border);
  border-radius: 6px;
  overflow: hidden;
}

.fill {
  height: 100%;
  background: var(--primary-color);
}
</style>
