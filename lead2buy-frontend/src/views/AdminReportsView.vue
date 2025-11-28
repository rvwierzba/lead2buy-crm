<template>
  <div class="page-container">
    <header class="page-header">
      <h1 class="page-title">Relatórios Administrativos</h1>
      <p class="page-subtitle">Somente administradores podem acessar esta página.</p>
    </header>

    <div v-if="!authStore.isAdmin" class="error-text">
      Você não tem permissão para visualizar esta página.
    </div>

    <div v-else class="card">
      <h3 class="card-header">Relatórios Globais</h3>
      <p class="card-text">Aqui você poderá visualizar relatórios de usuários, sistema e performance geral.</p>

      <ul class="report-list">
        <li><router-link to="/admin/reports/users">👥 Relatório de Usuários</router-link></li>
        <li><router-link to="/admin/reports/system">⚙️ Relatório do Sistema</router-link></li>
        <li><router-link to="/admin/reports/performance">📈 Relatório de Performance Geral</router-link></li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { useAuthStore } from '@/stores/authStore';
const authStore = useAuthStore();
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
.report-list {
  list-style: none;
  padding: 0;
}
.report-list li {
  margin-bottom: 0.5rem;
}
.report-list a {
  color: var(--primary-color);
  text-decoration: none;
  font-weight: 500;
}
.report-list a:hover {
  text-decoration: underline;
}
</style>
