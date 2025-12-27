<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Dashboard</h2>

      <div class="actions">
        <!-- BOTÃO VISÃO EXECUTIVA -->
        <button class="btn" @click="executiveMode = !executiveMode">
          {{ executiveMode ? 'Modo Detalhado' : 'Visão Executiva' }}
        </button>

        <button class="btn" @click="reload" :disabled="dashboardStore.loading">
          Atualizar
        </button>
      </div>
    </div>

    <!-- LOADING COM SPINNER -->
    <div v-if="dashboardStore.loading" class="loading">
      <span class="spinner"></span> Carregando dashboard...
    </div>

    <div v-if="dashboardStore.error" class="error">
      {{ dashboardStore.error }}
    </div>

    <!-- GRID PRINCIPAL -->
    <div v-if="!dashboardStore.loading" class="grid">

      <!-- ========================= -->
      <!-- VISÃO EXECUTIVA (NOVO)   -->
      <!-- ========================= -->
      <template v-if="executiveMode">
        <DashboardKpis :report="reportStore.report" />
        <DashboardFunnelMini :funnel="funnelStore.funnel" />
        <DashboardRankingMini :ranking="rankingStore.ranking.slice(0, 3)" />
        <DashboardOriginsMini :origins="originStore.origins.slice(0, 3)" />
        <DashboardInsightsMini :insights="insightsStore.insights" />
      </template>

      <!-- ========================= -->
      <!-- MODO DETALHADO (SEU)     -->
      <!-- ========================= -->
      <template v-else>

        <!-- METAS INDIVIDUAIS -->
        <div class="card">
          <h3>Meta Individual ({{ period }})</h3>

          <div v-if="!userGoal">
            Nenhuma meta definida.
          </div>

          <div v-else class="goal-box">
            <p><strong>Leads:</strong> {{ userGoal.leads }}</p>
            <p><strong>Oportunidades:</strong> {{ userGoal.opportunities }}</p>
            <p><strong>Convertidos:</strong> {{ userGoal.converted }}</p>
            <p><strong>Receita:</strong> R$ {{ userGoal.revenue }}</p>
            <p><strong>Taxa Conversão:</strong> {{ userGoal.conversionRate }}%</p>
          </div>
        </div>

        <!-- METAS DO TIME -->
        <div class="card">
          <h3>Meta do Time ({{ period }})</h3>

          <div v-if="!teamGoal">
            Nenhuma meta definida.
          </div>

          <div v-else class="goal-box">
            <p><strong>Leads:</strong> {{ teamGoal.leads }}</p>
            <p><strong>Oportunidades:</strong> {{ teamGoal.opportunities }}</p>
            <p><strong>Convertidos:</strong> {{ teamGoal.converted }}</p>
            <p><strong>Receita:</strong> R$ {{ teamGoal.revenue }}</p>
            <p><strong>Taxa Conversão:</strong> {{ teamGoal.conversionRate }}%</p>
          </div>
        </div>

        <!-- PROGRESSO DA META (USER) -->
        <div class="card">
          <h3>Progresso da meta — você</h3>

          <div v-if="!userGoal">
            Nenhuma meta individual definida.
          </div>

          <div v-else class="progress-col">
            <GoalProgress
              label="Leads"
              :current="metrics.leads"
              :goal="userGoal.leads"
            />
            <GoalProgress
              label="Oportunidades"
              :current="metrics.opportunities"
              :goal="userGoal.opportunities"
            />
            <GoalProgress
              label="Convertidos"
              :current="metrics.converted"
              :goal="userGoal.converted"
            />
            <GoalProgress
              label="Receita"
              :current="metrics.revenue"
              :goal="userGoal.revenue"
              :isCurrency="true"
            />
          </div>
        </div>

        <!-- PROGRESSO DA META (TIME) -->
        <div class="card">
          <h3>Progresso da meta — time</h3>

          <div v-if="!teamGoal">
            Nenhuma meta de time definida.
          </div>

          <div v-else class="progress-col">
            <GoalProgress
              label="Leads"
              :current="metrics.leads"
              :goal="teamGoal.leads"
            />
            <GoalProgress
              label="Convertidos"
              :current="metrics.converted"
              :goal="teamGoal.converted"
            />
            <GoalProgress
              label="Receita"
              :current="metrics.revenue"
              :goal="teamGoal.revenue"
              :isCurrency="true"
            />
          </div>
        </div>

        <!-- META X REALIZADO — VOCÊ -->
        <GoalPerformanceChart
          title="Meta x Realizado — Você"
          v-if="userGoal"
          :goal-leads="userGoal.leads"
          :goal-converted="userGoal.converted"
          :goal-revenue="userGoal.revenue"
          :current-leads="metrics.leads"
          :current-converted="metrics.converted"
          :current-revenue="metrics.revenue"
        />

        <!-- META X REALIZADO — TIME -->
        <GoalPerformanceChart
          title="Meta x Realizado — Time"
          v-if="teamGoal"
          :goal-leads="teamGoal.leads"
          :goal-converted="teamGoal.converted"
          :goal-revenue="teamGoal.revenue"
          :current-leads="metrics.leads"
          :current-converted="metrics.converted"
          :current-revenue="metrics.revenue"
        />

        <!-- RESUMO -->
        <div class="card">
          <h3>Resumo</h3>
          <p>Total de leads: {{ dashboardStore.stats?.totalLeads ?? '-' }}</p>
          <p>Leads convertidos: {{ dashboardStore.stats?.convertedLeads ?? '-' }}</p>
          <p>Tarefas pendentes: {{ dashboardStore.stats?.pendingTasks ?? '-' }}</p>
        </div>

        <!-- LEADS AO LONGO DO TEMPO -->
        <div class="card">
          <h3>Leads ao longo do tempo</h3>
          <BaseChart
            type="line"
            :options="chartLeads.options"
            :series="chartLeads.series"
          />
        </div>

        <!-- PERFORMANCE POR ORIGEM -->
        <div class="card">
          <h3>Performance por origem</h3>
          <BaseChart
            type="bar"
            :options="chartSources.options"
            :series="chartSources.series"
          />
        </div>

        <!-- LEADS RECENTES -->
        <div class="card">
          <h3>Leads recentes</h3>
          <ul class="list">
            <li v-for="lead in dashboardStore.recentLeads" :key="lead.id">
              <strong>{{ lead.name }}</strong> — {{ lead.email }}
            </li>
            <li v-if="dashboardStore.recentLeads.length === 0" class="empty">
              Nenhum lead recente.
            </li>
          </ul>
        </div>

        <!-- PRÓXIMAS TAREFAS -->
        <div class="card">
          <h3>Próximas tarefas</h3>
          <ul class="list">
            <li v-for="task in dashboardStore.upcomingTasks" :key="task.id">
              <strong>{{ task.title }}</strong> — {{ formatDate(task.dueDate) }}
            </li>
            <li v-if="dashboardStore.upcomingTasks.length === 0" class="empty">
              Nenhuma tarefa agendada.
            </li>
          </ul>
        </div>

      </template>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { onMounted, computed, ref } from 'vue'

