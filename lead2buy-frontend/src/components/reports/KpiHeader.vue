<template>
  <div class="kpi-grid">

    <!-- LEADS -->
    <div class="kpi-card">
      <h4>Leads</h4>
      <p class="value">{{ current?.totalLeads ?? 0 }}</p>

      <p class="variation" :style="{ color: color(leadVar) }">
        {{ arrow(leadVar) }} {{ leadVar }}%
      </p>
    </div>

    <!-- OPORTUNIDADES -->
    <div class="kpi-card">
      <h4>Oportunidades</h4>
      <p class="value">{{ current?.opportunities ?? 0 }}</p>

      <p class="variation" :style="{ color: color(oppVar) }">
        {{ arrow(oppVar) }} {{ oppVar }}%
      </p>
    </div>

    <!-- VENDAS -->
    <div class="kpi-card">
      <h4>Vendas</h4>
      <p class="value">{{ current?.converted ?? 0 }}</p>

      <p class="variation" :style="{ color: color(convVar) }">
        {{ arrow(convVar) }} {{ convVar }}%
      </p>
    </div>

    <!-- RECEITA -->
    <div class="kpi-card">
      <h4>Receita</h4>
      <p class="value">
        R$ {{ (current?.revenue ?? 0).toLocaleString('pt-BR') }}
      </p>

      <p class="variation" :style="{ color: color(revVar) }">
        {{ arrow(revVar) }} {{ revVar }}%
      </p>
    </div>

  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

// Dados do comparativo
const current = computed(() => store.funnelCompare?.current || null)
const previous = computed(() => store.funnelCompare?.previous || null)

// Função de variação %
function variation(curr, prev) {
  if (prev === 0 || prev === null || prev === undefined) return 0
  return Number((((curr - prev) / prev) * 100).toFixed(1))
}

// Setinha
function arrow(value) {
  if (value > 0) return '↑'
  if (value < 0) return '↓'
  return '—'
}

// Cor
function color(value) {
  if (value > 0) return 'var(--success)'
  if (value < 0) return 'var(--danger)'
  return 'var(--text-color-muted)'
}

// KPIs calculados
const leadVar = computed(() =>
  variation(current.value?.totalLeads, previous.value?.totalLeads)
)

const oppVar = computed(() =>
  variation(current.value?.opportunities, previous.value?.opportunities)
)

const convVar = computed(() =>
  variation(current.value?.converted, previous.value?.converted)
)

const revVar = computed(() =>
  variation(current.value?.revenue, previous.value?.revenue)
)
</script>

<style scoped>
.kpi-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.kpi-card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 8px;
  padding: 1rem;
  text-align: center;
}

.kpi-card h4 {
  margin: 0;
  font-size: 0.9rem;
  color: var(--text-color-muted);
}

.value {
  margin-top: 0.4rem;
  font-size: 1.8rem;
  font-weight: bold;
}

.variation {
  margin-top: 0.3rem;
  font-size: 0.9rem;
  font-weight: 600;
}
</style>
