<template>
  <div class="chart-wrapper">
    <canvas ref="canvas"></canvas>
  </div>
</template>

<script setup>
import { onMounted, ref, watch } from 'vue'
import {
  Chart,
  LineController,
  LineElement,
  PointElement,
  CategoryScale,
  LinearScale,
  BarController,
  BarElement,
} from 'chart.js'

Chart.register(
  LineController,
  LineElement,
  PointElement,
  CategoryScale,
  LinearScale,
  BarController,
  BarElement,
)

const props = defineProps({
  labels: Array,
  leads: Array,
  opportunities: Array,
  converted: Array,
  revenue: Array,
})

const canvas = ref(null)
let chart = null

function renderChart() {
  if (!canvas.value) return

  if (chart) chart.destroy()

  chart = new Chart(canvas.value, {
    type: 'bar',
    data: {
      labels: props.labels,
      datasets: [
        {
          label: 'Leads',
          data: props.leads,
          backgroundColor: '#3b82f6',
        },
        {
          label: 'Oportunidades',
          data: props.opportunities,
          backgroundColor: '#f59e0b',
        },
        {
          label: 'Convertidos',
          data: props.converted,
          backgroundColor: '#10b981',
        },
        {
          type: 'line',
          label: 'Receita (R$)',
          data: props.revenue,
          borderColor: '#ef4444',
          backgroundColor: '#ef4444',
          yAxisID: 'y1',
        },
      ],
    },
    options: {
      responsive: true,
      scales: {
        y: { beginAtZero: true },
        y1: {
          beginAtZero: true,
          position: 'right',
          grid: { drawOnChartArea: false },
        },
      },
    },
  })
}

onMounted(renderChart)
watch(props, renderChart)
</script>

<style scoped>
.chart-wrapper {
  width: 100%;
  height: 380px;
}
</style>
