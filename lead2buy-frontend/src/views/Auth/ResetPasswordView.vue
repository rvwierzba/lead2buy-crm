<template>
  <AuthLayout>
    <form @submit.prevent="submit">
      <h2>Redefinir senha</h2>

      <input
        v-model="password"
        class="input"
        type="password"
        placeholder="Nova senha"
        required
      />

      <input
        v-model="confirmPassword"
        class="input"
        type="password"
        placeholder="Confirmar senha"
        required
      />

      <button class="btn" :disabled="loading">
        {{ loading ? 'Redefinindo...' : 'Redefinir senha' }}
      </button>

      <p v-if="message" class="success">{{ message }}</p>
      <p v-if="error" class="error">{{ error }}</p>
    </form>
  </AuthLayout>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import apiService from '@/services/apiService'

const route = useRoute()
const token = route.query.token

const password = ref('')
const confirmPassword = ref('')
const loading = ref(false)
const message = ref('')
const error = ref('')

// Limpa erro ao digitar
watch([password, confirmPassword], () => {
  error.value = ''
  message.value = ''
})

async function submit() {
  message.value = ''
  error.value = ''

  if (!token) {
    error.value = 'Token inválido ou ausente.'
    return
  }

  if (password.value !== confirmPassword.value) {
    error.value = 'As senhas não coincidem.'
    return
  }

  loading.value = true

  try {
    await apiService.resetPassword({
      token,
      newPassword: password.value,
      confirmPassword: confirmPassword.value
    })

    message.value = 'Senha redefinida com sucesso.'
  } catch (err) {
    console.error(err)
    error.value = err.response?.data?.message || 'Erro ao redefinir senha.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.success { color: green; margin-top: 10px; }
.error { color: red; margin-top: 10px; }
</style>
