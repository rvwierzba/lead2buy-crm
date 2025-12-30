import { apiClient } from '@/services/apiService'

export default {
    getCompany() {
        return apiClient.get('/company')
    },

    updateCompany(data) {
        return apiClient.put('/company', data)
    }
}
