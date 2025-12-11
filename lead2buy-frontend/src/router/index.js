import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'dashboard',
      component: () => import('../views/DashboardView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/contacts',
      name: 'contacts',
      component: () => import('../views/ContactsView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('../views/LoginView.vue')
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('../views/RegisterView.vue')
    },
    {
      path: '/contact/:id',
      name: 'contact-detail',
      component: () => import('../views/ContactDetailView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/funil',
      name: 'funil',
      component: () => import('../views/FunilView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/network',
      name: 'network',
      component: () => import('../views/NetworkView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/relatorios',
      name: 'reports',
      component: () => import('../views/ReportsView.vue'),
      meta: { requiresAuth: true }
    },

    // ✅ Área Administrativa
    {
      path: '/admin',
      component: () => import('../views/AdminLayout.vue'),
      meta: { requiresAuth: true, requiresAdmin: true },
      children: [
        {
          path: 'users',
          name: 'admin-users',
          component: () => import('../views/AdminUsersView.vue')
        },
        {
          path: 'create-admin',
          name: 'admin-create-admin',
          component: () => import('../views/AdminCreateAdminView.vue')
        },
        {
          path: 'reports',
          name: 'admin-reports',
          component: () => import('../views/AdminReportsView.vue'),
          children: [
            {
              path: 'users',
              name: 'admin-reports-users',
              component: () => import('../views/AdminReportsUsersView.vue')
            },
            {
              path: 'system',
              name: 'admin-reports-system',
              component: () => import('../views/AdminReportsSystemView.vue')
            },
            {
              path: 'performance',
              name: 'admin-reports-performance',
              component: () => import('../views/AdminReportsPerformanceView.vue')
            }
          ]
        }
      ]
    }
  ]
})

// ✅ Guard de segurança corrigido
router.beforeEach(async (to, from, next) => {
  const authStore = useAuthStore()

  // ✅ Só tenta restaurar sessão se NÃO houver token
  if (!authStore.token?.value) {
    await authStore.checkAuth()
  }

  const isAuthenticated = authStore.isAuthenticated?.value === true
  const isAdmin = authStore.isAdmin?.value === true

  // ✅ Rota exige login
  if (to.meta.requiresAuth && !isAuthenticated) {
    return next({ name: 'login' })
  }

  // ✅ Usuário logado tentando acessar login/register
  if ((to.name === 'login' || to.name === 'register') && isAuthenticated) {
    return next({ name: 'dashboard' })
  }

  // ✅ Rota exige admin
  if (to.meta.requiresAdmin && !isAdmin) {
    return next({ name: 'dashboard' })
  }

  return next()
})

export default router
