import axios from 'axios'
import { useAuthStore } from '@/stores/authStore'

const apiClient = axios.create({
    baseURL: import.meta.env.VITE_API_URL || '/api',
    timeout: 15000,
    headers: {
        'Content-Type': 'application/json'
    }
})

// 🔥 REQUEST INTERCEPTOR — adiciona token automaticamente
apiClient.interceptors.request.use(
    (config) => {
        const authStore = useAuthStore()

        // Sempre use getToken() — garante consistência
        const token = authStore.getToken()

        if (token) {
            config.headers.Authorization = `Bearer ${token}`
        }

        return config
    },
    (error) => Promise.reject(error)
)

// 🔥 RESPONSE INTERCEPTOR — trata 401 e erros globais
apiClient.interceptors.response.use(
    (response) => response,
    (error) => {
        const authStore = useAuthStore()

        // Token expirado ou inválido
        if (error.response?.status === 401) {
            console.warn('Token inválido ou expirado')
            authStore.logout()
        }

        // Erro de rede (API offline, DNS, timeout, etc.)
        if (!error.response) {
            console.error('Erro de rede ou servidor offline')
        }

        return Promise.reject(error)
    }
)

export default apiClient
