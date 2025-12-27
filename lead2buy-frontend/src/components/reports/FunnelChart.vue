<template>
  <div class="card">
    <h3>Funil de Conversão</h3>

    <apexchart
      width="100%"
      height="380"
      type="bar"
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

const current = computed(() => store.funnelCompare?.current || null)

const series = computed(() => [
  {
    name: 'Quantidade',
    data: [
      current.value?.totalLeads ?? 0,
      current.value?.opportunities ?? 0,
      current.value?.converted ?? 0
    ]
  }
])

const chartOptions = computed(() => ({
  chart: {
    toolbar: { show: false },
    animations: { enabled: true }
  },
  plotOptions: {
    bar: {
      horizontal: true,
      barHeight: '70%',
      distributed: true
    }
  },
  colors: [
    'var(--primary-color)',
    'var(--success)',
    'var(--danger)'
  ],
  dataLabels: {
    enabled: true,
    style: {
      colors: ['var(--text-color)']
    }
  },
  xaxis: {
    categories: ['Leads', 'Oportunidades', 'Vendas'],
    labels: {
      style: { colors: 'var(--text-color)' }
    }
  },
  yaxis: {
    labels: {
      style: { colors: 'var(--text-color)' }
    }
  },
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
