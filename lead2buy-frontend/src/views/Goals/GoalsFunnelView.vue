<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Funil de Metas</h2>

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

    <div v-if="!store.loading" class="content">

      <!-- FUNIL VISUAL -->
      <div class="card full-width">
        <h3>Funil Visual</h3>
        <FunnelVisual :funnel="store.funnel" />
      </div>

      <!-- ETAPAS DO FUNIL -->
      <div class="grid">
        <FunnelStage
          title="Leads"
          :value="store.funnel.leads"
          :percent="leadToOpp"
        />

        <FunnelStage
          title="Oportunidades"
          :value="store.funnel.opportunities"
          :percent="oppToConv"
        />

        <FunnelStage
          title="Convertidos"
          :value="store.funnel.converted"
          :percent="globalEff"
        />

        <div class="card">
          <h4>Receita Total</h4>
          <strong class="value">R$ {{ format(store.funnel.revenue) }}</strong>
        </div>
      </div>

    </div>
  </DefaultLayout>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import FunnelVisual from '@/components/goals/FunnelVisual.vue'
import FunnelStage from '@/components/goals/FunnelStage.vue'
import { useGoalsFunnelStore } from '@/stores/goalsFunnelStore'
import { useUserStore } from '@/stores/userStore'

const store = useGoalsFunnelStore()
const userStore = useUserStore()

const period = ref(new Date().toISOString().slice(0, 7))
const selectedUser = ref('')
const users = ref([])

function percent(a, b) {
  if (!a || a === 0) return 0
  return Number(((b / a) * 100).toFixed(1))
}

const leadToOpp = computed(() =>
  percent(store.funnel.leads, store.funnel.opportunities)
)

const oppToConv = computed(() =>
  percent(store.funnel.opportunities, store.funnel.converted)
)

const globalEff = computed(() =>
  percent(store.funnel.leads, store.funnel.converted)
)

function format(value) {
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

async function reload() {
  await store.fetchFunnel(period.value, selectedUser.value || null)
}

onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users
  await reload()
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
.grid {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}
.full-width {
  grid-column: 1 / -1;
}
.value {
  font-size: 1.4rem;
}
.loading {
  padding: 1rem;
}
.error {
  padding: 1rem;
  color: red;
}
</style>
