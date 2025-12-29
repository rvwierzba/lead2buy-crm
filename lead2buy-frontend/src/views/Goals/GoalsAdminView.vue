<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Administração de Metas</h2>

      <div class="actions">
        <input
          type="month"
          v-model="filterPeriod"
          @change="reload"
          class="filter-input"
        />

        <button class="btn" @click="reload" :disabled="goalsStore.loading">
          Recarregar
        </button>

        <button class="btn" @click="goCreate">
          Criar Meta
        </button>
      </div>
    </div>

    <div v-if="goalsStore.loading" class="loading">
      Carregando metas...
    </div>

    <div v-if="goalsStore.error" class="error">
      {{ goalsStore.error }}
    </div>

    <div class="grid">

      <!-- LISTA DE METAS INDIVIDUAIS -->
      <div class="card">
        <div class="card-header">
          <h3>Metas Individuais</h3>
        </div>

        <table class="table">
          <thead>
            <tr>
              <th>Usuário</th>
              <th>Período</th>
              <th>Leads</th>
              <th>Conv.</th>
              <th>Receita</th>
              <th>Ações</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="goal in userGoals" :key="goal.id">
              <td>{{ getUserName(goal.userId) }}</td>
              <td>{{ goal.period }}</td>
              <td>{{ goal.leads }}</td>
              <td>{{ goal.converted }}</td>
              <td>R$ {{ goal.revenue }}</td>
              <td>
                <button class="btn small" @click="edit(goal.id)">Editar</button>
                <button class="btn small danger" @click="deleteGoal(goal.id)">Excluir</button>
              </td>
            </tr>

            <tr v-if="userGoals.length === 0">
              <td colspan="6" class="empty">Nenhuma meta encontrada.</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- LISTA DE METAS DO TIME -->
      <div class="card">
        <div class="card-header">
          <h3>Metas da Empresa</h3>
        </div>

        <table class="table">
          <thead>
            <tr>
              <th>Período</th>
              <th>Leads</th>
              <th>Conv.</th>
              <th>Receita</th>
              <th>Ações</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="goal in teamGoals" :key="goal.id">
              <td>{{ goal.period }}</td>
              <td>{{ goal.leads }}</td>
              <td>{{ goal.converted }}</td>
              <td>R$ {{ goal.revenue }}</td>
              <td>
                <button class="btn small" @click="edit(goal.id)">Editar</button>
                <button class="btn small danger" @click="deleteGoal(goal.id)">Excluir</button>
              </td>
            </tr>

            <tr v-if="teamGoals.length === 0">
              <td colspan="5" class="empty">Nenhuma meta encontrada.</td>
            </tr>
          </tbody>
        </table>
      </div>

    </div>
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useGoalsStore } from '@/stores/goalsStore'
import { useUserStore } from '@/stores/userStore'

const router = useRouter()
const goalsStore = useGoalsStore()
const userStore = useUserStore()

const filterPeriod = ref('')
const userGoals = ref([])
const teamGoals = ref([])

function getUserName(id) {
  const user = userStore.users.find(u => u.id === id)
  return user ? user.name : '—'
}

async function reload() {
  userGoals.value = await goalsStore.listUserGoals(filterPeriod.value)
  teamGoals.value = await goalsStore.listTeamGoals(filterPeriod.value)
}

function goCreate() {
  router.push('/admin/goals/create')
}

function edit(id) {
  router.push(`/admin/goals/${id}`)
}

async function deleteGoal(id) {
  await goalsStore.deleteGoal(id)
  reload()
}

onMounted(async () => {
  await userStore.loadUsers()
  reload()
})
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

.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn.small {
  padding: 0.25rem 0.5rem;
  font-size: 0.8rem;
}

.btn.danger {
  background-color: #dc2626;
}

.btn.cancel {
  background-color: #6b7280;
}

.grid {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(360px, 1fr));
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.export-buttons {
  display: flex;
  gap: 0.25rem;
}

.form {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form input,
.form select {
  padding: 0.35rem 0.5rem;
  border-radius: 4px;
  border: 1px solid var(--ui-border);
  background: var(--ui-bg);
  color: inherit;
}

.table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 0.5rem;
}

.table th,
.table td {
  padding: 0.5rem;
  border-bottom: 1px solid var(--ui-border);
}

.empty {
  text-align: center;
  padding: 1rem;
  color: var(--text-color-muted);
}

.loading {
  padding: 1rem;
}

.error {
  padding: 1rem;
  color: red;
}
</style>
