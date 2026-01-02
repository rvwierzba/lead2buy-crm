import apiClient from '../http'

export const authApi = {
    register(userData) {
        return apiClient.post('/auth/register', userData)
    },

    login(credentials) {
        return apiClient.post('/auth/login', credentials)
    },

    me() {
        return apiClient.get('/auth/me')
    },

    forgotPassword(data) {
        return apiClient.post('/auth/forgot-password', data)
    },

    resetPassword(data) {
        return apiClient.post('/auth/reset-password', data)
    }
}
