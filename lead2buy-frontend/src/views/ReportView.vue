<template>
  <DefaultLayout>
    <h2>Relatórios</h2>

    <ReportFilters />
    <KpiHeader />
    <AlertsCard />

    <!-- BOTÕES DE EXPORTAÇÃO -->
    <div class="export-buttons">
      <button @click="handleExportPdf">Exportar PDF</button>
      <button @click="handleExportExcel">Exportar Excel</button>
    </div>

    <!-- LOADING GLOBAL -->
    <div v-if="globalLoading" class="loading-overlay">
      <div class="spinner"></div>
      <p>Carregando dados...</p>
    </div>

    <!-- CONTEÚDO -->
    <div v-else class="grid">
      <FunnelChart />
      <FunnelCompareChart />
      <EfficiencyByStageChart />

      <UserPerformanceChart />
      <UserPerformanceTable @select-user="openUserPanel" />

      <FunnelCard />
      <TopCities />
      <PerformanceBySource />
      <PerformanceByUser />
      <InsightsCard />
      <GeoMap />

      <TimelineChart />
      <SourcePieChart />
      <UserBarChart />
    </div>

    <!-- PAINEL LATERAL DO USUÁRIO -->
    <UserDrillDown
      :user="selectedUser"
      :open="userPanelOpen"
      @close="closeUserPanel"
    />
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'
import { exportPDF, exportExcel } from '@/services/exportService'
import api from '@/services/apiService'

/* ============================
   COMPONENTES DE FUNIL
============================ */
import FunnelChart from '@/components/reports/FunnelChart.vue'
import FunnelCompareChart from '@/components/reports/FunnelCompareChart.vue'
import FunnelCard from '@/components/reports/FunnelCard.vue'
import EfficiencyByStageChart from '@/components/reports/EfficiencyByStageChart.vue'

/* ============================
   COMPONENTES DE PERFORMANCE
============================ */
import UserPerformanceChart from '@/components/reports/UserPerformanceChart.vue'
import UserPerformanceTable from '@/components/reports/UserPerformanceTable.vue'
import UserDrillDown from '@/components/reports/UserDrillDown.vue'

/* ============================
   OUTROS RELATÓRIOS
============================ */
import TopCities from '@/components/reports/TopCities.vue'
import PerformanceBySource from '@/components/reports/PerformanceBySource.vue'
import PerformanceByUser from '@/components/reports/PerformanceByUser.vue'
import InsightsCard from '@/components/reports/InsightsCard.vue'
import GeoMap from '@/components/reports/GeoMap.vue'
import TimelineChart from '@/components/reports/TimelineChart.vue'
import SourcePieChart from '@/components/reports/SourcePieChart.vue'
import UserBarChart from '@/components/reports/UserBarChart.vue'

/* ============================
   FILTROS E LAYOUT
============================ */
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import ReportFilters from '@/components/reports/ReportFilters.vue'
import KpiHeader from '@/components/reports/KpiHeader.vue'
import AlertsCard from '@/components/reports/AlertsCard.vue'

/* ============================
   STORE
============================ */
const reports = useReportStore()

/* ============================
   DRILL-DOWN DO USUÁRIO
============================ */
const selectedUser = ref(null)
const userPanelOpen = ref(false)

function openUserPanel(user) {
  selectedUser.value = user
  userPanelOpen.value = true
}

function closeUserPanel() {
  userPanelOpen.value = false
}

/**============================
 * HISTÓRICO DO USUÁRIO
 =============================*/
const userHistory = ref(null)

async function fetchUserHistory(userId) {
  const res = await api.get(`/reports/user-history/${userId}`)
  userHistory.value = res.data
}

/* ============================
   LOADING GLOBAL
============================ */
const globalLoading = computed(() => reports.globalLoading)

/* ============================
   EXPORTAÇÃO
============================ */
function handleExportPdf() {
  exportPDF(
    reports.funnel,
    reports.funnelCompare,
    reports.salesByCity,
    reports.performanceBySource,
    reports.performanceByUser
  )
}

function handleExportExcel() {
  exportExcel(
    reports.funnel,
    reports.funnelCompare,
    reports.salesByCity,
    reports.performanceBySource,
    reports.performanceByUser
  )
}

/* ============================
   CARREGAMENTO INICIAL
============================ */
onMounted(() => {
  reports.refreshAllReports()
})
</script>

<style scoped>
.grid {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1rem;
}

/* BOTÕES DE EXPORTAÇÃO */
.export-buttons {
  display: flex;
  gap: 1rem;
  margin: 1rem 0 1.5rem 0;
}

.export-buttons button {
  padding: 0.6rem 1rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background: var(--ui-bg);
  cursor: pointer;
  font-weight: 600;
  transition: 0.2s;
}

.export-buttons button:hover {
  background: var(--primary-color);
  color: white;
}

/* Overlay */
.loading-overlay {
  background: rgba(255, 255, 255, 0.8);
  backdrop-filter: blur(3px);
  padding: 3rem;
  border-radius: 8px;
  text-align: center;
  margin-top: 1rem;
}

.spinner {
  width: 40px;
  height: 40px;
  border: 4px solid #ccc;
  border-top-color: var(--primary-color);
  border-radius: 50%;
  margin: 0 auto 1rem;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
