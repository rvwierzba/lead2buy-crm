<template>
  <div class="goal-create">

    <h1>Criar Meta</h1>

    <form @submit.prevent="save">

      <!-- Tipo de meta: Individual ou Empresa -->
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

      <!-- Tipo de meta -->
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

      <!-- Valor da meta -->
      <div class="form-group">
        <label>Valor da Meta</label>
        <input type="number" v-model.number="form.target" required min="1" />
      </div>

      <button class="btn-primary">Salvar Meta</button>
    </form>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/stores/userStore'
import { useGoalsStore } from '@/stores/goalsStore'

const router = useRouter()
const userStore = useUserStore()
const goalsStore = useGoalsStore()

// Carregar usuários para metas individuais
const users = ref([])

onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users
})

// Formulário
const form = ref({
  scope: 'user',     // user | team
  userId: '',
  type: 'Leads',
  period: 'Monthly',
  target: 0
})

async function save() {
  const payload = {
    scope: form.value.scope,
    userId: form.value.scope === 'user' ? form.value.userId : null,
    type: form.value.type,
    period: form.value.period,
    target: form.value.target
  }

  const result = await goalsStore.saveGoal(payload)

  if (result) {
    router.push('/admin/goals')
  }
}
</script>

<style scoped>
.goal-create {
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
