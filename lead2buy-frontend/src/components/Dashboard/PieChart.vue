<template>
  <div class="chart-container">
    <Pie v-if="chartData?.labels?.length" :data="chartData" :options="chartOptions" />
    <div v-else class="loading-text">Carregando dados do gráfico...</div>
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

 defineProps({
  chartData: Object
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
.loading-text { color: var(--color-text-mute); }
</style>
