<template>
  <div class="panel" :class="{ open: open }">
    <div class="header">
      <h3>{{ user?.user }}</h3>

      <div class="header-actions">
        <button class="export-btn" @click="handleExportPdf">
          Exportar PDF
        </button>
        <button class="export-btn" @click="handleExportExcel">
          Exportar Excel
        </button>
        <button class="close-btn" @click="$emit('close')">Fechar</button>
      </div>
    </div>

    <div class="content">

      <!-- ============================
           SCORE DE PERFORMANCE
      ============================ -->
      <div class="score-box" :class="scoreColor">
        <h4>Score de Performance</h4>
        <p class="score-value">{{ store.userScore ?? '--' }}</p>
        <p class="score-label">{{ scoreLabel }}</p>
      </div>

      <!-- ============================
           ALERTAS AUTOMÁTICOS
      ============================ -->
      <h4>Alertas</h4>
      <div v-if="store.userAlerts.length" class="alerts-box">
        <div v-for="(a, index) in store.userAlerts" :key="index" class="alert-item">
          {{ a }}
        </div>
      </div>
      <div v-else class="no-alerts">
        Nenhum alerta no momento.
      </div>

      <!-- ============================
           DADOS PRINCIPAIS
      ============================ -->
      <p><strong>Leads:</strong> {{ user?.leads }}</p>
      <p><strong>Oportunidades:</strong> {{ user?.opportunities }}</p>
      <p><strong>Vendas:</strong> {{ user?.converted }}</p>
      <p><strong>Conversão:</strong> {{ user?.conversionRate.toFixed(1) }}%</p>
      <p><strong>Receita:</strong> R$ {{ user?.revenue.toLocaleString('pt-BR') }}</p>

      <!-- ============================
           TICKET MÉDIO
      ============================ -->
      <h4>Ticket Médio</h4>
      <p>
        R$
        {{
          user?.converted > 0
            ? (user.revenue / user.converted).toLocaleString('pt-BR')
            : '0'
        }}
      </p>

      <!-- ============================
           GRÁFICO RADIAL DE CONVERSÃO
      ============================ -->
      <h4>Gráfico de Conversão</h4>
      <apexchart
        width="100%"
        height="260"
        type="radialBar"
        :options="chartOptions"
        :series="[user?.conversionRate || 0]"
      />

      <!-- ============================
           COMPARATIVO USUÁRIO VS TIME
      ============================ -->
      <UserVsTeamChart :user="user" />

      <!-- ============================
           PERFORMANCE POR FONTE DO USUÁRIO
      ============================ -->
      <UserSourcesChart :user="user" />

      <!-- ============================
           HISTÓRICO MENSAL DO USUÁRIO
      ============================ -->
      <UserHistoryChart />

      <!-- ============================
           INSIGHTS PREDITIVOS (IA LEVE)
      ============================ -->
      <h4>Insights</h4>
      <ul class="insights">
        <li v-for="(i, index) in store.userInsights" :key="index">
          {{ i }}
        </li>
      </ul>

      <!-- ============================
           PREVISÃO (IA LEVE)
      ============================ -->
      <h4>Previsão (IA leve)</h4>
      <div class="forecast" v-if="store.userForecast">
        <p><strong>Leads previstos:</strong> {{ store.userForecast.leads }}</p>
        <p><strong>Vendas previstas:</strong> {{ store.userForecast.converted }}</p>
        <p><strong>Receita prevista:</strong> R$ {{ store.userForecast.revenue.toLocaleString('pt-BR') }}</p>
        <p><strong>Conversão prevista:</strong> {{ store.userForecast.conversionRate }}%</p>
      </div>

    </div>
  </div>
</template>

<script setup>
import { computed, watch } from 'vue'
import ApexChart from 'vue3-apexcharts'
import { useReportStore } from '@/stores/reportStore'

import UserVsTeamChart from '@/components/reports/UserVsTeamChart.vue'
import UserSourcesChart from '@/components/reports/UserSourcesChart.vue'
import UserHistoryChart from '@/components/reports/UserHistoryChart.vue'
import { exportUserPDF, exportUserExcel } from '@/services/exportUserService'

const props = defineProps({
  user: Object,
  open: Boolean
})

const store = useReportStore()

