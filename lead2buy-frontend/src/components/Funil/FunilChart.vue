<template>
  <div class="funnel-chart">
    <div v-for="(item, index) in data" :key="index" class="funnel-step">
      <div class="bar" :style="{ width: item.valor + 'px' }"></div>
      <div class="label">{{ item.etapa }}: {{ item.valor }}</div>
    </div>
  </div>
</template>

<script setup>
defineProps({ data: Array });
</script>

<style scoped>
.funnel-chart {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}
.funnel-step {
  display: flex;
  align-items: center;
  gap: 1rem;
}
.bar {
  height: 24px;
  background-color: var(--primary-color);
  border-radius: 4px;
}
.label {
  font-weight: 600;
  color: var(--text-color);
}
</style>
