<template>
  <div class="filters">
    <div class="row">

      <!-- Período -->
      <select v-model="period" @change="applyPeriod">
        <option value="">Período</option>
        <option value="7">Últimos 7 dias</option>
        <option value="30">Últimos 30 dias</option>
        <option value="90">Últimos 90 dias</option>
        <option value="custom">Personalizado</option>
      </select>

      <!-- Personalizado -->
      <div v-if="period === 'custom'" class="custom">
        <input type="date" v-model="customStart" />
        <input type="date" v-model="customEnd" />
        <button @click="applyCustom">Aplicar</button>
      </div>

      <!-- Responsável -->
      <select v-model="filters.responsibleId" @change="refresh">
        <option value="">Responsável</option>
        <option v-for="u in users" :key="u.id" :value="u.id">
          {{ u.name }}
        </option>
      </select>

      <!-- Origem -->
      <select v-model="filters.sourceId" @change="refresh">
        <option value="">Origem</option>
        <option v-for="s in sources" :key="s.id" :value="s.id">
          {{ s.name }}
        </option>
      </select>

      <button class="clear" @click="clear">Limpar</button>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useFilterStore } from '@/stores/filterStore'
import { useReportStore } from '@/stores/reportStore'
import api from '@/api'

const filters = useFilterStore()
const reports = useReportStore()

const period = ref('')
const customStart = ref('')
const customEnd = ref('')

const users = ref([])
const sources = ref([])

async function loadOptions() {
  const u = await api.get('/users')
  users.value = u.data

  const s = await api.get('/lead-sources')
  sources.value = s.data
}

function applyPeriod() {
  if (period.value === 'custom') return
  if (!period.value) return

  filters.setPeriod(Number(period.value))
  refresh()
}

function applyCustom() {
  if (!customStart.value || !customEnd.value) return
  filters.setCustomPeriod(customStart.value, customEnd.value)
  refresh()
}

function refresh() {
  reports.refreshAllReports()
}

function clear() {
  filters.clearFilters()
  period.value = ''
  customStart.value = ''
  customEnd.value = ''
  refresh()
}

loadOptions()
</script>

<style scoped>
.filters {
  padding: 1rem;
  background: var(--ui-bg);
  border-radius: 8px;
  margin-bottom: 1rem;
}

.row {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

.custom {
  display: flex;
  gap: 0.5rem;
}

.clear {
  background: #e74c3c;
  color: #fff;
  border: none;
  padding: 0.4rem 0.8rem;
  border-radius: 4px;
}
</style>
