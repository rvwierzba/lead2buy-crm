<template>
  <div class="card">
    <h3>{{ title }}</h3>
    <BaseChart
      type="bar"
      :options="chart.options"
      :series="chart.series"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue'
import BaseChart from '@/components/charts/BaseChart.vue'

const props = defineProps({
  title: { type: String, default: 'Meta vs Realizado' },
  goalLeads: { type: Number, default: 0 },
  goalConverted: { type: Number, default: 0 },
  goalRevenue: { type: Number, default: 0 },
  currentLeads: { type: Number, default: 0 },
  currentConverted: { type: Number, default: 0 },
  currentRevenue: { type: Number, default: 0 }
})

const chart = computed(() => {
  const categories = ['Leads', 'Convertidos', 'Receita']

  return {
    options: {
      chart: { id: 'goals-vs-actual' },
      xaxis: { categories },
      theme: {
        mode: document.documentElement.classList.contains('dark') ? 'dark' : 'light'
      }
    },
    series: [
      {
        name: 'Meta',
        data: [props.goalLeads, props.goalConverted, props.goalRevenue]
      },
      {
        name: 'Realizado',
        data: [props.currentLeads, props.currentConverted, props.currentRevenue]
      }
    ]
  }
})
</script>
