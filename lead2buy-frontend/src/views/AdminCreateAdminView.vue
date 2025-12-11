<template>
  <div class="page-container">
    <header class="page-header">
      <h1 class="page-title">Criar Administrador</h1>
      <p class="page-subtitle">Cadastre um novo administrador do sistema.</p>
    </header>

    <div v-if="!authStore.isAdmin" class="error-text">
      Você não tem permissão para visualizar esta página.
    </div>

    <div v-else class="card">
      <form @submit.prevent="submitForm">
        <div class="form-group">
          <label>Nome</label>
          <input v-model="form.name" type="text" required />
        </div>

        <div class="form-group">
          <label>E-mail</label>
          <input v-model="form.email" type="email" required />
        </div>

        <div class="form-group">
          <label>Senha</label>
          <input v-model="form.password" type="password" required minlength="6" />
        </div>

        <div class="form-group">
          <label>Confirmar Senha</label>
          <input v-model="form.confirmPassword" type="password" required minlength="6" />
        </div>

        <button class="btn-primary" type="submit">Criar Administrador</button>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useAuthStore } from '@/stores/authStore';
import apiService from '@/services/apiService';
import { useToast } from 'vue-toastification';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const toast = useToast();
const router = useRouter();

const form = ref({
  name: '',
  email: '',
  password: '',
  confirmPassword: ''
});

const submitForm = async () => {
  try {
    await apiService.createAdmin(form.value);
    toast.success('Administrador criado com sucesso!');
    router.push('/admin/users');
  } catch (err) {
    toast.error(err.response?.data?.message || 'Erro ao criar administrador.');
  }
};
</script>

<style scoped>
.page-container {
  padding: 2rem;
}
.card {
  background-color: var(--color-background-soft);
  padding: 1.5rem;
  border-radius: 12px;
  border: 1px solid var(--color-border);
}
.form-group {
  margin-bottom: 1rem;
}
input {
  width: 100%;
  padding: 8px;
  border-radius: 6px;
  border: 1px solid var(--color-border);
}
.btn-primary {
  background-color: #3A378A;
  color: white;
  padding: 10px 16px;
  border: none;
  border-radius: 6px;
  cursor: pointer;
}
.btn-primary:hover {
  background-color: #2f2c6e;
}
.error-text {
  color: #ef4444;
  font-weight: bold;
}
</style>
