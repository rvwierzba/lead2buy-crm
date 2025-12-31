import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'

export const useGoalsHistoryStore = defineStore('goalsHistoryStore', {
    state: () => ({
        history: [],
        loading: false,
        error: null
    }),

    actions: {
        clearErrors() {
            this.error = null
        },

        setLoading(value) {
            this.loading = value
        },

        async fetchHistory(period) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get('/goals/history', {
                    params: { period }
                })

                this.history = Array.isArray(data) ? data : []
                return this.history
            } catch (err) {
                this.error = 'Erro ao carregar histórico de metas.'
                return []
            } finally {
                this.setLoading(false)
            }
        }
    }
})
