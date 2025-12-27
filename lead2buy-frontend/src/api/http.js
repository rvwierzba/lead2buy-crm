import axios from 'axios'
import { useAuthStore } from '@/stores/authStore'

const apiClient = axios.create({
    baseURL: import.meta.env.VITE_API_URL || '/api',
    timeout: 15000,
    headers: {
        'Content-Type': 'application/json'
    }
})

apiClient.interceptors.request.use(
    (config) => {
        const authStore = useAuthStore()
        const token = authStore.getToken?.() || authStore.token

        if (token) {
            config.headers.Authorization = `Bearer ${token}`
        }

        return config
    },
    (error) => Promise.reject(error)
)

apiClient.interceptors.response.use(
    (response) => response,
    (error) => {
        const authStore = useAuthStore()

        if (error.response?.status === 401) {
            console.warn('Token inválido ou expirado')
            authStore.logout()
        }

        if (!error.response) {
            console.error('Erro de rede ou servidor offline')
        }

        return Promise.reject(error)
    }
)

export default apiClient
