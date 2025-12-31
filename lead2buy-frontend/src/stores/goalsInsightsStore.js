import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'

export const useGoalsInsightsStore = defineStore('goalsInsightsStore', {
    state: () => ({
        loading: false,
        error: null,
        lastUpdate: null,
        insights: {
            score: 0,
            summary: '',
            strengths: [],
            weaknesses: [],
            anomalies: [],
            recommendations: [],
            alerts: []
        }
    }),

    actions: {
        async fetchInsights(period, userId = null) {
            this.loading = true
            this.error = null

            try {
                const { data } = await apiClient.get('/goals/insights', {
                    params: { period, userId }
                })

                this.insights = data.insights ?? this.insights
                this.lastUpdate = data.lastUpdate ?? new Date().toISOString()
            } catch (err) {
                this.error = 'Erro ao carregar insights avançados.'
            } finally {
                this.loading = false
            }
        }
    }
})