// Carrega histórico + fontes + insights + previsão + score + alertas
watch(
  () => props.user,
  async (u) => {
    if (u?.userId) {
      await store.fetchUserHistory(u.userId)
      await store.fetchUserSources(u.userId)

      store.generateUserInsights(u.userId)
      store.generateUserForecast()
      store.generateUserScore(u.userId)
      store.generateUserAlerts(u.userId)
    }
  },
  { immediate: true }
)

const chartOptions = computed(() => ({
  chart: { toolbar: { show: false } },
  labels: ['Conversão'],
  colors: ['var(--primary-color)'],
  plotOptions: {
    radialBar: {
      hollow: { size: '55%' },
      dataLabels: {
        name: { color: 'var(--text-color)' },
        value: {
          formatter: val => `${val.toFixed(1)}%`,
          color: 'var(--text-color)'
        }
      }
    }
  }
}))

// ============================
// SCORE: COR E TEXTO
// ============================
const scoreColor = computed(() => {
  const s = store.userScore
  if (s >= 80) return 'score-green'
  if (s >= 50) return 'score-yellow'
  return 'score-red'
})

const scoreLabel = computed(() => {
  const s = store.userScore
  if (s >= 80) return 'Excelente desempenho'
  if (s >= 50) return 'Desempenho mediano'
  return 'Desempenho abaixo do esperado'
})

function handleExportPdf() {
  if (!props.user) return

  exportUserPDF({
    user: props.user,
    history: store.userHistory,
    sources: store.userSources,
    insights: store.userInsights,
    forecast: store.userForecast,
    score: store.userScore,
    alerts: store.userAlerts,
    teamPerformance: store.performanceByUser
  })
}

function handleExportExcel() {
  if (!props.user) return

  exportUserExcel({
    user: props.user,
    history: store.userHistory,
    sources: store.userSources,
    insights: store.userInsights,
    forecast: store.userForecast,
    score: store.userScore,
    alerts: store.userAlerts,
    teamPerformance: store.performanceByUser
  })
}
</script>

<style scoped>
.panel {
  position: fixed;
  top: 0;
  right: -420px;
  width: 420px;
  height: 100vh;
  background: var(--ui-bg);
  border-left: 1px solid var(--ui-border);
  box-shadow: -4px 0 12px rgba(0, 0, 0, 0.15);
  transition: right 0.3s ease;
  z-index: 9999;
  padding: 1rem;
  overflow-y: auto;
}

.panel.open {
  right: 0;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: .5rem;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: .4rem;
}

.close-btn {
  background: var(--danger);
  color: white;
  padding: 0.3rem 0.6rem;
  border-radius: 6px;
}

.export-btn {
  background: var(--primary-color);
  color: white;
  padding: 0.3rem 0.6rem;
  border-radius: 6px;
  font-size: 0.8rem;
}

.content {
  margin-top: 1rem;
}

/* SCORE */
.score-box {
  padding: 1rem;
  border-radius: 10px;
  margin-bottom: 1rem;
  text-align: center;
  border: 1px solid var(--ui-border);
}

.score-green {
  background: #e8f9f0;
  border-color: #2ecc71;
}

.score-yellow {
  background: #fff8e1;
  border-color: #f1c40f;
}

.score-red {
  background: #fdecea;
  border-color: #e74c3c;
}

.score-value {
  font-size: 2.4rem;
  font-weight: bold;
  margin: .3rem 0;
}

.score-label {
  font-size: .9rem;
  opacity: .8;
}

/* ALERTAS */
.alerts-box {
  margin: 1rem 0;
  padding: .8rem;
  border-radius: 8px;
  background: #fff3cd;
  border: 1px solid #ffeeba;
}

.alert-item {
  margin-bottom: .4rem;
  font-size: .9rem;
  color: #856404;
}

.no-alerts {
  margin: 1rem 0;
  padding: .8rem;
  border-radius: 8px;
  background: #e8f9f0;
  border: 1px solid #2ecc71;
  color: #2ecc71;
  font-size: .9rem;
}

.insights {
  margin-top: 1rem;
  padding-left: 1rem;
  color: var(--text-color);
}

.insights li {
  margin-bottom: 0.4rem;
  line-height: 1.4;
}

.forecast {
  margin-top: 1rem;
  padding: .8rem;
  border-radius: 8px;
  background: var(--ui-bg-alt);
  border: 1px solid var(--ui-border);
}
</style>
