<template>
  <div class="funnel-chart">
    <div
      v-for="(item, index) in data"
      :key="index"
      class="funnel-step"
    >
      <div
        class="bar"
        :style="{ width: (item.count * 12) + 'px' }"
      ></div>

      <div class="label">
        {{ item.stageName }}: {{ item.count }}
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  data: {
    type: Array,
    required: true
  }
});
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
  transition: width 0.3s ease;
}

.label {
  font-weight: 600;
  color: var(--text-color);
}
</style>
