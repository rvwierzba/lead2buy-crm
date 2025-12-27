import { defineStore } from 'pinia'
import userService from '@/services/userService'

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
            await userService.create(payload)
            await this.loadUsers()
        },

        async updateUser(id, payload) {
            await userService.update(id, payload)
            await this.loadUsers()
        }
    }
})
