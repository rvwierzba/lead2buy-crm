import { defineStore } from 'pinia'
import userService from '@/services/userService'
import { useAuthStore } from '@/stores/authStore'

export const useUserStore = defineStore('users', {
    state: () => ({
        users: [],
        loading: false
    }),

    actions: {
        async loadUsers() {
            this.loading = true
            try {
                const { data } = await userService.getAll()
                this.users = data
            } finally {
                this.loading = false
            }
        },

        async createUser(payload) {
            const auth = useAuthStore()

            // Monta o payload correto para o backend
            const body = {
                fullName: payload.fullName,
                email: payload.email,
                password: payload.password,
                confirmPassword: payload.confirmPassword,
                companyName: auth.user.companyName, // empresa do admin logado
                isAdmin: payload.isAdmin === true
            }

            // Decide qual endpoint chamar
            if (body.isAdmin) {
                await userService.createAdmin(body) // chama /auth/register-admin
            } else {
                await userService.createUser(body) // chama /auth/register
            }

            await this.loadUsers()
        },

        async updateUser(id, payload) {
            await userService.update(id, payload)
            await this.loadUsers()
        }
    }
})
