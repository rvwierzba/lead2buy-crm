<template>
  <div class="chart-wrapper">
    <canvas ref="canvas"></canvas>
  </div>
</template>

<script setup>
import { onMounted, onBeforeUnmount, ref, watch } from 'vue'
import {
  Chart,
  BarController,
  BarElement,
  CategoryScale,
  LinearScale,
  Tooltip,
  Legend,
} from 'chart.js'

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip, Legend)

const props = defineProps({
  meta: { type: Number, required: true },
  real: { type: Number, required: true },
  currency: { type: Boolean, default: false },
})

const canvas = ref(null)
let chart = null

function formatValue(value) {
  if (!props.currency) return value
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })
}

function renderChart() {
  if (chart) chart.destroy()

  chart = new Chart(canvas.value, {
    type: 'bar',
    data: {
      labels: ['Meta', 'Realizado'],
      datasets: [
        {
          label: 'Meta',
          data: [props.meta, null],
          backgroundColor: 'rgba(59, 130, 246, 0.4)',
          borderColor: 'rgba(59, 130, 246, 1)',
          borderWidth: 1,
        },
        {
          label: 'Realizado',
          data: [null, props.real],
          backgroundColor: 'rgba(16, 185, 129, 0.4)',
          borderColor: 'rgba(16, 185, 129, 1)',
          borderWidth: 1,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      scales: {
        y: {
          beginAtZero: true,
          ticks: {
            callback: (value) => formatValue(value),
          },
        },
      },
      plugins: {
        tooltip: {
          callbacks: {
            label: (ctx) => {
              const label = ctx.dataset.label || ''
              const value = ctx.raw
              return `${label}: ${formatValue(value)}`
            },
          },
        },
      },
    },
  })
}

onMounted(renderChart)

watch(() => [props.meta, props.real], renderChart)

onBeforeUnmount(() => {
  if (chart) chart.destroy()
})
</script>

<style scoped>
.chart-wrapper {
  width: 100%;
  height: 260px;
  padding: 0.5rem;
}
</style>
