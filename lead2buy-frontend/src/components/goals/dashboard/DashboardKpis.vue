<template>
  <div class="card kpi-card">
    <h3>KPIs Gerais</h3>

    <div class="kpi-grid">
      <div class="kpi">
        <span class="label">Leads</span>
        <strong>{{ report.leads.real }}</strong>
      </div>

      <div class="kpi">
        <span class="label">Oportunidades</span>
        <strong>{{ report.opportunities.real }}</strong>
      </div>

      <div class="kpi">
        <span class="label">Convertidos</span>
        <strong>{{ report.converted.real }}</strong>
      </div>

      <div class="kpi">
        <span class="label">Receita</span>
        <strong>R$ {{ format(report.revenue.real) }}</strong>
      </div>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  report: { type: Object, required: true },
})

function format(value) {
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
}
</script>

<style scoped>
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}

.kpi-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 0.75rem;
}

.label {
  font-size: 0.75rem;
  color: var(--text-color-muted);
}
</style>
