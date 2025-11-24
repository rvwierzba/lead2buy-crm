<template>
  <div class="reports-view">
    <h2>Relatórios de Desempenho</h2>

    <!-- Seletor de Widgets -->
    <div class="widget-selector">
      <label v-for="widget in todosWidgets" :key="widget">
        <input type="checkbox" :value="widget" v-model="widgetsAtivos" @change="salvarPreferencias" />
        {{ widgetLabels[widget] }}
      </label>
    </div>

    <!-- Filtros -->
    <div class="filters-bar">
      <label>Período:</label>
      <select v-model="selectedPeriod" @change="fetchData">
        <option value="7">Últimos 7 dias</option>
        <option value="30">Últimos 30 dias</option>
        <option value="180">Últimos 6 meses</option>
      </select>

      <label>Origem:</label>
      <select v-model="selectedSource" @change="fetchData">
        <option value="">Todas</option>
        <option value="Instagram">Instagram</option>
        <option value="Google Ads">Google Ads</option>
        <option value="LinkedIn">LinkedIn</option>
      </select>

      <label>Status:</label>
      <select v-model="selectedStatus" @change="fetchData">
        <option value="">Todos</option>
        <option value="Lead">Lead</option>
        <option value="Oportunidade">Oportunidade</option>
        <option value="Convertido">Convertido</option>
      </select>

      <label>Equipe:</label>
      <select v-model="selectedTeam" @change="fetchData">
        <option value="">Todas</option>
        <option value="Equipe A">Equipe A</option>
        <option value="Equipe B">Equipe B</option>
        <option value="Equipe C">Equipe C</option>
      </select>

      <button @click="exportCSV" class="export-btn">📤 Exportar CSV</button>
      <button @click="exportToPDF" class="export-btn">📄 Exportar PDF</button>
    </div>

    <!-- Indicadores -->
    <IndicadoresConversao
      v-if="widgetsAtivos.includes('indicadores')"
      :indicadores="indicadoresConversao"
    />

    <!-- Estatísticas -->
    <div class="stats-cards">
      <div class="card" v-for="(value, key) in stats" :key="key">
        <h4>{{ key }}</h4>
        <p>{{ value }}</p>
      </div>
    </div>

    <!-- Gráficos -->
    <div class="charts-section">
      <div v-if="widgetsAtivos.includes('lineChart')" class="chart-box">
        <h3>Evolução de Leads</h3>
        <LineChart :chartData="leadsChartData" />
      </div>

      <div v-if="widgetsAtivos.includes('pieChart')" class="chart-box">
        <h3>Desempenho por Fonte</h3>
        <PieChart :chartData="sourceChartData" />
      </div>

      <div v-if="widgetsAtivos.includes('funnelChart')" class="chart-box full-width">
        <h3>Funil de Conversão</h3>
        <FunilChart :data="funnelData" />
      </div>

      <div v-if="widgetsAtivos.includes('teamChart')" class="chart-box full-width">
        <h3>Comparativo por Equipe</h3>
        <ComparativoEquipeChart :data="teamComparisonData" />
      </div>

      <div v-if="widgetsAtivos.includes('campaignChart')" class="chart-box full-width">
        <h3>Comparativo por Campanha</h3>
        <ComparativoCampanhaChart :data="campanhaChartData" />
      </div>
    </div>

    <!-- PDF invisível -->
    <RelatorioPDF
      ref="pdfRef"
      :stats="stats"
      :funnelData="funnelData"
      :period="selectedPeriod"
      :source="selectedSource"
      :status="selectedStatus"
      style="display: none"
    />

    <!-- Agendamento Relatório -->
    <AgendamentoRelatorio
      :periodo="selectedPeriod"
      :origem="selectedSource"
      :status="selectedStatus"
    />
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue';
  import { useToast } from 'vue-toastification';
  import html2pdf from 'html2pdf.js';
  import apiService from '@/services/apiService';
  import LineChart from '@/components/Dashboard/LineChart.vue';
  import PieChart from '@/components/Dashboard/PieChart.vue';
  import FunilChart from '@/components/Dashboard/Funil/FunilChart.vue';
  import ComparativoEquipeChart from '@/components/Dashboard/ComparativoEquipeChart.vue';
  import ComparativoCampanhaChart from '@/components/Dashboard/ComparativoCampanhaChart.vue';
  import IndicadoresConversao from '@/components/Dashboard/IndicadoresConversao.vue';
  import RelatorioPDF from '@/components/Dashboard/Funil/RelatorioPDF.vue';
  import AgendamentoRelatorio from '@/components/Dashboard/AgendamentoRelatorio.vue';

  const toast = useToast();

  // Filtros
  const selectedPeriod = ref('30');
  const selectedSource = ref('');
  const selectedStatus = ref('');
  const selectedTeam = ref('');

  // Dados
  const stats = ref({});
  const leadsChartData = ref(null);
  const sourceChartData = ref(null);
  const funnelData = ref([]);
  const teamComparisonData = ref(null);
  const campanhaChartData = ref(null);
  const indicadoresConversao = ref({});
  const pdfRef = ref(null);

  // Painel personalizável
  const todosWidgets = [
    'lineChart',
    'pieChart',
    'funnelChart',
    'teamChart',
    'campaignChart',
    'indicadores'
  ];

  const widgetLabels = {
    lineChart: 'Evolução de Leads',
    pieChart: 'Desempenho por Fonte',
    funnelChart: 'Funil de Conversão',
    teamChart: 'Comparativo por Equipe',
    campaignChart: 'Comparativo por Campanha',
    indicadores: 'Indicadores de Conversão'
  };

  const widgetsAtivos = ref(
    JSON.parse(localStorage.getItem('widgetsAtivos')) || [...todosWidgets]
  );

  const salvarPreferencias = () => {
    localStorage.setItem('widgetsAtivos', JSON.stringify(widgetsAtivos.value));
  };

  // Carregar dados
  const fetchData = async () => {
    try {
      const statsRes = await apiService.getDashboardStats();
      stats.value = statsRes.data;

      const leadsRes = await apiService.getLeadsOverTime(
        selectedPeriod.value,
        selectedSource.value,
        selectedStatus.value
      );
      leadsChartData.value = {
        labels: leadsRes.data.map(item => item.date),
        datasets: [{
          label: 'Leads',
          data: leadsRes.data.map(item => item.count),
          borderColor: '#3A378A',
          backgroundColor: 'rgba(58,55,138,0.2)',
          fill: true,
          tension: 0.4
        }]
      };

      const sourceRes = await apiService.getPerformanceBySource(selectedPeriod.value);
      sourceChartData.value = {
        labels: sourceRes.data.map(item => item.source),
        datasets: [{
          label: 'Leads por Fonte',
          data: sourceRes.data.map(item => item.count),
          backgroundColor: ['#3A378A', '#6C63FF', '#A29BFE', '#81ECEC', '#55EFC4']
        }]
      };

      funnelData.value = [
        { etapa: 'Leads', valor: 1200 },
        { etapa: 'Oportunidades', valor: 600 },
        { etapa: 'Propostas', valor: 300 },
        { etapa: 'Convertidos', valor: 150 }
      ];

      const teamRes = await apiService.getTeamPerformance(selectedTeam.value);
      teamComparisonData.value = {
        labels: teamRes.data.map(item => item.team),
        datasets: [{
          label: 'Leads por Equipe',
          data: teamRes.data.map(item => item.count),
          backgroundColor: ['#3A378A', '#6C63FF', '#A29BFE']
        }]
      };

      const indicadoresRes = await apiService.getConversionIndicators();
      indicadoresConversao.value = indicadoresRes.data;

      const campanhaRes = await apiService.getCampaignPerformance();
      campanhaChartData.value = {
        labels: campanhaRes.data.map(item => item.campanha),
        datasets: [{
          label: 'Conversões por Campanha',
          data: campanhaRes.data.map(item => item.conversoes),
          backgroundColor: ['#3A378A', '#6C63FF', '#A29BFE']
        }]
      };
    } catch (error) {
      toast.error('Erro ao carregar dados dos relatórios.');
      console.error(error);
    }
  };

  // Exportar CSV
  const exportCSV = async () => {
    try {
      const response = await apiService.exportContacts();
      const blob = new Blob([response.data], { type: 'text/csv' });
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = 'relatorio_leads.csv';
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      URL.revokeObjectURL(url);
      toast.success('Relatório exportado com sucesso!');
    } catch {
      toast.error('Erro ao exportar relatório.');
    }
  };

  // Exportar PDF
  const exportToPDF = () => {
    const element = pdfRef.value?.pdfContent;
    if (!element) return toast.error('Erro ao gerar PDF.');

    html2pdf()
      .set({ margin: 10, filename: 'relatorio_desempenho.pdf', html2canvas: { scale: 2 } })
      .from(element)
      .save();
  };

  onMounted(fetchData);
