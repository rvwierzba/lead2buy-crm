<template>
  <div class="comparativo-equipe-chart">
    <Bar :data="data" :options="options" />
  </div>
</template>

<script setup>
import { Bar } from 'vue-chartjs'
import {
  Chart as ChartJS,
  Title,
  Tooltip,
  Legend,
  BarElement,
  CategoryScale,
  LinearScale
} from 'chart.js'

// Registrar módulos do Chart.js
ChartJS.register(Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale)

// Props: recebe objeto Chart.js { labels, datasets }
defineProps({
  data: {
    type: Object,
    required: true
  }
})

// Configurações do gráfico
const options = {
  responsive: true,
  plugins: {
    legend: { position: 'top' },
    title: { display: false }
  },
  scales: {
    x: {
      ticks: { color: '#333', font: { weight: 'bold' } },
      grid: { color: '#e0e0e0' }
    },
    y: {
      ticks: { color: '#333' },
      grid: { color: '#e0e0e0' }
    }
  }
}
</script>

<style scoped>
.comparativo-equipe-chart {
  width: 100%;
  max-width: 800px;
  margin: 0 auto;
  background-color: #f9f9fb;
  border: 1px solid #dcdce6;
  border-radius: 12px;
  padding: 1rem;
}
</style>
