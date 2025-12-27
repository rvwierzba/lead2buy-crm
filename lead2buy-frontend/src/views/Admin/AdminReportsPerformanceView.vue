<template>
  <div>
    <h3>Performance da Equipe</h3>

    <div v-if="loading" class="loading">Carregando...</div>
    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="!loading" class="card">
      <ul class="list">
        <li v-for="item in performance" :key="item.team">
          <strong>{{ item.team }}:</strong> {{ item.score }} pontos
        </li>
        <li v-if="performance.length === 0" class="empty">
          Nenhum dado disponível.
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { adminApi } from '@/api'

const performance = ref([])
const loading = ref(false)
const error = ref(null)

onMounted(async () => {
  loading.value = true
  try {
    const { data } = await adminApi.getTeamPerformance('all')
    performance.value = data
  } catch (err) {
    error.value = 'Erro ao carregar performance.'
  } finally {
    loading.value = false
  }
})
</script>

<style scoped>
.list {
  list-style: none;
  padding: 0;
  margin: 0;
}
.empty {
  color: var(--text-color-muted);
}
</style>
