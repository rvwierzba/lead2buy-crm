import { useAuthStore } from '@/stores/authStore'

export function setupRouterGuards(router) {
    router.beforeEach((to) => {
        const authStore = useAuthStore()

        const isAuthenticated = authStore.isAuthenticated
        const isAdmin = authStore.isAdmin

        // Rota exige login
        if (to.meta.requiresAuth && !isAuthenticated) {
            return { name: 'login' }
        }

        // Rotas só para visitante (login, register)
        if (to.meta.guestOnly && isAuthenticated) {
            return { name: 'dashboard' }
        }

        // Rota exige admin
        if (to.meta.requiresAdmin && !isAdmin) {
            return { name: 'dashboard' }
        }
    })
}
