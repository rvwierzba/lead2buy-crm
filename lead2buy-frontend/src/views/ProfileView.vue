<template>
  <div class="profile-container">
    <h1>Meu Perfil</h1>

    <section class="card">
      <h2>Dados da Conta</h2>

      <div class="form-group">
        <label>Email atual</label>
        <input v-model="email" type="email" />
      </div>

      <button @click="updateEmail" class="btn-primary">
        Atualizar Email
      </button>
    </section>

    <section class="card">
      <h2>Alterar Senha</h2>

      <div class="form-group">
        <label>Senha atual</label>
        <input v-model="currentPassword" type="password" />
      </div>

      <div class="form-group">
        <label>Nova senha</label>
        <input v-model="newPassword" type="password" />
      </div>

      <button @click="updatePassword" class="btn-primary">
        Atualizar Senha
      </button>
    </section>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import api from '@/services/apiService'
import { useAuthStore } from '@/stores/authStore'

const auth = useAuthStore()

const email = ref(auth.user.email)
const currentPassword = ref('')
const newPassword = ref('')

async function updateEmail() {
  await api.put('/users/update-email', {
    email: email.value
  })

  auth.user.email = email.value
  alert('Email atualizado com sucesso')
}

async function updatePassword() {
  await api.put('/users/update-password', {
    currentPassword: currentPassword.value,
    newPassword: newPassword.value
  })

  currentPassword.value = ''
  newPassword.value = ''
  alert('Senha atualizada com sucesso')
}
</script>

<style scoped>
.profile-container {
  max-width: 600px;
  margin: 0 auto;
  padding: 20px;
}

.card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 30px;
  box-shadow: 0 2px 6px rgba(0,0,0,0.1);
}

.form-group {
  margin-bottom: 15px;
}

.btn-primary {
  background: #3b82f6;
  color: white;
  padding: 10px 16px;
  border-radius: 6px;
  border: none;
  cursor: pointer;
}
</style>
