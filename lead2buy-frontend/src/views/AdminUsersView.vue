<template>
  <div class="page-container">
    <header class="page-header">
      <h1 class="page-title">Gerenciar Usuários</h1>
      <p class="page-subtitle">Somente administradores podem acessar esta página.</p>
    </header>

    <div v-if="!authStore.isAdmin" class="error-text">
      Você não tem permissão para visualizar esta página.
    </div>

    <div v-else class="card">
      <h3 class="card-header">Lista de Usuários</h3>
      <p class="card-text">Aqui você poderá visualizar e gerenciar usuários do sistema.</p>

      <ul class="user-list">
        <li v-for="user in users" :key="user.id">
          <span>{{ user.name }} ({{ user.email }})</span>
          <button @click="deleteUser(user.id)" class="btn-danger">Excluir</button>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useAuthStore } from '@/stores/authStore';
import apiService from '@/services/apiService';
import { useToast } from 'vue-toastification';

const authStore = useAuthStore();
const toast = useToast();

const users = ref([]);

const fetchUsers = async () => {
  if (!authStore.isAdmin) return;
  try {
    // TODO: criar endpoint no backend: /api/admin/users
    const res = await apiService.getAdminUsers();
    users.value = res.data;
  } catch {
    toast.error('Erro ao carregar usuários.');
  }
};

const deleteUser = async (id) => {
  try {
    // TODO: criar endpoint no backend: /api/admin/users/:id
    await apiService.deleteAdminUser(id);
    users.value = users.value.filter(u => u.id !== id);
    toast.success('Usuário excluído com sucesso.');
  } catch {
    toast.error('Erro ao excluir usuário.');
  }
};

onMounted(fetchUsers);
</script>

<style scoped>
.page-container {
  padding: 2rem;
  background-color: var(--color-background);
  min-height: 100vh;
}
.page-title {
  font-size: 2rem;
  font-weight: 700;
  color: var(--color-heading);
}
.page-subtitle {
  color: var(--color-text-mute);
  margin-bottom: 1rem;
}
.error-text {
  color: #ef4444;
  font-weight: bold;
}
.card {
  background-color: var(--color-background-soft);
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 1.5rem;
}
.card-header {
  font-size: 1.25rem;
  font-weight: 600;
  margin-bottom: 1rem;
}
.user-list {
  list-style: none;
  padding: 0;
}
.user-list li {
  display: flex;
  justify-content: space-between;
  padding: 0.5rem 0;
}
.btn-danger {
  background-color: #ef4444;
  color: white;
  border: none;
  padding: 6px 12px;
  border-radius: 6px;
  cursor: pointer;
}
.btn-danger:hover {
  background-color: #dc2626;
}
</style>
