<template>
  <div class="card">
    <h3>Performance por Usuário (Conversão)</h3>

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

// Ordena usuários por conversão (desc)
const sortedUsers = computed(() => {
  return [...(store.performanceByUser || [])].sort(
    (a, b) => b.conversionRate - a.conversionRate
  )
})

const series = computed(() => [
  {
    name: 'Conversão (%)',
    data: sortedUsers.value.map(u => u.conversionRate)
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
    formatter: val => `${val.toFixed(1)}%`,
    style: {
      colors: ['var(--text-color)']
    }
  },
  xaxis: {
    categories: sortedUsers.value.map(u => u.user),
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
      formatter: val => `${val.toFixed(1)}%`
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
