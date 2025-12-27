<template>
  <div class="card">
    <h4>Usuário vs Média do Time</h4>

    <apexchart
      width="100%"
      height="300"
      type="bar"
      :options="chartOptions"
      :series="series"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue'
import ApexChart from 'vue3-apexcharts'
import { useReportStore } from '@/stores/reportStore'

const props = defineProps({
  user: Object
})

const store = useReportStore()

// Média do time
const teamAvg = computed(() => {
  const users = store.performanceByUser || []
  if (users.length === 0) return null

  const avg = {
    leads: 0,
    opportunities: 0,
    converted: 0,
    revenue: 0,
    conversionRate: 0
  }

  users.forEach(u => {
    avg.leads += u.leads
    avg.opportunities += u.opportunities
    avg.converted += u.converted
    avg.revenue += u.revenue
    avg.conversionRate += u.conversionRate
  })

  const count = users.length
  avg.leads /= count
  avg.opportunities /= count
  avg.converted /= count
  avg.revenue /= count
  avg.conversionRate /= count

  return avg
})

const series = computed(() => [
  {
    name: props.user?.user || 'Usuário',
    data: [
      props.user?.leads || 0,
      props.user?.opportunities || 0,
      props.user?.converted || 0,
      props.user?.revenue || 0,
      props.user?.conversionRate || 0
    ]
  },
  {
    name: 'Média do Time',
    data: [
      teamAvg.value?.leads || 0,
      teamAvg.value?.opportunities || 0,
      teamAvg.value?.converted || 0,
      teamAvg.value?.revenue || 0,
      teamAvg.value?.conversionRate || 0
    ]
  }
])

const chartOptions = computed(() => ({
  chart: { toolbar: { show: false } },
  plotOptions: {
    bar: {
      horizontal: true,
      barHeight: '60%',
      borderRadius: 4
    }
  },
  colors: ['var(--primary-color)', 'var(--text-color-muted)'],
  xaxis: {
    categories: [
      'Leads',
      'Oportunidades',
      'Vendas',
      'Receita',
      'Conversão (%)'
    ],
    labels: { style: { colors: 'var(--text-color)' } }
  },
  yaxis: {
    labels: { style: { colors: 'var(--text-color)' } }
  },
  tooltip: {
    theme: document.documentElement.classList.contains('dark')
      ? 'dark'
      : 'light'
  },
  legend: {
    labels: { colors: 'var(--text-color)' }
  }
}))
</script>

<style scoped>
.card {
  margin-top: 1rem;
}
</style>
