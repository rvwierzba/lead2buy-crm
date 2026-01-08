<template>
  <div class="card">
    <h3>Evolução de Leads e Vendas</h3>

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
  () => store.timeline,
  () => {
    if (!canvas.value) return

    if (chart) chart.destroy()

    const labels = store.timeline.map((t) => new Date(t.date).toLocaleDateString('pt-BR'))
    const leads = store.timeline.map((t) => t.leads)
    const sales = store.timeline.map((t) => t.sales)

    chart = new Chart(canvas.value, {
      type: 'line',
      data: {
        labels,
        datasets: [
          {
            label: 'Leads',
            data: leads,
            borderColor: '#3498db',
            tension: 0.3,
          },
          {
            label: 'Vendas',
            data: sales,
            borderColor: '#2ecc71',
            tension: 0.3,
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
