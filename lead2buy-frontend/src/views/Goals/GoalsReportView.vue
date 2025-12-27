<template>
  <DefaultLayout>
    <div class="page-header">
      <div>
        <h2>Insights de Metas</h2>
        <p class="subtitle">Análise detalhada das metas e resultados</p>
      </div>

      <div class="actions">
        <input
          type="month"
          v-model="period"
          @change="reload"
          class="filter-input"
        />

        <select v-model="selectedUser" @change="reload" class="filter-input">
          <option value="">Todos os responsáveis</option>
          <option v-for="u in users" :key="u.id" :value="u.id">
            {{ u.name }}
          </option>
        </select>

        <button class="btn" @click="reload" :disabled="loading">
          Atualizar
        </button>
      </div>
    </div>

    <div v-if="loading" class="loading">Carregando relatório...</div>
    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="!loading" class="content">

      <!-- ===================== -->
      <!-- CARDS DE KPI (TOPO) -->
      <!-- ===================== -->
      <div class="kpi-grid">
        <div class="kpi-card">
          <span class="label">Leads Totais</span>
          <strong class="value">{{ report.leads.real }}</strong>
          <span class="meta">
            Meta: {{ report.leads.meta }}
            <span :class="['badge', getBadgeClass(leadsPercent)]">
              {{ leadsPercent }}%
            </span>
          </span>
        </div>

        <div class="kpi-card">
          <span class="label">Oportunidades</span>
          <strong class="value">{{ report.opportunities.real }}</strong>
          <span class="meta">
            Meta: {{ report.opportunities.meta }}
            <span :class="['badge', getBadgeClass(oppsPercent)]">
              {{ oppsPercent }}%
            </span>
          </span>
        </div>

        <div class="kpi-card">
          <span class="label">Convertidos</span>
          <strong class="value">{{ report.converted.real }}</strong>
          <span class="meta">
            Meta: {{ report.converted.meta }}
            <span :class="['badge', getBadgeClass(convertedPercent)]">
              {{ convertedPercent }}%
            </span>
          </span>
        </div>

        <div class="kpi-card">
          <span class="label">Receita</span>
          <strong class="value">R$ {{ formatCurrency(report.revenue.real) }}</strong>
          <span class="meta">
            Meta: R$ {{ formatCurrency(report.revenue.meta) }}
            <span :class="['badge', getBadgeClass(revenuePercent)]">
              {{ revenuePercent }}%
            </span>
          </span>
        </div>
      </div>

      <!-- ===================== -->
      <!-- GRÁFICOS -->
      <!-- ===================== -->
      <div class="charts-grid">
        <div class="card">
          <h3>Leads</h3>
          <ReportChart :meta="report.leads.meta" :real="report.leads.real" />
        </div>

        <div class="card">
          <h3>Oportunidades</h3>
          <ReportChart :meta="report.opportunities.meta" :real="report.opportunities.real" />
        </div>

        <div class="card">
          <h3>Convertidos</h3>
          <ReportChart :meta="report.converted.meta" :real="report.converted.real" />
        </div>

        <div class="card">
          <h3>Receita</h3>
          <ReportChart :meta="report.revenue.meta" :real="report.revenue.real" currency />
        </div>
      </div>

      <!-- ===================== -->
      <!-- TOP 3 ORIGENS -->
      <!-- ===================== -->
      <div class="card full-width">
        <div class="card-header">
          <div>
            <h3>Top 3 Origens de Performance</h3>
            <p class="card-subtitle">
              As origens que mais impactaram o resultado no período
            </p>
          </div>
        </div>

        <OriginPerformanceList :origins="originStore.origins.slice(0, 3)" />
      </div>

      <!-- ===================== -->
      <!-- INSIGHTS IA -->
      <!-- ===================== -->
      <ReportInsights :report="report" />

      <!-- ===================== -->
      <!-- MAPA DE PERFORMANCE -->
      <!-- ===================== -->
      <div class="card full-width">
        <div class="card-header">
          <div>
            <h3>Mapa de Performance de Metas</h3>
            <p class="card-subtitle">
              Comparação entre metas e resultados do período selecionado
            </p>
          </div>
        </div>

        <table class="table">
          <thead>
            <tr>
              <th>Métrica</th>
              <th>Meta</th>
              <th>Realizado</th>
              <th>Atingido</th>
              <th>Status</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="row in tableRows" :key="row.label">
              <td>{{ row.label }}</td>
              <td>{{ row.displayMeta }}</td>
              <td>{{ row.displayReal }}</td>
              <td>{{ row.percent }}%</td>
              <td>
                <span :class="['status-badge', row.statusClass]">
                  {{ row.statusLabel }}
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

    </div>
  </DefaultLayout>
</template>


