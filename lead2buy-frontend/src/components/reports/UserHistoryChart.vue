<template>
  <div class="card">
    <h4>Histórico Mensal</h4>

    <apexchart
      width="100%"
      height="300"
      type="line"
      :options="chartOptions"
      :series="series"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'
import ApexChart from 'vue3-apexcharts'

const store = useReportStore()

const history = computed(() => store.userHistory || {})

const series = computed(() => [
  {
    name: 'Leads',
    data: history.value.leads || []
  },
  {
    name: 'Oportunidades',
    data: history.value.opportunities || []
  },
  {
    name: 'Vendas',
    data: history.value.converted || []
  },
  {
    name: 'Receita',
    data: history.value.revenue || []
  }
])

const chartOptions = computed(() => ({
  chart: { toolbar: { show: false } },
  xaxis: {
    categories: history.value.months || [],
    labels: { style: { colors: 'var(--text-color)' } }
  },
  yaxis: {
    labels: { style: { colors: 'var(--text-color)' } }
  },
  colors: [
    'var(--primary-color)',
    'var(--success)',
    'var(--danger)',
    '#f1c40f'
  ],
  stroke: { width: 2 },
  tooltip: {
    theme: document.documentElement.classList.contains('dark')
      ? 'dark'
      : 'light'
  }
}))
</script>

<style scoped>
.card {
  margin-top: 1rem;
}
</style>
