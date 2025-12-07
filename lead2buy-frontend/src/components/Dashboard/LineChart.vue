<template>
  <div class="chart-container">
    <Line :data="safeChartData" :options="chartOptions" />
    <p v-if="!safeChartData.labels.length" class="empty-message">Sem dados disponíveis</p>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { Line } from 'vue-chartjs';
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend
} from 'chart.js';
import { useTheme } from '@/composables/useTheme';

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend);

const props = defineProps({
  chartData: { type: Object, required: true }
});

const safeChartData = computed(() => {
  return props.chartData && props.chartData.labels
    ? props.chartData
    : { labels: [], datasets: [{ label: 'Leads', data: [] }] };
});

const { theme } = useTheme();

const chartOptions = computed(() => ({
  responsive: true,
  maintainAspectRatio: false,
  scales: {
    y: {
      ticks: { color: theme.value === 'dark' ? '#cbd5e1' : '#64748b' },
      grid: { color: theme.value === 'dark' ? 'rgba(255, 255, 255, 0.1)' : 'rgba(0, 0, 0, 0.1)' }
    },
    x: {
      ticks: { color: theme.value === 'dark' ? '#cbd5e1' : '#64748b' },
      grid: { display: false }
    }
  },
  plugins: {
    legend: { display: false },
    tooltip: {
      backgroundColor: theme.value === 'dark' ? '#334155' : '#fff',
      titleColor: theme.value === 'dark' ? '#fff' : '#333',
      bodyColor: theme.value === 'dark' ? '#fff' : '#333',
    }
  }
}));
</script>

<style scoped>
.chart-container { position: relative; height: 300px; }
.empty-message { text-align: center; color: #888; margin-top: 10px; }
</style>
