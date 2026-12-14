<template>
  <AuthLayout>
    <form @submit.prevent="submit">
      <div class="form">
        <input v-model="email" class="input" type="email" placeholder="Email" required />

        <input v-model="password" class="input" type="password" placeholder="Senha" required />
      </div>

      <button class="btn" type="submit" :disabled="loading">
        {{ loading ? 'Entrando...' : 'Entrar' }}
      </button>

      <p class="helper">
        Não tem conta?
        <RouterLink to="/register">Cadastre-se</RouterLink>
      </p>

      <p class="helper">
        <RouterLink to="/forgot-password">Esqueci minha senha</RouterLink>
      </p>

      <p v-if="error" class="error">{{ error }}</p>

      <div class="demo-box">
        <span class="demo-title">Acesso rápido (Demo)</span>
        <div class="demo-actions">
          <button type="button" class="demo-btn" @click="fillDemo('admin@lead2buy.com', 'Admin@123')">
            Admin Demo
          </button>
          <button type="button" class="demo-btn" @click="fillDemo('carlos@lead2buy.com', 'User@123')">
            Vendedor Demo
          </button>
        </div>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import AuthLayout from '@/layouts/AuthLayout.vue'

const router = useRouter()
const authStore = useAuthStore()

const email = ref('')
const password = ref('')
const error = ref(null)

// Usa o loading real do authStore
const loading = computed(() => authStore.loading)

watch([email, password], () => {
  error.value = null
})

function fillDemo(demoEmail, demoPassword) {
  email.value = demoEmail
  password.value = demoPassword
}

async function submit() {
  error.value = null

  try {
    await authStore.login({
      email: email.value,
      password: password.value,
    })

    router.push({ name: 'dashboard' })
  } catch (err) {
    console.error(err)
    error.value = err.response?.data?.message || 'Email ou senha inválidos.'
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

.demo-box {
  margin-top: 1.25rem;
  padding-top: 1rem;
  border-top: 1px solid var(--ui-border);
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.demo-title {
  font-size: 0.8rem;
  color: var(--text-color-muted);
  text-align: center;
}

.demo-actions {
  display: flex;
  gap: 0.5rem;
}

.demo-btn {
  flex: 1;
  background: transparent;
  color: var(--text-color);
  border: 1px solid var(--ui-border);
  padding: 0.45rem 0.5rem;
  border-radius: 6px;
  font-size: 0.8rem;
  cursor: pointer;
}

.demo-btn:hover {
  border-color: var(--primary-color);
  color: var(--primary-color);
}
</style>
