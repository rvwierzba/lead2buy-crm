<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Relatório de Metas</h2>

      <div class="actions">
        <input type="month" v-model="period" @change="load" class="filter-input" />
        <button class="btn" @click="load" :disabled="store.loading">Recarregar</button>
      </div>
    </div>

    <div v-if="store.loading" class="loading">Carregando relatório...</div>
    <div v-if="store.error" class="error">{{ store.error }}</div>

    <div v-if="store.report" class="content">
      <GoalsReportChart
        :labels="store.report.labels"
        :leads="store.report.leads"
        :opportunities="store.report.opportunities"
        :converted="store.report.converted"
        :revenue="store.report.revenue"
      />

      <GoalsReportTable
        :labels="store.report.labels"
        :leads="store.report.leads"
        :opportunities="store.report.opportunities"
        :converted="store.report.converted"
        :revenue="store.report.revenue"
        :conversionRate="store.report.conversionRate"
      />
    </div>
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import GoalsReportChart from '@/components/reports/GoalsReportChart.vue'
import GoalsReportTable from '@/components/reports/GoalsReportTable.vue'
import { useGoalsReportStore } from '@/stores/goalsReportStore'

const store = useGoalsReportStore()

const period = ref(new Date().toISOString().slice(0, 7))

async function load() {
  await store.fetchReport(period.value)
}

onMounted(load)
</script>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 1.25rem;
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

.content {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}
</style>
