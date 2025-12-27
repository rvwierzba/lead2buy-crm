<template>
  <div class="card">
    <h4>Performance por Fonte</h4>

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
import ApexChart from 'vue3-apexcharts'
import { useReportStore } from '@/stores/reportStore'

const props = defineProps({
  user: Object
})

const store = useReportStore()

const sources = computed(() => store.userSources || [])

const series = computed(() => [
  {
    name: 'Conversão (%)',
    data: sources.value.map(s => s.conversionRate)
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
  colors: ['var(--primary-color)'],
  xaxis: {
    categories: sources.value.map(s => s.source),
    labels: { style: { colors: 'var(--text-color)' } }
  },
  yaxis: {
    labels: { style: { colors: 'var(--text-color)' } }
  },
  tooltip: {
    theme: document.documentElement.classList.contains('dark')
      ? 'dark'
      : 'light',
    y: {
      formatter: val => `${val.toFixed(1)}%`
    }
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
