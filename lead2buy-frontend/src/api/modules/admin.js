import apiClient from '../http'

export const adminApi = {
    getAdminReports() {
        return apiClient.get('/reports/admin')
    },
    getTeamPerformance(team) {
        return apiClient.get(`/reports/team-performance`, {
            params: { team }
        })
    },
    getCampaignPerformance() {
        return apiClient.get('/reports/campaign-performance')
    },
    getConversionIndicators() {
        return apiClient.get('/reports/conversion-indicators')
    },

    getUsers() {
        return apiClient.get('/user')
    },
    deleteUser(id) {
        return apiClient.delete(`/user/${id}`)
    },
    createAdmin(data) {
        return apiClient.post('/user/create-admin', data)
    }
}
