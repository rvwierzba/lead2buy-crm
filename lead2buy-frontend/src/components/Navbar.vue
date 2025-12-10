<template>
  <nav class="navbar">
    <div class="navbar-container">
      <router-link to="/dashboard" class="navbar-logo">
        <img src="@/assets/l2b_logo.png" alt="Lead2Buy Logo" class="logo-img" />
      </router-link>

      <ul class="nav-menu">
        <li class="nav-item">
          <router-link to="/dashboard" class="nav-link" exact-active-class="active">
            <!-- Font Awesome local (Free v7) -->
            <i class="fas fa-tachometer-alt" aria-hidden="true"></i>
            <span>Dashboard</span>
          </router-link>
        </li>
        <li class="nav-item">
          <router-link to="/contacts" class="nav-link" exact-active-class="active">
            <i class="fas fa-users" aria-hidden="true"></i>
            <span>Contatos</span>
          </router-link>
        </li>
        <li class="nav-item">
          <router-link to="/funil" class="nav-link" exact-active-class="active">
            <i class="fas fa-filter" aria-hidden="true"></i>
            <span>Funil</span>
          </router-link>
        </li>
        <li class="nav-item">
          <router-link to="/network" class="nav-link" exact-active-class="active">
            <i class="fas fa-network-wired" aria-hidden="true"></i>
            <span>Network</span>
          </router-link>
        </li>

        <!-- Links extras só para Admin -->
        <li v-if="authStore.isAdmin" class="nav-item">
          <router-link to="/admin/users" class="nav-link admin-link" exact-active-class="active">
            <i class="fas fa-user-shield" aria-hidden="true"></i>
            <span>Gerenciar Usuários</span>
          </router-link>
        </li>
        <li v-if="authStore.isAdmin" class="nav-item">
          <router-link to="/admin/reports" class="nav-link admin-link" exact-active-class="active">
            <i class="fas fa-chart-line" aria-hidden="true"></i>
            <span>Relatórios Admin</span>
          </router-link>
        </li>
      </ul>

      <div class="user-actions">
        <basic-toggle-switch
          v-model="isDark"
          class="theme-toggle"
          aria-label="Alternar tema"
        >
          <i :class="isDark ? 'fas fa-moon' : 'fas fa-sun'" aria-hidden="true"></i>
        </basic-toggle-switch>

        <div class="user-profile">
          <i class="fas fa-user-circle" aria-hidden="true"></i>
          <button @click="logout" class="logout-button">
            Sair
          </button>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/authStore';
import { useTheme } from '@/composables/useTheme';
import BasicToggleSwitch from './toggle-switch.vue';

// Font Awesome está sendo importado globalmente em main.ts/main.js:
// import "@/assets/fontawesome/all.min.css";

const { isDark } = useTheme();
const authStore = useAuthStore();
const router = useRouter();

const logout = () => {
  authStore.logout();
  router.push('/login');
};
</script>

<style scoped>
.navbar {
  background-color: var(--color-background);
  border-bottom: 1px solid var(--color-border);
  padding: 0 2rem;
  height: 60px;
  display: flex;
  align-items: center;
  position: sticky;
  top: 0;
  z-index: 999;
}
.navbar-container {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}
.navbar-logo {
  display: flex;
  align-items: center;
  padding: 5px 0;
}
.logo-img {
  height: 40px;
  width: auto;
}
.nav-menu {
  display: flex;
  list-style: none;
  margin: 0;
  padding: 0;
  gap: 0.5rem;
}
.nav-item {
  display: flex;
}
.nav-link {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1rem;
  border-radius: 6px;
  color: var(--color-text-light);
  text-decoration: none;
  font-weight: 500;
  transition: background-color 0.2s ease, color 0.2s ease;
}
.nav-link:hover {
  background-color: var(--color-background-soft);
  color: var(--color-text);
}
.nav-link.active {
  color: var(--color-heading);
  font-weight: 700;
  background-color: var(--color-background-mute);
}

/* Destaque para links de Admin */
.admin-link {
  color: var(--primary-color);
  font-weight: 600;
}
.admin-link:hover {
  background-color: var(--color-background-soft);
  color: var(--primary-color);
}

.user-actions {
  display: flex;
  align-items: center;
  gap: 1.5rem;
}
.user-profile {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}
.user-profile i {
  font-size: 1.5rem;
  color: var(--color-text-light);
}
.logout-button {
  background: none;
  border: none;
  color: var(--color-text);
  cursor: pointer;
  font-weight: 500;
}
</style>
