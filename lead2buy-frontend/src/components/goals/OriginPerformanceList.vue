<template>
  <div class="origin-list">
    <OriginPerformanceCard
      v-for="o in origins"
      :key="o.name"
      :origin="o"
    />
  </div>
</template>

<script setup>
import OriginPerformanceCard from './OriginPerformanceCard.vue'

const props = defineProps({
  origins: { type: Array, required: true }
})
</script>

<style scoped>
.origin-list {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}
</style>
