<template>
  <AuthLayout>
    <form @submit.prevent="submit">
      <h2>Recuperar senha</h2>

      <input
        v-model="email"
        class="input"
        type="email"
        placeholder="Seu email"
        required
      />

      <button class="btn" :disabled="loading">
        {{ loading ? 'Enviando...' : 'Enviar link de redefinição' }}
      </button>

      <p v-if="message" class="success">{{ message }}</p>
      <p v-if="error" class="error">{{ error }}</p>
    </form>
  </AuthLayout>
</template>

<script setup>
import { ref, watch } from 'vue'
import apiService from '@/services/apiService'

const email = ref('')
const loading = ref(false)
const message = ref('')
const error = ref('')

// Limpa erro ao digitar
watch(email, () => {
  error.value = ''
  message.value = ''
})

async function submit() {
  loading.value = true
  message.value = ''
  error.value = ''

  try {
    await apiService.forgotPassword({ email: email.value })
    message.value = 'Se o email existir, enviaremos instruções.'
  } catch (err) {
    console.error(err)
    error.value = err.response?.data?.message || 'Erro ao enviar email.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.success { color: green; margin-top: 10px; }
.error { color: red; margin-top: 10px; }
</style>
