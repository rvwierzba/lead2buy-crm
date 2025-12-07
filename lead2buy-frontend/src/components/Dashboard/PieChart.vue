<template>
  <div class="chart-container">
    <Pie :data="safeChartData" :options="chartOptions" />
    <p v-if="!safeChartData.labels.length" class="empty-message">Sem dados disponíveis</p>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { Pie } from 'vue-chartjs';
import {
  Chart as ChartJS,
  ArcElement,
  Tooltip,
  Legend
} from 'chart.js';
import { useTheme } from '@/composables/useTheme';

ChartJS.register(ArcElement, Tooltip, Legend);

const props = defineProps({
  chartData: { type: Object, required: true }
});

const safeChartData = computed(() => {
  return props.chartData && props.chartData.labels
    ? props.chartData
    : { labels: [], datasets: [{ label: 'Leads por Fonte', data: [] }] };
});

const { theme } = useTheme();

const chartOptions = computed(() => ({
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      position: 'top',
      labels: { color: theme.value === 'dark' ? '#cbd5e1' : '#64748b' }
    }
  }
}));
</script>

<style scoped>
.chart-container {
  position: relative; height: 300px;
  display: flex; justify-content: center; align-items: center;
}
.empty-message { color: #888; margin-top: 10px; }
</style>
