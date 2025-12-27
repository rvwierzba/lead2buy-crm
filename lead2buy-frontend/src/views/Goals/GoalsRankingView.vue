<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Ranking de Responsáveis</h2>

      <div class="actions">
        <input type="month" v-model="period" @change="reload" class="filter-input" />

        <button class="btn" @click="reload" :disabled="store.loading">
          Atualizar
        </button>
      </div>
    </div>

    <div v-if="store.loading" class="loading">Carregando...</div>
    <div v-if="store.error" class="error">{{ store.error }}</div>

    <RankingList :ranking="store.ranking" />
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import RankingList from '@/components/goals/RankingList.vue'
import { useGoalsRankingStore } from '@/stores/goalsRankingStore'

const store = useGoalsRankingStore()

const period = ref(new Date().toISOString().slice(0, 7))

async function reload() {
  await store.fetchRanking(period.value)
}

onMounted(reload)
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 1rem;
}
.actions {
  display: flex;
  gap: 0.5rem;
}
.filter-input {
  padding: 0.35rem 0.5rem;
  border-radius: 4px;
  border: 1px solid var(--ui-border);
}
.loading {
  padding: 1rem;
}
.error {
  padding: 1rem;
  color: red;
}
</style>
