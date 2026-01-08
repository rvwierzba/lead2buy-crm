<template>
  <div class="card">
    <h3>Insights IA</h3>

    <p class="summary">{{ insights.summary }}</p>

    <ul class="list">
      <li v-for="r in insights.recommendations.slice(0, 2)" :key="r.title">
        <strong>{{ r.title }}</strong>
        <p>{{ r.description }}</p>
      </li>
    </ul>
  </div>
</template>

<script setup>
const props = defineProps({
  insights: Object,
})
</script>

<style scoped>
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}
.summary {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}
.list {
  margin-top: 0.5rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}
</style>
