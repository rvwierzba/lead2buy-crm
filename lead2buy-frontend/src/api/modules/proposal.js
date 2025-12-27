import api from '@/services/apiService'

export const proposalApi = {
    list() {
        return api.get('/proposals')
    },

    getById(id) {
        return api.get(`/proposals/${id}`)
    },

    create(payload) {
        return api.post('/proposals', payload)
    },

    update(id, payload) {
        return api.put(`/proposals/${id}`, payload)
    },

    delete(id) {
        return api.delete(`/proposals/${id}`)
    }
}
