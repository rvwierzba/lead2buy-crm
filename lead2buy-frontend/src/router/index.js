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
      name: 'Reports',
      component: () => import('@/views/ReportsView.vue'),
      meta: { requiresAuth: true }
    },

    // 👇 Rotas exclusivas para Admin
    {
      path: '/admin/users',
      name: 'admin-users',
      component: () => import('../views/AdminUsersView.vue'),
      meta: { requiresAuth: true, requiresAdmin: true }
    },
    {
      path: '/admin/reports',
      name: 'admin-reports',
      component: () => import('../views/AdminReportsView.vue'),
      meta: { requiresAuth: true, requiresAdmin: true }
    }
  ]
})

// Guard de segurança
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()

  if (!authStore.token) {
    authStore.checkAuth()
  }

  const isAuthenticated = authStore.isAuthenticated
  const isAdmin = authStore.isAdmin

  if (to.meta.requiresAuth && !isAuthenticated) {
    next({ name: 'login' })
  }
  else if ((to.name === 'login' || to.name === 'register') && isAuthenticated) {
    next({ name: 'contacts' })
  }
  else if (to.meta.requiresAdmin && !isAdmin) {
    // Se não for admin, redireciona para dashboard
    next({ name: 'dashboard' })
  }
  else {
    next()
  }
})

export default router
