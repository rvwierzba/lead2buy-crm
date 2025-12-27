<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Mapa de Performance por Origem</h2>

      <div class="actions">
        <input type="month" v-model="period" @change="reload" class="filter-input" />

        <select v-model="selectedUser" @change="reload" class="filter-input">
          <option value="">Todos os responsáveis</option>
          <option v-for="u in users" :key="u.id" :value="u.id">
            {{ u.name }}
          </option>
        </select>

        <button class="btn" @click="reload" :disabled="store.loading">
          Atualizar
        </button>
      </div>
    </div>

    <div v-if="store.loading" class="loading">Carregando...</div>
    <div v-if="store.error" class="error">{{ store.error }}</div>

    <OriginPerformanceList :origins="store.origins" />
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import OriginPerformanceList from '@/components/goals/OriginPerformanceList.vue'
import { useGoalsOriginStore } from '@/stores/goalsOriginStore'
import { useUserStore } from '@/stores/userStore'

const store = useGoalsOriginStore()
const userStore = useUserStore()

const period = ref(new Date().toISOString().slice(0, 7))
const selectedUser = ref('')
const users = ref([])

async function reload() {
  await store.fetchOrigins(period.value, selectedUser.value || null)
}

onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users
  reload()
})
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
