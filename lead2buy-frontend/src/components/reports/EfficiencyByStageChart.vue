<template>
  <div class="card">
    <h3>Eficiência por Etapa do Funil</h3>

    <apexchart
      width="100%"
      height="320"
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

// Dados: % por etapa
const series = computed(() => [
  {
    name: 'Eficiência (%)',
    data: [
      current.value?.efficiencyLeadToOpp ?? 0,
      current.value?.efficiencyOppToSale ?? 0,
      current.value?.efficiencyGlobal ?? 0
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
      barHeight: '60%',
      borderRadius: 4
    }
  },
  colors: ['var(--primary-color)'],
  dataLabels: {
    enabled: true,
    formatter: (val) => `${val.toFixed(1)}%`,
    style: {
      colors: ['var(--text-color)']
    }
  },
  xaxis: {
    categories: [
      'Leads → Oportunidade',
      'Oportunidade → Venda',
      'Leads → Venda (Global)'
    ],
    max: 100,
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
      : 'light',
    y: {
      formatter: (val) => `${val.toFixed(1)}%`
    }
  },
  grid: {
    borderColor: 'var(--ui-border)'
  },
  legend: {
    labels: {
      colors: 'var(--text-color)'
    }
  }
}))
</script>

<style scoped>
.card {
  margin-top: 1rem;
}
</style>
