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

    // ✅ LEADS (substitui Contacts)
    {
      path: '/leads',
      name: 'leads',
      component: () => import('../views/LeadsView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/leads/:id',
      name: 'lead-detail',
      component: () => import('../views/LeadDetailView.vue'),
      meta: { requiresAuth: true }
    },

    // ✅ AUTH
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

    // ✅ FUNIL
    {
      path: '/funil',
      name: 'funil',
      component: () => import('../views/FunilView.vue'),
      meta: { requiresAuth: true }
    },

    // ✅ NETWORK
    {
      path: '/network',
      name: 'network',
      component: () => import('../views/NetworkView.vue'),
      meta: { requiresAuth: true }
    },

    // ✅ RELATÓRIOS
    {
      path: '/relatorios',
      name: 'reports',
      component: () => import('../views/ReportsView.vue'),
      meta: { requiresAuth: true }
    },

    // ✅ ÁREA ADMINISTRATIVA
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

// ✅ Guard DEFINITIVO
router.beforeEach(async (to, from, next) => {
  const authStore = useAuthStore()

  // ✅ SEMPRE restaurar sessão ao iniciar
  await authStore.checkAuth()

  const isAuthenticated = authStore.isAuthenticated
  const isAdmin = authStore.isAdmin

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
