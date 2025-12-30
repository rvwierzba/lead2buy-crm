import { apiClient } from '@/services/apiService'

export default {
    async getUsers() {
        const { data } = await apiClient.get('/users')
        return data
    },

    async getUserById(id) {
        const { data } = await apiClient.get(`/users/${id}`)
        return data
    },

    async createUser(payload) {
        const { data } = await apiClient.post('/users', payload)
        return data
    },

    async updateUser(id, payload) {
        const { data } = await apiClient.put(`/users/${id}`, payload)
        return data
    },

    async deleteUser(id) {
        const { data } = await apiClient.delete(`/users/${id}`)
        return data
    }
}
