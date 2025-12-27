<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Histórico de Metas</h2>
    </div>

    <GoalHistoryFilters
      :period="period"
      :users="users"
      @update:filters="applyFilters"
    />

    <div v-if="store.loading" class="loading">Carregando...</div>
    <div v-if="store.error" class="error">{{ store.error }}</div>

    <GoalHistoryTable
      :history="filteredHistory"
      :users="users"
    />
  </DefaultLayout>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import GoalHistoryFilters from '@/components/goals/GoalHistoryFilters.vue'
import GoalHistoryTable from '@/components/goals/GoalHistoryTable.vue'
import { useGoalsHistoryStore } from '@/stores/goalsHistoryStore'
import { useUserStore } from '@/stores/userStore'

const store = useGoalsHistoryStore()
const userStore = useUserStore()

const users = ref([])

const period = ref(new Date().toISOString().slice(0, 7))
const filters = ref({ period: period.value, userId: null })

const filteredHistory = computed(() => {
  let list = store.history

  if (filters.value.userId) {
    list = list.filter(h => h.userId === filters.value.userId)
  }

  return list
})

function applyFilters(f) {
  filters.value = f

  // Só recarrega do backend se o período mudou
  if (f.period !== period.value) {
    period.value = f.period
    store.fetchHistory(f.period)
  }
}

onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users

  store.fetchHistory(period.value)
})
</script>

<style scoped>
.page-header {
  margin-bottom: 1rem;
}
.loading {
  padding: 1rem;
}
.error {
  padding: 1rem;
  color: red;
}
</style>
