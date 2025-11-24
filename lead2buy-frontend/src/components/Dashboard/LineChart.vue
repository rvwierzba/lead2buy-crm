<template>
  <div class="chart-container">
    <Line v-if="chartData?.labels?.length" :data="chartData" :options="chartOptions" />
    <div v-else class="loading-text">Carregando dados do gráfico...</div>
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

 defineProps({
  chartData: Object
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
.loading-text { text-align: center; color: var(--color-text-mute); padding-top: 2rem; }
</style>
