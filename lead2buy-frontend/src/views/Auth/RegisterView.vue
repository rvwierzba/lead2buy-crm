<template>
  <AuthLayout>
    <form @submit.prevent="submit">
      <div class="form">
        <input
          v-model="fullName"
          class="input"
          placeholder="Nome completo"
          required
        />

        <input
          v-model="companyName"
          class="input"
          placeholder="Nome da empresa"
          required
        />

        <input
          v-model="email"
          class="input"
          type="email"
          placeholder="Email"
          required
        />

        <input
          v-model="password"
          class="input"
          type="password"
          placeholder="Senha"
          required
        />

        <input
          v-model="confirmPassword"
          class="input"
          type="password"
          placeholder="Confirmar senha"
          required
        />
      </div>

      <button class="btn" type="submit" :disabled="loading">
        {{ loading ? 'Criando conta...' : 'Criar minha conta' }}
      </button>

      <p class="helper">
        Já tem conta?
        <RouterLink to="/login">Entrar</RouterLink>
      </p>

      <p v-if="error" class="error">{{ error }}</p>
    </form>
  </AuthLayout>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import apiService from '@/services/apiService'
import AuthLayout from '@/layouts/AuthLayout.vue'

const router = useRouter()

const fullName = ref('')
const companyName = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const loading = ref(false)
const error = ref(null)

// Limpa erro ao digitar
watch([fullName, companyName, email, password, confirmPassword], () => {
  error.value = null
})

async function submit() {
  error.value = null

  if (password.value !== confirmPassword.value) {
    error.value = 'As senhas não coincidem.'
    return
  }

  loading.value = true

  try {
    await apiService.register({
      fullName: fullName.value,
      companyName: companyName.value,
      email: email.value,
      password: password.value,
      confirmPassword: confirmPassword.value
    })

    router.push('/login')
  } catch (err) {
    console.error(err)
    error.value = err.response?.data?.message || 'Não foi possível realizar o cadastro.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.form {
  display: flex;
  flex-direction: column;
  gap: 0.7rem;
  margin-bottom: 1rem;
}

.input {
  padding: 0.5rem 0.7rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}

.btn {
  width: 100%;
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.6rem;
  border-radius: 6px;
  cursor: pointer;
}

.helper {
  margin-top: 0.75rem;
  font-size: 0.9rem;
}

.error {
  margin-top: 0.5rem;
  color: red;
}
</style>
