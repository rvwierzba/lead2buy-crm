import { defineStore } from 'pinia'
import axios from '@/services/axios'

export const useGoalsOriginStore = defineStore('goalsOriginStore', {
    state: () => ({
        loading: false,
        error: null,
        origins: [] // lista de origens com métricas
    }),

    actions: {
        async fetchOrigins(period, userId = null) {
            this.loading = true
            this.error = null

            try {
                const { data } = await axios.get('/goals/origin-performance', {
                    params: { period, userId }
                })

                this.origins = data ?? []
                return this.origins

            } catch (err) {
                this.error = 'Erro ao carregar performance por origem.'
                return []
            } finally {
                this.loading = false
            }
        }
    }
})