import { useDashboardStore } from '@/stores/dashboardStore'
import { useGoalsStore } from '@/stores/goalsStore'
import { useUserStore } from '@/stores/userStore'

import { useGoalsReportStore } from '@/stores/goalsReportStore'
import { useGoalsOriginStore } from '@/stores/goalsOriginStore'
import { useGoalsRankingStore } from '@/stores/goalsRankingStore'
import { useGoalsFunnelStore } from '@/stores/goalsFunnelStore'
import { useGoalsInsightsStore } from '@/stores/goalsInsightsStore'

import DefaultLayout from '@/layouts/DefaultLayout.vue'
import BaseChart from '@/components/charts/BaseChart.vue'
import GoalProgress from '@/components/goals/GoalProgress.vue'
import GoalPerformanceChart from '@/components/goals/GoalPerformanceChart.vue'

import DashboardKpis from '@/components/goals/dashboard/DashboardKpis.vue'
import DashboardFunnelMini from '@/components/goals/dashboard/DashboardFunnelMini.vue'
import DashboardRankingMini from '@/components/goals/dashboard/DashboardRankingMini.vue'
import DashboardOriginsMini from '@/components/goals/dashboard/DashboardOriginsMini.vue'
import DashboardInsightsMini from '@/components/goals/dashboard/DashboardInsightsMini.vue'

const executiveMode = ref(false)

const dashboardStore = useDashboardStore()
const goalsStore = useGoalsStore()
const userStore = useUserStore()

const reportStore = useGoalsReportStore()
const originStore = useGoalsOriginStore()
const rankingStore = useGoalsRankingStore()
const funnelStore = useGoalsFunnelStore()
const insightsStore = useGoalsInsightsStore()

const period = ref(new Date().toISOString().slice(0, 7))

const userGoal = computed(() => goalsStore.userGoal)
const teamGoal = computed(() => goalsStore.teamGoal)
const metrics = computed(() => dashboardStore.dashboardMetrics)

async function reload() {
  await Promise.all([
    dashboardStore.fetchDashboard(),
    goalsStore.fetchUserGoal(userStore.user.id, period.value),
    goalsStore.fetchTeamGoal(period.value),

    reportStore.fetchReport(period.value, null),
    originStore.fetchOrigins(period.value, null),
    rankingStore.fetchRanking(period.value),
    funnelStore.fetchFunnel(period.value, null),
    insightsStore.fetchInsights(period.value, null)
  ])
}

onMounted(async () => {
  await reload()
})

function formatDate(date) {
  if (!date) return '-'
  return new Date(date).toLocaleString('pt-BR')
}

const chartLeads = computed(() => {
  const labels = dashboardStore.leadsOverTime.map(i => i.date)
  const values = dashboardStore.leadsOverTime.map(i => i.count)

  return {
    options: {
      chart: { id: 'leads-over-time' },
      xaxis: { categories: labels },
      theme: {
        mode: document.documentElement.classList.contains('dark') ? 'dark' : 'light'
      }
    },
    series: [{ name: 'Leads', data: values }]
  }
})

const chartSources = computed(() => {
  const labels = dashboardStore.performanceBySource.map(i => i.source)
  const values = dashboardStore.performanceBySource.map(i => i.count)

  return {
    options: {
      chart: { id: 'performance-by-source' },
      xaxis: { categories: labels },
      theme: {
        mode: document.documentElement.classList.contains('dark') ? 'dark' : 'light'
      }
    },
    series: [{ name: 'Leads', data: values }]
  }
})
</script>

<style scoped>
.grid {
  display: grid;
  gap: 1.25rem;
  grid-template-columns: repeat(auto-fit, minmax(340px, 1fr));
  align-items: stretch;
}

.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 12px;
  padding: 1.25rem;
  transition: all 0.25s ease;
}

.card:hover {
  border-color: var(--primary-color);
  transform: translateY(-2px);
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.25rem;
}

.loading {
  padding: 1.5rem;
  font-size: 1.1rem;
  opacity: 0.8;
}

.spinner {
  width: 18px;
  height: 18px;
  border: 3px solid var(--primary-color);
  border-top-color: transparent;
  border-radius: 50%;
  display: inline-block;
  animation: spin 0.7s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.goal-box p {
  margin: 0.25rem 0;
}

.progress-col {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.list {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.empty {
  opacity: 0.6;
  font-style: italic;
}
</style>
