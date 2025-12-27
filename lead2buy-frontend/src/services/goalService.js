import api from './api'

export default {
    // metas individuais do usuário logado
    getMyGoals() {
        return api.get('/goals/my')
    },

    // metas individuais de todos os usuários (admin)
    getAllUserGoals() {
        return api.get('/goals/users')
    },

    // metas da empresa
    getCompanyGoals() {
        return api.get('/goals/company')
    },

    // criar meta individual
    createUserGoal(data) {
        return api.post('/goals/user', data)
    },

    // criar meta da empresa
    createCompanyGoal(data) {
        return api.post('/goals/company', data)
    },

    // atualizar meta individual
    updateUserGoal(id, data) {
        return api.put(`/goals/user/${id}`, data)
    },

    // atualizar meta da empresa
    updateCompanyGoal(id, data) {
        return api.put(`/goals/company/${id}`, data)
    },

    // histórico
    getHistory() {
        return api.get('/goals/history')
    },

    // auditoria
    getAudit() {
        return api.get('/goals/audit')
    }
}
