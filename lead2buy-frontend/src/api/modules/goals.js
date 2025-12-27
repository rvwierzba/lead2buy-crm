import api from '@/services/apiService'

export const goalsApi = {
    getUserGoal(userId, period) {
        return api.get(`/goals/user/${userId}`, {
            params: { period }
        })
    },

    getTeamGoal(period) {
        return api.get('/goals/team', {
            params: { period }
        })
    },

    saveGoal(payload) {
        return api.post('/goals/save', payload)
    }
}
