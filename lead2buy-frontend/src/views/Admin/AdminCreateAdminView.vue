<template>
  <div class="card">
    <h2>Criar administrador</h2>

    <div class="form">
      <input v-model="form.name" class="input" placeholder="Nome" />
      <input v-model="form.email" class="input" placeholder="Email" />
      <input v-model="form.password" class="input" type="password" placeholder="Senha" />
    </div>

    <div class="actions">
      <button class="btn" @click="save" :disabled="loading">
        Criar
      </button>
      <span v-if="error" class="error">{{ error }}</span>
      <span v-if="success" class="success">Administrador criado com sucesso.</span>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { adminApi } from '@/api'

const form = ref({
  name: '',
  email: '',
  password: ''
})

const loading = ref(false)
const error = ref(null)
const success = ref(false)

async function save() {
  loading.value = true
  error.value = null
  success.value = false
  try {
    await adminApi.createAdmin({ ...form.value })
    success.value = true
    form.value = { name: '', email: '', password: '' }
  } catch (err) {
    console.error(err)
    error.value = 'Não foi possível criar o administrador.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.form {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  margin: 0.75rem 0;
}
.input {
  padding: 0.45rem 0.6rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}
.actions {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}
.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.5rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}
.error {
  color: red;
}
.success {
  color: green;
}
</style>
