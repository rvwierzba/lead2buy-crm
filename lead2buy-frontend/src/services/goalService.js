import { apiClient } from '@/services/apiService'

export default {
    // metas individuais do usuário logado
    getMyGoals() {
        return apiClient.get('/goals/my')
    },

    // metas individuais de todos os usuários (admin)
    getAllUserGoals() {
        return apiClient.get('/goals/users')
    },

    // metas da empresa
    getCompanyGoals() {
        return apiClient.get('/goals/company')
    },

    // criar meta individual
    createUserGoal(data) {
        return apiClient.post('/goals/user', data)
    },

    // criar meta da empresa
    createCompanyGoal(data) {
        return apiClient.post('/goals/company', data)
    },

    // atualizar meta individual
    updateUserGoal(id, data) {
        return apiClient.put(`/goals/user/${id}`, data)
    },

    // atualizar meta da empresa
    updateCompanyGoal(id, data) {
        return apiClient.put(`/goals/company/${id}`, data)
    },

    // histórico
    getHistory() {
        return apiClient.get('/goals/history')
    },

    // auditoria
    getAudit() {
        return apiClient.get('/goals/audit')
    }
}
