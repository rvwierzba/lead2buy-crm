import { useAuthStore } from '@/stores/authStore'

export function setupRouterGuards(router) {
    router.beforeEach((to) => {
        const authStore = useAuthStore()

        const isAuthenticated = authStore.isAuthenticated
        const isAdmin = authStore.isAdmin

        // 1. Rota exige login
        if (to.meta.requiresAuth && !isAuthenticated) {
            return { name: 'login' }
        }

        // 2. Rota só para visitantes (login, register)
        if (to.meta.guestOnly && isAuthenticated) {
            return { name: 'dashboard' }
        }

        // 3. Rota exige admin
        if (to.meta.requiresAdmin && !isAdmin) {
            return { name: 'dashboard' }
        }

        // 4. Permite navegação normal
        return true
    })
}
