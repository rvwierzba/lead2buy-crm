<template>
  <div class="page-container">
    <header class="page-header">
      <h1 class="page-title">Dashboard</h1>
      <p class="page-subtitle">Visão geral do seu funil de vendas e atividades.</p>
    </header>

    <!-- ✅ Loading -->
    <div v-if="loadingStats" class="loading-text">Carregando métricas...</div>

    <!-- ✅ Erro -->
    <div v-else-if="statsError" class="error-text">{{ statsError }}</div>

    <!-- ✅ Conteúdo normal -->
    <div v-else>
      <!-- Estatísticas principais -->
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
        <StatCard title="Total de Leads" :value="stats.totalLeads" :icon="UsersIcon" />
        <StatCard title="Novos (Mês)" :value="stats.newContactsThisMonth" :icon="UserPlusIcon" />
        <StatCard title="Oportunidades" :value="stats.opportunities" :icon="CurrencyDollarIcon" />
        <StatCard title="Tarefas Pendentes" :value="stats.pendingTasks" :icon="ClipboardDocumentListIcon" />
      </div>

      <!-- Estatísticas exclusivas para Admin -->
      <div
        v-if="authStore.isAdmin"
        class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-8"
      >
        <StatCard title="Usuários Ativos" :value="adminStats.activeUsers" :icon="UsersIcon" />
        <StatCard title="Relatórios Gerados" :value="adminStats.reportsGenerated" :icon="ClipboardDocumentListIcon" />
      </div>

      <!-- Gráficos -->
      <div class="grid grid-cols-1 lg:grid-cols-5 gap-6 mb-8">
        <div class="lg:col-span-3 card">
          <h3 class="card-header">Aquisição de Leads (Últimos 6 meses)</h3>

          <LineChart
            v-if="leadsChartData.datasets[0].data.length"
            :chartData="leadsChartData"
          />

          <p v-else class="empty-message">Sem dados disponíveis</p>
        </div>

        <div class="lg:col-span-2 card">
          <h3 class="card-header">Origem dos Leads</h3>

          <PieChart
            v-if="sourceChartData.datasets[0].data.length"
            :chartData="sourceChartData"
          />

          <p v-else class="empty-message">Sem dados disponíveis</p>
        </div>
      </div>

      <!-- Insights Automáticos -->
      <div class="card mb-8">
        <h3 class="card-header">Insights Automáticos</h3>
        <InsightsList />
      </div>

      <!-- Contatos recentes e tarefas -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <RecentContacts />
        <UpcomingTasks />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useAuthStore } from '@/stores/authStore';
import apiService from '@/services/apiService';

import StatCard from '@/components/Dashboard/StatCard.vue';
import LineChart from '@/components/Dashboard/LineChart.vue';
import PieChart from '@/components/Dashboard/PieChart.vue';
import RecentContacts from '@/components/Dashboard/RecentContacts.vue';
import UpcomingTasks from '@/components/Dashboard/UpcomingTasks.vue';
import InsightsList from '@/components/Dashboard/InsightsList.vue';

import {
  UsersIcon,
  UserPlusIcon,
  CurrencyDollarIcon,
  ClipboardDocumentListIcon
} from '@heroicons/vue/24/outline';

const authStore = useAuthStore();

const stats = ref({
  totalLeads: 0,
  newContactsThisMonth: 0,
  opportunities: 0,
  pendingTasks: 0,
});

const adminStats = ref({
  activeUsers: 0,
  reportsGenerated: 0,
});

const leadsChartData = ref({
  labels: [],
  datasets: [{ label: 'Leads', data: [] }],
});

const sourceChartData = ref({
  labels: [],
  datasets: [{ label: 'Leads por Fonte', data: [] }],
});

const loadingStats = ref(true);
const statsError = ref(null);

const fetchDashboardStats = async () => {
  try {
    const statsRes = await apiService.getDashboardStats();
    stats.value = statsRes.data || stats.value;

    const leadsRes = await apiService.getLeadsOverTime();
    leadsChartData.value = {
      labels: leadsRes.data?.map(i => i.date) || [],
      datasets: [{
        label: 'Leads',
        data: leadsRes.data?.map(i => i.count) || [],
        borderColor: '#3A378A',
        backgroundColor: 'rgba(58,55,138,0.2)',
        fill: true,
        tension: 0.4,
      }],
    };

    const sourceRes = await apiService.getPerformanceBySource();
    sourceChartData.value = {
      labels: sourceRes.data?.map(i => i.source) || [],
      datasets: [{
        label: 'Leads por Fonte',
        data: sourceRes.data?.map(i => i.count) || [],
        backgroundColor: ['#3A378A', '#6C63FF', '#A29BFE', '#81ECEC', '#55EFC4'],
      }],
    };
  } catch (err) {
    console.error("Erro ao buscar dados do dashboard:", err);
    statsError.value = "Não foi possível carregar os dados.";
  } finally {
    loadingStats.value = false;
  }
};

const fetchAdminStats = async () => {
  if (!authStore.isAdmin) return;

  try {
    const res = await apiService.getAdminDashboardStats();
    adminStats.value = res.data || adminStats.value;
  } catch {
    console.error("Erro ao buscar dados de admin");
  }
};

onMounted(() => {
  fetchDashboardStats();
  fetchAdminStats();
});
</script>


<style scoped>
.page-container {
  padding: 2rem;
  background-color: var(--color-background);
  min-height: 100vh;
}
.page-header {
  margin-bottom: 2rem;
}
.page-title {
  font-size: 2.25rem;
  font-weight: 700;
  color: var(--color-heading);
}
.page-subtitle {
  color: var(--color-text-mute);
  margin-top: 0.25rem;
}
.loading-text, .error-text {
  text-align: center;
  color: var(--color-text-mute);
  padding: 2rem;
}
.error-text {
  color: #ef4444;
}
.card {
  background-color: var(--color-background-soft);
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 1.5rem;
}
.card-header {
  font-size: 1.125rem;
  font-weight: 600;
  color: var(--color-heading);
  margin-bottom: 1rem;
}
.empty-message {
  text-align: center;
  color: #888;
  margin-top: 10px;
}
</style>
