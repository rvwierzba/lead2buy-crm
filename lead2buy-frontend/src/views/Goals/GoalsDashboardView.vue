<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Dashboard de Metas</h2>

      <div class="actions">
        <input type="month" v-model="period" @change="reload" class="filter-input" />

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

    <div v-if="loading" class="loading">Carregando...</div>

    <div v-if="!loading" class="dashboard">

      <!-- KPIs -->
      <DashboardKpis :report="reportStore.report" />

      <!-- FUNIL MINI -->
      <DashboardFunnelMini :funnel="funnelStore.funnel" />

      <!-- RANKING MINI -->
      <DashboardRankingMini :ranking="rankingStore.ranking.slice(0, 3)" />

      <!-- ORIGENS MINI -->
      <DashboardOriginsMini :origins="originStore.origins.slice(0, 3)" />

      <!-- INSIGHTS MINI -->
      <DashboardInsightsMini :insights="insightsStore.insights" />

    </div>
  </DefaultLayout>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'

// COMPONENTES MINI
import DashboardKpis from '@/components/goals/dashboard/DashboardKpis.vue'
import DashboardFunnelMini from '@/components/goals/dashboard/DashboardFunnelMini.vue'
import DashboardRankingMini from '@/components/goals/dashboard/DashboardRankingMini.vue'
import DashboardOriginsMini from '@/components/goals/dashboard/DashboardOriginsMini.vue'
import DashboardInsightsMini from '@/components/goals/dashboard/DashboardInsightsMini.vue'

// STORES
import { useGoalsReportStore } from '@/stores/goalsReportStore'
import { useGoalsOriginStore } from '@/stores/goalsOriginStore'
import { useGoalsRankingStore } from '@/stores/goalsRankingStore'
import { useGoalsFunnelStore } from '@/stores/goalsFunnelStore'
import { useGoalsInsightsStore } from '@/stores/goalsInsightsStore'
import { useUserStore } from '@/stores/userStore'

const reportStore = useGoalsReportStore()
const originStore = useGoalsOriginStore()
const rankingStore = useGoalsRankingStore()
const funnelStore = useGoalsFunnelStore()
const insightsStore = useGoalsInsightsStore()
const userStore = useUserStore()

const period = ref(new Date().toISOString().slice(0, 7))
const selectedUser = ref('')
const users = ref([])

const loading = computed(() =>
  reportStore.loading ||
  originStore.loading ||
  rankingStore.loading ||
  funnelStore.loading ||
  insightsStore.loading
)

async function reload() {
  await Promise.all([
    reportStore.fetchReport(period.value, selectedUser.value || null),
    originStore.fetchOrigins(period.value, selectedUser.value || null),
    rankingStore.fetchRanking(period.value),
    funnelStore.fetchFunnel(period.value, selectedUser.value || null),
    insightsStore.fetchInsights(period.value, selectedUser.value || null)
  ])
}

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
  margin-bottom: 1rem;
}
.actions {
  display: flex;
  gap: 0.5rem;
}
.dashboard {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
}
.loading {
  padding: 1rem;
}
</style>
