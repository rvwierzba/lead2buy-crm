import { createRouter, createWebHistory } from 'vue-router'

import { publicRoutes } from './routes/public'
import { privateRoutes } from './routes/private'
import { adminRoutes } from './routes/admin'
import { setupRouterGuards } from './guards'

// 🔥 Adiciona a rota da auditoria dentro do adminRoutes
adminRoutes.push({
  path: '/admin/goals/audit',
  name: 'GoalsAudit',
  component: () => import('@/views/Goals/GoalsAuditView.vue'),
  meta: { requiresAuth: true, role: 'Admin' }
})

const routes = [
  ...publicRoutes,
  ...privateRoutes,
  ...adminRoutes,
  {
    path: '/:catchAll(.*)',
    name: 'not-found',
    component: () => import('@/views/NotFoundView.vue')
  }
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes
})

setupRouterGuards(router)

export default router
