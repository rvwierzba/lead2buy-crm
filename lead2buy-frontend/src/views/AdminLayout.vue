<template>
  <div class="page-container">
    <header class="page-header">
      <h1 class="page-title">Área Administrativa</h1>
      <p class="page-subtitle">Gerencie usuários, relatórios e estatísticas avançadas.</p>
    </header>

    <!-- Menu de navegação -->
    <nav class="admin-nav mb-6">
      <ul class="flex gap-4">
        <li>
          <router-link to="/admin/users" class="nav-link" active-class="active-link">
            Usuários
          </router-link>
        </li>

        <li>
          <router-link to="/admin/create-admin" class="nav-link" active-class="active-link">
            Criar Administrador
          </router-link>
        </li>

        <li>
          <router-link to="/admin/reports" class="nav-link" active-class="active-link">
            Relatórios
          </router-link>
        </li>
      </ul>
    </nav>

    <!-- Conteúdo dinâmico -->
    <div class="admin-content">
      <router-view />
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.page-container {
  padding: 2rem;
  background-color: var(--color-background);
  min-height: 100vh;
}
.page-header {
  margin-bottom: 2rem;
}
.page-title {
  font-size: 2rem;
  font-weight: 700;
  color: var(--color-heading);
}
.page-subtitle {
  color: var(--color-text-mute);
  margin-top: 0.25rem;
}
.admin-nav .nav-link {
  padding: 0.5rem 1rem;
  border-radius: 6px;
  color: var(--color-heading);
  text-decoration: none;
}
.admin-nav .active-link {
  background-color: var(--color-background-soft);
  border: 1px solid var(--color-border);
}
.admin-content {
  margin-top: 1rem;
}
</style>
