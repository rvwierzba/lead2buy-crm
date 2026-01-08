import { createRouter, createWebHistory } from 'vue-router'

import { publicRoutes } from './routes/public'
import { privateRoutes } from './routes/private'
import { adminRoutes } from './routes/admin'
import { setupRouterGuards } from './guards'

const routes = [
  ...publicRoutes,
  ...privateRoutes,
  ...adminRoutes,
  {
    path: '/:catchAll(.*)',
    name: 'not-found',
    component: () => import('@/views/NotFoundView.vue'),
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
})

setupRouterGuards(router)

export default router
