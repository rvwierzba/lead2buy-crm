<template>
  <DefaultLayout>
    <h2>Relatórios</h2>

    <div class="grid">
      <div class="card">
        <h3>Leads por status</h3>
        <ul>
          <li v-for="(count, status) in stats.leadsByStatus" :key="status">
            <strong>{{ formatStatus(status) }}:</strong> {{ count }}
          </li>
        </ul>
      </div>

      <div class="card">
        <h3>Origem dos leads</h3>
        <ul>
          <li v-for="item in stats.performanceBySource" :key="item.source">
            <strong>{{ item.source }}:</strong> {{ item.count }}
          </li>
        </ul>
      </div>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import { dashboardApi } from '@/api'

const stats = ref({
  leadsByStatus: {},
  performanceBySource: []
})

onMounted(async () => {
  const [statusRes, perfRes] = await Promise.all([
    dashboardApi.getDashboardStats(),
    dashboardApi.getPerformanceBySource()
  ])

  stats.value.leadsByStatus = statusRes.data.leadsByStatus
  stats.value.performanceBySource = perfRes.data
})

function formatStatus(s) {
  const map = {
    novo: 'Novo',
    em_andamento: 'Em andamento',
    convertido: 'Convertido',
    perdido: 'Perdido'
  }
  return map[s] || s
}
</script>

<style scoped>
.grid {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}
</style>
