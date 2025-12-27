import apiClient from '../http'

export const preferencesApi = {
    getUserPreferences(userId) {
        return apiClient.get(`/userpreferences/${userId}`)
    },
    saveUserPreferences(preferences) {
        return apiClient.post('/userpreferences', preferences)
    }
}
