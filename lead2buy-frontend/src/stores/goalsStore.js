import { defineStore } from 'pinia'
import { apiClient } from '@/services/apiService'


export const useGoalsStore = defineStore('goalsStore', {
    state: () => ({
        userGoal: null,
        teamGoal: null,

        userGoalsList: [],
        teamGoalsList: [],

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

        // ============================================================
        // GET — META INDIVIDUAL POR USUÁRIO + PERÍODO
        // ============================================================
        async fetchUserGoal(userId, period) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get(`/goals/user/${userId}`, {
                    params: { period }
                })

                this.userGoal = data ?? null
            } catch (err) {
                this.error = 'Erro ao carregar meta individual.'
            } finally {
                this.setLoading(false)
            }
        },


        // ============================================================
        // GET — META DO TIME POR PERÍODO
        // ============================================================
        async fetchTeamGoal(period) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get('/goals/team', {
                    params: { period }
                })

                this.teamGoal = data ?? null
            } catch (err) {
                this.error = 'Erro ao carregar meta do time.'
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // LISTAR METAS INDIVIDUAIS
        // ============================================================
        async listUserGoals(period) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get('/goals/user/list', {
                    params: { period }
                })

                this.userGoalsList = Array.isArray(data) ? data : []
                return this.userGoalsList
            } catch (err) {
                this.error = 'Erro ao listar metas individuais.'
                return []
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // LISTAR METAS DO TIME
        // ============================================================
        async listTeamGoals(period) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get('/goals/team/list', {
                    params: { period }
                })

                this.teamGoalsList = Array.isArray(data) ? data : []
                return this.teamGoalsList
            } catch (err) {
                this.error = 'Erro ao listar metas do time.'
                return []
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // GET — META POR ID
        // ============================================================
        async getGoalById(id) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.get(`/goals/${id}`)
                return data ?? null
            } catch (err) {
                this.error = 'Erro ao buscar meta.'
                return null
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // POST — CRIAR META
        // ============================================================
        async saveGoal(payload) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.post('/goals/save', payload)
                return data ?? null
            } catch (err) {
                this.error = 'Erro ao salvar meta.'
                return null
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // PUT — ATUALIZAR META POR ID
        // ============================================================
        async updateGoal(id, payload) {
            this.setLoading(true)
            this.clearErrors()

            try {
                const { data } = await apiClient.put(`/goals/${id}`, payload)
                return data ?? null
            } catch (err) {
                this.error = 'Erro ao atualizar meta.'
                return null
            } finally {
                this.setLoading(false)
            }
        },

        // ============================================================
        // DELETE — EXCLUIR META POR ID
        // ============================================================
        async deleteGoal(id) {
            this.setLoading(true)
            this.clearErrors()

            try {
                await apiClient.delete(`/goals/${id}`)
                return true
            } catch (err) {
                this.error = 'Erro ao excluir meta.'
                return false
            } finally {
                this.setLoading(false)
            }
        }
    }
})