</script>

<style scoped>

    :root {
    --primary-color: #3A378A;
    --primary-color-dark: #2c2a6e;
    --ui-bg: #f9f9fb;
    --ui-border: #dcdce6;
    --bg-color: #ffffff;
    --text-color: #333333;
  }

  .reports-view {
    padding: 2rem;
    background-color: var(--bg-color);
    color: var(--text-color);
  }

  /* Seletor de widgets */
  .widget-selector {
    display: flex;
    flex-wrap: wrap;
    gap: 1rem;
    margin-bottom: 2rem;
  }
  .widget-selector label {
    display: flex;
    align-items: center;
    gap: 0.5rem;
    font-weight: 500;
    color: var(--text-color);
  }
  .widget-selector input[type="checkbox"] {
    accent-color: var(--primary-color);
  }

  /* Filtros */
  .filters-bar {
    display: flex;
    flex-wrap: wrap;
    gap: 1rem;
    align-items: center;
    margin-bottom: 2rem;
  }
  .filters-bar label {
    font-weight: 600;
    color: var(--text-color);
  }
  .filters-bar select {
    padding: 8px 12px;
    border-radius: 8px;
    border: 1px solid var(--ui-border);
    background-color: var(--bg-color);
    color: var(--text-color);
  }

  /* Botões de exportação */
  .export-btn {
    padding: 8px 16px;
    background-color: var(--primary-color);
    color: white;
    border: none;
    border-radius: 8px;
    font-weight: bold;
    cursor: pointer;
    transition: background-color 0.2s ease;
  }
  .export-btn:hover {
    background-color: var(--primary-color-dark);
  }

  /* Cards de estatísticas */
  .stats-cards {
    display: flex;
    gap: 1rem;
    margin-bottom: 2rem;
    flex-wrap: wrap;
  }
  .card {
    flex: 1;
    min-width: 200px;
    background-color: var(--ui-bg);
    border: 1px solid var(--ui-border);
    border-radius: 12px;
    padding: 1rem;
    text-align: center;
  }
  .card h4 {
    margin-bottom: 0.5rem;
    color: var(--text-color);
  }
  .card p {
    font-size: 1.5rem;
    font-weight: bold;
    color: var(--primary-color);
  }

  /* Gráficos */
  .charts-section {
    display: flex;
    flex-wrap: wrap;
    gap: 2rem;
  }
  .chart-box {
    flex: 1;
    min-width: 300px;
    background-color: var(--ui-bg);
    border: 1px solid var(--ui-border);
    border-radius: 12px;
    padding: 1rem;
  }
  .chart-box.full-width {
    flex-basis: 100%;
  }
  .chart-box h3 {
    margin-bottom: 1rem;
    color: var(--text-color);
  }


</style>



