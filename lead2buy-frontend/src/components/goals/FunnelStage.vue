<template>
  <div class="stage">
    <h4>{{ title }}</h4>
    <strong class="value">{{ value }}</strong>
    <span class="percent">{{ percent }}%</span>
  </div>
</template>

<script setup>
const props = defineProps({
  title: String,
  value: Number,
  percent: Number,
})
</script>

<style scoped>
.stage {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
  text-align: center;
}

.value {
  font-size: 1.4rem;
}

.percent {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}
</style>
