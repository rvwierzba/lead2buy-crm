import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'

export const useGoalsFunnelStore = defineStore('goalsFunnelStore', {
    state: () => ({
        loading: false,
        error: null,
        funnel: {
            leads: 0,
            opportunities: 0,
            converted: 0,
            revenue: 0
        }
    }),

    actions: {
        async fetchFunnel(period, userId = null) {
            this.loading = true
            this.error = null

            try {
                const { data } = await apiClient.get('/goals/funnel', {
                    params: { period, userId }
                })

                this.funnel = data ?? this.funnel
                return this.funnel

            } catch (err) {
                this.error = 'Erro ao carregar dados do funil.'
                return null
            } finally {
                this.loading = false
            }
        }
    }
})
