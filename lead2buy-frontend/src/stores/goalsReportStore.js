// src/stores/goalsReportStore.js
import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'

export const useGoalsReportStore = defineStore('goalsReportStore', {
    state: () => ({
        loading: false,
        error: null,

        report: {
            leads: { meta: 0, real: 0 },
            opportunities: { meta: 0, real: 0 },
            converted: { meta: 0, real: 0 },
            revenue: { meta: 0, real: 0 }
        }
    }),

    actions: {
        async fetchReport(period, userId = null) {
            this.loading = true
            this.error = null

            try {
                const { data } = await apiClient.get('/goals/report', {
                    params: { period, userId }
                })

                // Normalização dos dados
                this.report = {
                    leads: {
                        meta: data.leadsMeta ?? 0,
                        real: data.leadsReal ?? 0
                    },
                    opportunities: {
                        meta: data.opportunitiesMeta ?? 0,
                        real: data.opportunitiesReal ?? 0
                    },
                    converted: {
                        meta: data.convertedMeta ?? 0,
                        real: data.convertedReal ?? 0
                    },
                    revenue: {
                        meta: data.revenueMeta ?? 0,
                        real: data.revenueReal ?? 0
                    }
                }

                return this.report

            } catch (err) {
                this.error = 'Erro ao carregar relatório de metas.'
                return null

            } finally {
                this.loading = false
            }
        }
    }
})
