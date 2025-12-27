import apiClient from '../http'

export const networkApi = {
    getNetworkContacts() {
        return apiClient.get('/network')
    },
    createNetworkContact(contactData) {
        return apiClient.post('/network', contactData)
    },
    updateNetworkContact(id, contactData) {
        return apiClient.put(`/network/${id}`, contactData)
    },
    deleteNetworkContact(id) {
        return apiClient.delete(`/network/${id}`)
    }
}
