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

    // 👇 Área Administrativa agrupada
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
              // ⚠️ Ajuste aqui: se o arquivo não existir, crie ou renomeie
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

// Guard de segurança
router.beforeEach(async (to, from, next) => {
  const authStore = useAuthStore()

  // Se não houver token, tenta recuperar sessão
  if (!authStore.token) {
    await authStore.checkAuth()
  }

  const isAuthenticated = authStore.isAuthenticated
  const isAdmin = authStore.isAdmin

  if (to.meta.requiresAuth && !isAuthenticated) {
    next({ name: 'login' })
  } else if ((to.name === 'login' || to.name === 'register') && isAuthenticated) {
    next({ name: 'contacts' })
  } else if (to.meta.requiresAdmin && !isAdmin) {
    next({ name: 'dashboard' })
  } else {
    next()
  }
})

export default router
