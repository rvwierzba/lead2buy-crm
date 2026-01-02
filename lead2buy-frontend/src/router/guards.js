import { useAuthStore } from '@/stores/authStore'

export function setupRouterGuards(router) {
    router.beforeEach((to) => {
        const authStore = useAuthStore()

        const isAuthenticated = authStore.isAuthenticated
        const isAdmin = authStore.isAdmin

        // 1. Rotas que exigem autenticação
        if (to.meta.requiresAuth && !isAuthenticated) {
            return { name: 'login' }
        }

        // 2. Rotas exclusivas para visitantes (login, register, forgot/reset password)
        if (to.meta.guestOnly && isAuthenticated) {
            return { name: 'dashboard' }
        }

        // 3. Rotas que exigem permissão de administrador
        if (to.meta.requiresAdmin && !isAdmin) {
            return { name: 'dashboard' }
        }

        // 4. Permite navegação normal
        return true
    })
}
