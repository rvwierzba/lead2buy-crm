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

  // Se não houver token, tenta recuperar sessão
  if (!authStore.token) {
    await authStore.checkAuth()
  }

  const isAuthenticated = authStore.isAuthenticated
  const isAdmin = authStore.isAdmin

  if (to.meta.requiresAuth && !isAuthenticated) {
    // rota protegida sem login → vai para login
    next({ name: 'login' })
  } else if ((to.name === 'login' || to.name === 'register') && isAuthenticated) {
    // já logado → não deixa ir para login/register
    next({ name: 'dashboard' }) // ✅ melhor mandar para dashboard
  } else if (to.meta.requiresAdmin && !isAdmin) {
    // rota admin sem permissão → volta para dashboard
    next({ name: 'dashboard' })
  } else {
    next()
  }
})

export default router
