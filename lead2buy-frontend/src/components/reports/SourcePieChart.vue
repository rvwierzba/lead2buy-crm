<template>
  <div class="card">
    <h3>Distribuição por Origem</h3>
    <canvas ref="canvas"></canvas>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useReportStore } from '@/stores/reportStore'
import Chart from 'chart.js/auto'

const store = useReportStore()
const canvas = ref(null)
let chart = null

watch(
  () => store.performanceBySource,
  () => {
    if (!canvas.value) return

    if (chart) chart.destroy()

    const labels = store.performanceBySource.map(s => s.source)
    const values = store.performanceBySource.map(s => s.leads)

    chart = new Chart(canvas.value, {
      type: 'pie',
      data: {
        labels,
        datasets: [
          {
            data: values,
            backgroundColor: [
              '#3498db',
              '#9b59b6',
              '#e67e22',
              '#2ecc71',
              '#e74c3c'
            ]
          }
        ]
      }
    })
  },
  { immediate: true }
)
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}
</style>
