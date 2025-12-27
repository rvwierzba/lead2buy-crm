<template>
  <apexchart
    :type="type"
    :options="options"
    :series="series"
    height="300"
  />
</template>

<script setup>
import ApexChart from 'vue3-apexcharts'

defineProps({
  type: { type: String, default: 'line' },
  options: { type: Object, required: true },
  series: { type: Array, required: true }
})
</script>
