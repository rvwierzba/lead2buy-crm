import api from '@/services/apiService'

export const notificationApi = {
    list() {
        return api.get('/notifications')
    },

    markAsRead(id) {
        return api.post(`/notifications/${id}/read`)
    },

    delete(id) {
        return api.delete(`/notifications/${id}`)
    }
}
