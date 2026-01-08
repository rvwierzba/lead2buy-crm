<template>
  <div class="card">
    <h3>Funil</h3>

    <div class="funnel">
      <div class="block leads">{{ funnel.leads }} Leads</div>
      <div class="block opps">{{ funnel.opportunities }} Oportunidades</div>
      <div class="block conv">{{ funnel.converted }} Convertidos</div>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  funnel: { type: Object, required: true },
})
</script>

<style scoped>
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}

.funnel {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.block {
  padding: 0.5rem;
  border-radius: 6px;
  color: #fff;
  font-weight: bold;
  text-align: center;
}

.leads {
  background: #3b82f6;
}
.opps {
  background: #f59e0b;
}
.conv {
  background: #16a34a;
}
</style>
