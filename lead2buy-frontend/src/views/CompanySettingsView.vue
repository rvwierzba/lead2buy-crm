<template>
  <div class="company-settings">
    <h1>Configurações da Empresa</h1>

    <div v-if="loading" class="loading">Carregando...</div>

    <form v-else @submit.prevent="save">
      <div class="form-group">
        <label>Nome da Empresa</label>
        <input v-model="form.name" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Email Comercial</label>
        <input v-model="form.email" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Telefone</label>
        <input v-model="form.phone" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>CEP</label>
        <input v-model="form.cep" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Rua</label>
        <input v-model="form.street" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Número</label>
        <input v-model="form.number" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Bairro</label>
        <input v-model="form.neighborhood" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Cidade</label>
        <input v-model="form.city" :disabled="!isAdmin" />
      </div>

      <div class="form-group">
        <label>Estado</label>
        <input v-model="form.state" :disabled="!isAdmin" />
      </div>

      <button v-if="isAdmin" class="btn-primary">Salvar</button>
    </form>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useCompanyStore } from '@/stores/companyStore'
import { useAuthStore } from '@/stores/authStore'

const companyStore = useCompanyStore()
const auth = useAuthStore()

const loading = computed(() => companyStore.loading)
const isAdmin = computed(() => auth.user?.role === 'Admin')

const form = ref({
  name: '',
  email: '',
  phone: '',
  cep: '',
  street: '',
  number: '',
  neighborhood: '',
  city: '',
  state: '',
})

onMounted(async () => {
  await companyStore.loadCompany()
  Object.assign(form.value, companyStore.company)
})

async function save() {
  await companyStore.updateCompany(form.value)
  alert('Configurações atualizadas com sucesso')
}
</script>

<style scoped>
.company-settings {
  max-width: 600px;
  margin: 0 auto;
}

.form-group {
  margin-bottom: 16px;
}

input {
  width: 100%;
  padding: 8px;
}
</style>
