<template>
  <div class="goal-edit">

    <h1>Editar Meta</h1>

    <form v-if="loaded" @submit.prevent="save">

      <!-- Tipo de Meta -->
      <div class="form-group">
        <label>Tipo de Meta</label>
        <select v-model="form.scope">
          <option value="user">Meta Individual</option>
          <option value="team">Meta da Empresa</option>
        </select>
      </div>

      <!-- Usuário (somente se meta individual) -->
      <div v-if="form.scope === 'user'" class="form-group">
        <label>Usuário</label>
        <select v-model="form.userId" required>
          <option disabled value="">Selecione um usuário</option>
          <option v-for="u in users" :key="u.id" :value="u.id">
            {{ u.fullName }}
          </option>
        </select>
      </div>

      <!-- Tipo -->
      <div class="form-group">
        <label>Tipo</label>
        <select v-model="form.type" required>
          <option value="Leads">Leads</option>
          <option value="Appointments">Agendamentos</option>
          <option value="Opportunities">Oportunidades</option>
          <option value="Sales">Vendas</option>
          <option value="Revenue">Faturamento</option>
        </select>
      </div>

      <!-- Período -->
      <div class="form-group">
        <label>Período</label>
        <select v-model="form.period" required>
          <option value="Daily">Diário</option>
          <option value="Weekly">Semanal</option>
          <option value="Monthly">Mensal</option>
        </select>
      </div>

      <!-- Valor -->
      <div class="form-group">
        <label>Valor da Meta</label>
        <input type="number" v-model.number="form.target" required min="1" />
      </div>

      <button class="btn-primary">Salvar Alterações</button>
    </form>

    <p v-else>Carregando...</p>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useGoalsStore } from '@/stores/goalsStore'
import { useUserStore } from '@/stores/userStore'

const route = useRoute()
const router = useRouter()

const goalsStore = useGoalsStore()
const userStore = useUserStore()

const users = ref([])
const form = ref({})
const loaded = ref(false)

onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users

  const goal = await goalsStore.getGoalById(route.params.id)

  if (!goal) {
    router.push('/admin/goals')
    return
  }

  form.value = {
    scope: goal.scope,
    userId: goal.userId,
    type: goal.type,
    period: goal.period,
    target: goal.target
  }

  loaded.value = true
})

async function save() {
  await goalsStore.updateGoal(route.params.id, form.value)
  router.push('/admin/goals')
}
</script>

<style scoped>
.goal-edit {
  max-width: 500px;
  margin: 0 auto;
}

.form-group {
  margin-bottom: 16px;
}

.btn-primary {
  padding: 10px 18px;
  background: #3b82f6;
  color: white;
  border: none;
  cursor: pointer;
}
</style>
