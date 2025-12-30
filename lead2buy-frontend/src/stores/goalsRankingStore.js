import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'

export const useGoalsRankingStore = defineStore('goalsRankingStore', {
    state: () => ({
        loading: false,
        error: null,
        ranking: [] // lista de responsáveis com métricas
    }),

    actions: {
        async fetchRanking(period) {
            this.loading = true
            this.error = null

            try {
                const { data } = await apiClient.get('/goals/ranking', {
                    params: { period }
                })

                this.ranking = data ?? []
                return this.ranking

            } catch (err) {
                this.error = 'Erro ao carregar ranking de responsáveis.'
                return []
            } finally {
                this.loading = false
            }
        }
    }
})