<script setup>
import { ref, computed, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import ReportChart from '@/components/goals/ReportChart.vue'
import ReportInsights from '@/components/goals/ReportInsights.vue'
import OriginPerformanceList from '@/components/goals/OriginPerformanceList.vue'

import { useGoalsReportStore } from '@/stores/goalsReportStore'
import { useGoalsOriginStore } from '@/stores/goalsOriginStore'
import { useUserStore } from '@/stores/userStore'

// STORES
const reportStore = useGoalsReportStore()
const originStore = useGoalsOriginStore()
const userStore = useUserStore()

// STATE
const period = ref(new Date().toISOString().slice(0, 7))
const selectedUser = ref('')
const users = ref([])

// COMPUTEDS
const loading = computed(() => reportStore.loading || originStore.loading)
const error = computed(() => reportStore.error || originStore.error)
const report = computed(() => reportStore.report)

// FUNÇÕES AUXILIARES
function calcPercent(item) {
  if (!item || !item.meta || item.meta === 0) return 0
  return Number(((item.real / item.meta) * 100).toFixed(1))
}

const leadsPercent = computed(() => calcPercent(report.value.leads))
const oppsPercent = computed(() => calcPercent(report.value.opportunities))
const convertedPercent = computed(() => calcPercent(report.value.converted))
const revenuePercent = computed(() => calcPercent(report.value.revenue))

function formatCurrency(value) {
  if (!value) return '0,00'
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

function getBadgeClass(percent) {
  if (percent >= 100) return 'good'
  if (percent >= 70) return 'neutral'
  return 'bad'
}

function statusFromPercent(percent) {
  if (percent >= 100) return { statusLabel: 'Excelente', statusClass: 'status-good' }
  if (percent >= 70) return { statusLabel: 'Bom', statusClass: 'status-neutral' }
  if (percent > 0) return { statusLabel: 'Abaixo da meta', statusClass: 'status-bad' }
  return { statusLabel: 'Sem dados', statusClass: 'status-empty' }
}

// TABELA DETALHADA
const tableRows = computed(() => [
  {
    label: 'Leads',
    displayMeta: report.value.leads.meta,
    displayReal: report.value.leads.real,
    percent: leadsPercent.value,
    ...statusFromPercent(leadsPercent.value)
  },
  {
    label: 'Oportunidades',
    displayMeta: report.value.opportunities.meta,
    displayReal: report.value.opportunities.real,
    percent: oppsPercent.value,
    ...statusFromPercent(oppsPercent.value)
  },
  {
    label: 'Convertidos',
    displayMeta: report.value.converted.meta,
    displayReal: report.value.converted.real,
    percent: convertedPercent.value,
    ...statusFromPercent(convertedPercent.value)
  },
  {
    label: 'Receita',
    displayMeta: `R$ ${formatCurrency(report.value.revenue.meta)}`,
    displayReal: `R$ ${formatCurrency(report.value.revenue.real)}`,
    percent: revenuePercent.value,
    ...statusFromPercent(revenuePercent.value)
  }
])

// RELOAD COMPLETO (relatório + origens)
async function reload() {
  await reportStore.fetchReport(period.value, selectedUser.value || null)
  await originStore.fetchOrigins(period.value, selectedUser.value || null)
}

// MOUNT
onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users
  await reload()
})
</script>




<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1rem;
}

.subtitle {
  margin-top: 0.25rem;
  font-size: 0.9rem;
  color: var(--text-color-muted);
}

.actions {
  display: flex;
  gap: 0.5rem;
}

.filter-input {
  padding: 0.35rem 0.5rem;
  border-radius: 4px;
  border: 1px solid var(--ui-border);
}

.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.loading {
  padding: 1rem;
}

.error {
  padding: 1rem;
  color: red;
}

.content {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

/* KPI CARDS */
.kpi-grid {
  display: grid;
  gap: 0.75rem;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
}

.kpi-card {
  background: var(--ui-bg);
  border-radius: 10px;
  padding: 0.9rem 1rem;
  border: 1px solid var(--ui-border);
  display: flex;
  flex-direction: column;
  gap: 0.35rem;
}

.kpi-card .label {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

.kpi-card .value {
  font-size: 1.3rem;
}

.kpi-card .meta {
  font-size: 0.8rem;
  color: var(--text-color-muted);
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.badge {
  padding: 0.15rem 0.4rem;
  border-radius: 999px;
  font-size: 0.75rem;
  color: #fff;
}

.badge.good {
  background-color: #16a34a;
}
.badge.neutral {
  background-color: #f59e0b;
}
.badge.bad {
  background-color: #dc2626;
}

/* GRÁFICOS */
.charts-grid {
  display: grid;
  gap: 0.75rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}

.card {
  background: var(--ui-bg);
  border-radius: 10px;
  padding: 0.9rem 1rem;
  border: 1px solid var(--ui-border);
}

.full-width {
  grid-column: 1 / -1;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-subtitle {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

/* TABELA */
.table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 0.75rem;
}

.table th,
.table td {
  padding: 0.5rem;
  border-bottom: 1px solid var(--ui-border);
  font-size: 0.85rem;
}

.status-badge {
  padding: 0.15rem 0.45rem;
  border-radius: 999px;
  font-size: 0.75rem;
}

.status-good {
  background-color: rgba(22, 163, 74, 0.12);
  color: #166534;
}
.status-neutral {
  background-color: rgba(245, 158, 11, 0.12);
  color: #92400e;
}
.status-bad {
  background-color: rgba(220, 38, 38, 0.12);
  color: #991b1b;
}
.status-empty {
  background-color: rgba(148, 163, 184, 0.16);
  color: #475569;
}
</style>
