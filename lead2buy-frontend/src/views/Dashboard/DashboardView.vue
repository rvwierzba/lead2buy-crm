<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Dashboard</h2>

      <div class="actions">
        <button class="btn" @click="executiveMode = !executiveMode">
          {{ executiveMode ? 'Modo Detalhado' : 'Visão Executiva' }}
        </button>

        <button class="btn" @click="reload" :disabled="dashboardStore.loading">Atualizar</button>
      </div>
    </div>

    <div v-if="dashboardStore.loading" class="loading">
      <span class="spinner"></span> Carregando dashboard...
    </div>

    <div v-if="dashboardStore.error" class="error">
      {{ dashboardStore.error }}
    </div>

    <div v-if="!dashboardStore.loading" class="grid">
      <!-- ========================= -->
      <!-- VISÃO EXECUTIVA          -->
      <!-- ========================= -->
      <template v-if="executiveMode">
        <DashboardKpis :report="reportStore.report" />
        <DashboardFunnelMini :funnel="funnelStore.funnel" />
        <DashboardRankingMini :ranking="rankingStore.ranking.slice(0, 3)" />
        <DashboardOriginsMini :origins="originStore.origins.slice(0, 3)" />
        <DashboardInsightsMini :insights="insightsStore.insights" />
      </template>

      <!-- ========================= -->
      <!-- MODO DETALHADO           -->
      <!-- ========================= -->
      <template v-else>
        <!-- METAS INDIVIDUAIS -->
        <div class="card collapsible">
          <h3 @click="toggle('userGoal')">
            Meta Individual ({{ period }})
            <span class="arrow">{{ open.userGoal ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.userGoal">
            <div v-if="!userGoal">Nenhuma meta definida.</div>

            <div v-else class="goal-box">
              <p><strong>Leads:</strong> {{ userGoal.leads }}</p>
              <p><strong>Oportunidades:</strong> {{ userGoal.opportunities }}</p>
              <p><strong>Convertidos:</strong> {{ userGoal.converted }}</p>
              <p><strong>Receita:</strong> R$ {{ userGoal.revenue }}</p>
              <p><strong>Taxa Conversão:</strong> {{ userGoal.conversionRate }}%</p>
            </div>
          </div>
        </div>

        <!-- METAS DO TIME -->
        <div class="card collapsible">
          <h3 @click="toggle('teamGoal')">
            Meta do Time ({{ period }})
            <span class="arrow">{{ open.teamGoal ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.teamGoal">
            <div v-if="!teamGoal">Nenhuma meta definida.</div>

            <div v-else class="goal-box">
              <p><strong>Leads:</strong> {{ teamGoal.leads }}</p>
              <p><strong>Oportunidades:</strong> {{ teamGoal.opportunities }}</p>
              <p><strong>Convertidos:</strong> {{ teamGoal.converted }}</p>
              <p><strong>Receita:</strong> R$ {{ teamGoal.revenue }}</p>
              <p><strong>Taxa Conversão:</strong> {{ teamGoal.conversionRate }}%</p>
            </div>
          </div>
        </div>

        <!-- PROGRESSO USER -->
        <div class="card collapsible">
          <h3 @click="toggle('progressUser')">
            Progresso da meta — você
            <span class="arrow">{{ open.progressUser ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.progressUser">
            <div v-if="!userGoal">Nenhuma meta individual definida.</div>

            <div v-else class="progress-col">
              <GoalProgress label="Leads" :current="metrics.leads" :goal="userGoal.leads" />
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
        </div>

        <!-- PROGRESSO TIME -->
        <div class="card collapsible">
          <h3 @click="toggle('progressTeam')">
            Progresso da meta — time
            <span class="arrow">{{ open.progressTeam ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.progressTeam">
            <div v-if="!teamGoal">Nenhuma meta de time definida.</div>

            <div v-else class="progress-col">
              <GoalProgress label="Leads" :current="metrics.leads" :goal="teamGoal.leads" />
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
        </div>

        <!-- META X REALIZADO — VOCÊ -->
        <div class="card collapsible">
          <h3 @click="toggle('performanceUser')">
            Meta x Realizado — Você
            <span class="arrow">{{ open.performanceUser ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.performanceUser">
            <GoalPerformanceChart
              v-if="userGoal"
              title="Meta x Realizado — Você"
              :goal-leads="userGoal.leads"
              :goal-converted="userGoal.converted"
              :goal-revenue="userGoal.revenue"
              :current-leads="metrics.leads"
              :current-converted="metrics.converted"
              :current-revenue="metrics.revenue"
            />
          </div>
        </div>

        <!-- META X REALIZADO — TIME -->
        <div class="card collapsible">
          <h3 @click="toggle('performanceTeam')">
            Meta x Realizado — Time
            <span class="arrow">{{ open.performanceTeam ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.performanceTeam">
            <GoalPerformanceChart
              v-if="teamGoal"
              title="Meta x Realizado — Time"
              :goal-leads="teamGoal.leads"
              :goal-converted="teamGoal.converted"
              :goal-revenue="teamGoal.revenue"
              :current-leads="metrics.leads"
              :current-converted="metrics.converted"
              :current-revenue="metrics.revenue"
            />
          </div>
        </div>

        <!-- RESUMO -->
        <div class="card collapsible">
          <h3 @click="toggle('summary')">
            Resumo
            <span class="arrow">{{ open.summary ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.summary">
            <p>Total de leads: {{ dashboardStore.stats?.totalLeads ?? '-' }}</p>
            <p>Leads convertidos: {{ dashboardStore.stats?.convertedLeads ?? '-' }}</p>
            <p>Tarefas pendentes: {{ dashboardStore.stats?.pendingTasks ?? '-' }}</p>
          </div>
        </div>

        <!-- LEADS AO LONGO DO TEMPO -->
        <div class="card collapsible">
          <h3 @click="toggle('leadsOverTime')">
            Leads ao longo do tempo
            <span class="arrow">{{ open.leadsOverTime ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.leadsOverTime">
            <BaseChart type="line" :options="chartLeads.options" :series="chartLeads.series" />
          </div>
        </div>

        <!-- PERFORMANCE POR ORIGEM -->
        <div class="card collapsible">
          <h3 @click="toggle('sources')">
            Performance por origem
            <span class="arrow">{{ open.sources ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.sources">
            <BaseChart type="bar" :options="chartSources.options" :series="chartSources.series" />
          </div>
        </div>

        <!-- LEADS RECENTES -->
        <div class="card collapsible">
          <h3 @click="toggle('recentLeads')">
            Leads recentes
            <span class="arrow">{{ open.recentLeads ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.recentLeads">
            <ul class="list">
              <li v-for="lead in dashboardStore.recentLeads" :key="lead.id">
                <strong>{{ lead.name }}</strong> — {{ lead.email }}
              </li>
              <li v-if="dashboardStore.recentLeads.length === 0" class="empty">
                Nenhum lead recente.
              </li>
            </ul>
          </div>
        </div>

        <!-- PRÓXIMAS TAREFAS -->
        <div class="card collapsible">
          <h3 @click="toggle('upcomingTasks')">
            Próximas tarefas
            <span class="arrow">{{ open.upcomingTasks ? '▲' : '▼' }}</span>
          </h3>

          <div v-show="open.upcomingTasks">
            <ul class="list">
              <li v-for="task in dashboardStore.upcomingTasks" :key="task.id">
                <strong>{{ task.title }}</strong> — {{ formatDate(task.dueDate) }}
              </li>
              <li v-if="dashboardStore.upcomingTasks.length === 0" class="empty">
                Nenhuma tarefa agendada.
              </li>
            </ul>
          </div>
        </div>
      </template>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { onMounted, computed, ref, reactive } from 'vue'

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

/* ============================================================
   MODO EXECUTIVO
============================================================ */
const executiveMode = ref(false)

/* ============================================================
   STORES
============================================================ */
const dashboardStore = useDashboardStore()
const goalsStore = useGoalsStore()
const userStore = useUserStore()

const reportStore = useGoalsReportStore()
const originStore = useGoalsOriginStore()
const rankingStore = useGoalsRankingStore()
const funnelStore = useGoalsFunnelStore()
const insightsStore = useGoalsInsightsStore()

/* ============================================================
   PERÍODO
============================================================ */
const period = ref(new Date().toISOString().slice(0, 7))

/* ============================================================
   COMPUTEDS
============================================================ */
const userGoal = computed(() => goalsStore.userGoal)
const teamGoal = computed(() => goalsStore.teamGoal)
const metrics = computed(() => dashboardStore.dashboardMetrics)

/* ============================================================
   FUNÇÃO DE RELOAD
============================================================ */
async function reload() {
  await Promise.all([
    dashboardStore.fetchDashboard(),
    goalsStore.fetchUserGoal(userStore.user.id, period.value),
    goalsStore.fetchTeamGoal(period.value),

    reportStore.fetchReport(period.value, null),
    originStore.fetchOrigins(period.value, null),
    rankingStore.fetchRanking(period.value),
    funnelStore.fetchFunnel(period.value, null),
    insightsStore.fetchInsights(period.value, null),
  ])
}

onMounted(async () => {
  await reload()
})

/* ============================================================
   FORMATADOR DE DATA
============================================================ */
function formatDate(date) {
  if (!date) return '-'
  return new Date(date).toLocaleString('pt-BR')
}

/* ============================================================
   GRÁFICOS
============================================================ */
const chartLeads = computed(() => {
  const labels = dashboardStore.leadsOverTime.map((i) => i.date)
  const values = dashboardStore.leadsOverTime.map((i) => i.count)

  return {
    options: {
      chart: { id: 'leads-over-time' },
      xaxis: { categories: labels },
      theme: {
        mode: document.documentElement.classList.contains('dark') ? 'dark' : 'light',
      },
    },
    series: [{ name: 'Leads', data: values }],
  }
})

const chartSources = computed(() => {
  const labels = dashboardStore.performanceBySource.map((i) => i.source)
  const values = dashboardStore.performanceBySource.map((i) => i.count)

  return {
    options: {
      chart: { id: 'performance-by-source' },
      xaxis: { categories: labels },
      theme: {
        mode: document.documentElement.classList.contains('dark') ? 'dark' : 'light',
      },
    },
    series: [{ name: 'Leads', data: values }],
  }
})

/* ============================================================
   COLAPSÁVEIS (ACCORDION)
============================================================ */
const open = reactive({
  userGoal: true,
  teamGoal: true,
  progressUser: true,
  progressTeam: true,
  performanceUser: true,
  performanceTeam: true,
  summary: true,
  leadsOverTime: true,
  sources: true,
  recentLeads: true,
  upcomingTasks: true,
})

function toggle(section) {
  open[section] = !open[section]
}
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
  to {
    transform: rotate(360deg);
  }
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

/* ============================================================
   ESTILOS PARA OS COLAPSÁVEIS (ACCORDION)
============================================================ */

.collapsible h3 {
  cursor: pointer;
  display: flex;
  justify-content: space-between;
  align-items: center;
  user-select: none;
  margin-bottom: 0.75rem;
}

.collapsible h3:hover {
  color: var(--primary-color);
}

.arrow {
  font-size: 0.9rem;
  opacity: 0.7;
  transition: transform 0.2s ease;
}

/* animação suave ao abrir/fechar */
.collapsible > div {
  transition: all 0.25s ease;
}
</style>
