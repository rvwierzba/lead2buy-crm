<template>
  <div class="card">
    <h3>Vendas por Responsável</h3>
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
  () => store.performanceByUser,
  () => {
    if (!canvas.value) return

    if (chart) chart.destroy()

    const labels = store.performanceByUser.map((u) => u.user)
    const values = store.performanceByUser.map((u) => u.converted)

    chart = new Chart(canvas.value, {
      type: 'bar',
      data: {
        labels,
        datasets: [
          {
            label: 'Vendas',
            data: values,
            backgroundColor: '#2ecc71',
          },
        ],
      },
    })
  },
  { immediate: true },
)
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}
</style>
