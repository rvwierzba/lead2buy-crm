<template>
  <aside class="sidebar">
    <nav class="sidebar-nav">
      <!-- ========================= -->
      <!-- GRUPO: OPERAÇÃO -->
      <!-- ========================= -->
      <div class="group-title">Operação</div>

      <RouterLink to="/" class="link" active-class="link-active">Dashboard</RouterLink>
      <RouterLink to="/leads" class="link" active-class="link-active">Leads</RouterLink>
      <RouterLink to="/funil" class="link" active-class="link-active">Funil</RouterLink>
      <RouterLink to="/pipeline" class="link" active-class="link-active">Pipeline</RouterLink>
      <RouterLink to="/agenda" class="link" active-class="link-active">Agenda</RouterLink>
      <RouterLink to="/network" class="link" active-class="link-active">Network</RouterLink>
      <RouterLink to="/relatorios" class="link" active-class="link-active">Relatórios</RouterLink>

      <!-- ========================= -->
      <!-- GRUPO: METAS & PERFORMANCE -->
      <!-- ========================= -->
      <div class="group-title">Metas & Performance</div>

      <!-- Apenas ADMIN vê essas rotas -->
      <template v-if="isAdmin">
        <RouterLink to="/admin/goals" class="link" active-class="link-active"> Metas </RouterLink>

        <RouterLink to="/admin/goals/report" class="link" active-class="link-active">
          Relatório de Metas
        </RouterLink>

        <RouterLink to="/admin/goals/origin" class="link" active-class="link-active">
          Origens
        </RouterLink>

        <RouterLink to="/admin/goals/ranking" class="link" active-class="link-active">
          Ranking
        </RouterLink>

        <RouterLink to="/admin/goals/funnel" class="link" active-class="link-active">
          Funil de Metas
        </RouterLink>

        <RouterLink to="/admin/goals/insights" class="link" active-class="link-active">
          Insights de Metas
        </RouterLink>

        <RouterLink to="/admin/insights/ia" class="link" active-class="link-active">
          Insights IA
        </RouterLink>
      </template>

      <!-- ========================= -->
      <!-- GRUPO: ADMINISTRAÇÃO -->
      <!-- ========================= -->
      <template v-if="isAdmin">
        <div class="group-title">Administração</div>

        <RouterLink to="/admin" class="link" active-class="link-active"> Painel </RouterLink>

        <RouterLink to="/admin/users" class="link" active-class="link-active">
          Usuários
        </RouterLink>

        <RouterLink to="/admin/create-admin" class="link" active-class="link-active">
          Criar Admin
        </RouterLink>

        <RouterLink to="/configuracoes-empresa" class="link" active-class="link-active">
          Empresa
        </RouterLink>
      </template>

      <div class="group-title">Conta</div>
      <RouterLink to="/profile" class="link" active-class="link-active">Meu Perfil</RouterLink>
    </nav>
  </aside>
</template>

<script setup>
import { useAuthStore } from '@/stores/authStore'

const auth = useAuthStore()
const isAdmin = auth.isAdmin
</script>

<style scoped>
.sidebar {
  width: 220px;
  background-color: var(--ui-bg);
  border-right: 1px solid var(--ui-border);
  padding: 1rem 0.75rem;
  box-sizing: border-box;
}

.sidebar-nav {
  display: flex;
  flex-direction: column;
  gap: 0.35rem;
}

/* TÍTULO DE GRUPO */
.group-title {
  margin: 0.75rem 0 0.25rem;
  padding-left: 0.25rem;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  color: var(--text-color-muted);
  opacity: 0.8;
}

.link {
  padding: 0.45rem 0.6rem;
  border-radius: 6px;
  color: var(--text-color);
  text-decoration: none;
  font-size: 0.9rem;
  transition: 0.2s ease;
}

.link:hover {
  background-color: rgba(0, 0, 0, 0.04);
}

html.dark .link:hover {
  background-color: rgba(255, 255, 255, 0.06);
}

.link-active {
  background-color: var(--primary-color);
  color: #fff;
}
</style>
