<template>
  <div class="card">
    <h3>Funil de Conversão</h3>

    <div v-if="loading" class="loading">Carregando...</div>

    <div v-else class="grid">
      <div class="box">
        <h4>Leads</h4>
        <p class="value">{{ f.totalLeads }}</p>
      </div>

      <div class="box">
        <h4>Oportunidades</h4>
        <p class="value">{{ f.opportunities }}</p>
        <p class="muted">{{ f.efficiencyLeadToOpp.toFixed(1) }}%</p>
      </div>

      <div class="box">
        <h4>Convertidos</h4>
        <p class="value">{{ f.converted }}</p>
        <p class="muted">{{ f.efficiencyOppToSale.toFixed(1) }}%</p>
      </div>

      <div class="box">
        <h4>Eficiência Global</h4>
        <p class="value">{{ f.efficiencyGlobal.toFixed(1) }}%</p>
      </div>

      <div class="box">
        <h4>Receita Potencial</h4>
        <p class="value">R$ {{ f.potentialRevenue.toLocaleString('pt-BR') }}</p>
      </div>

      <div class="box">
        <h4>Receita Real</h4>
        <p class="value">R$ {{ f.revenue.toLocaleString('pt-BR') }}</p>
      </div>

      <div class="box">
        <h4>Ticket Médio</h4>
        <p class="value">R$ {{ f.ticket.toLocaleString('pt-BR') }}</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

const loading = computed(() => store.loading)
const f = computed(() => store.funnel || {})
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}

.grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1rem;
}

.box {
  background: var(--ui-bg);
  padding: 1rem;
  border-radius: 6px;
  text-align: center;
}

.value {
  font-size: 1.4rem;
  font-weight: bold;
}

.muted {
  color: var(--text-color-muted);
  font-size: 0.85rem;
}
</style>
