<template>
  <div class="card">
    <h3>Top 3 Origens</h3>

    <ul class="list">
      <li v-for="o in origins" :key="o.name">
        <strong>{{ o.name }}</strong>
        <span>{{ o.leads }} leads</span>
      </li>
    </ul>
  </div>
</template>

<script setup>
const props = defineProps({
  origins: { type: Array, required: true },
})
</script>

<style scoped>
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}

.list {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.list li {
  display: flex;
  justify-content: space-between;
}
</style>
