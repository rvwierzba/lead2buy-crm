import apiClient from '../http'

export const authApi = {
    register(userData) {
        return apiClient.post('/auth/register', userData)
    },
    login(credentials) {
        return apiClient.post('/auth/login', credentials)
    }
}
