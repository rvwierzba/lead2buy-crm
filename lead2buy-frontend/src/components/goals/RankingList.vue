<template>
  <div class="ranking-list">
    <RankingCard
      v-for="(item, i) in ranking"
      :key="item.id"
      :item="item"
      :index="i + 1"
    />
  </div>
</template>

<script setup>
import RankingCard from './RankingCard.vue'

const props = defineProps({
  ranking: { type: Array, required: true }
})
</script>

<style scoped>
.ranking-list {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
}
</style>
