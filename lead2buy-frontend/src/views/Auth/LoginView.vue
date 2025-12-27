<template>
  <AuthLayout>
    <form @submit.prevent="submit">
      <div class="form">
        <input v-model="email" class="input" type="email" placeholder="Email" required />
        <input
          v-model="password"
          class="input"
          type="password"
          placeholder="Senha"
          required
        />
      </div>

      <button class="btn" type="submit" :disabled="loading">
        Entrar
      </button>

      <p class="helper">
        Não tem conta?
        <RouterLink to="/register">Cadastre-se</RouterLink>
      </p>

      <p v-if="error" class="error">{{ error }}</p>
    </form>
  </AuthLayout>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import AuthLayout from '@/layouts/AuthLayout.vue'

const router = useRouter()
const authStore = useAuthStore()

const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref(null)

async function submit() {
  loading.value = true
  error.value = null
  try {
    await authStore.login({ email: email.value, password: password.value })
    router.push({ name: 'dashboard' })
  } catch (err) {
    console.error(err)
    error.value = 'Email ou senha inválidos.'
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
