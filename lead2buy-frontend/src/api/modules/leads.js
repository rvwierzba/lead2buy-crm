import apiClient from '../http'

export const leadsApi = {
    getLeads(search = '', status = '') {
        return apiClient.get('/leads', { params: { search, status } })
    },
    getLeadById(id) {
        return apiClient.get(`/leads/${id}`)
    },
    createLead(leadData) {
        return apiClient.post('/leads', leadData)
    },
    updateLead(id, leadData) {
        return apiClient.put(`/leads/${id}`, leadData)
    },
    deleteLead(id) {
        return apiClient.delete(`/leads/${id}`)
    },

    exportLeads() {
        return apiClient.get('/leads/export', { responseType: 'blob' })
    },
    importLeads(file) {
        const formData = new FormData()
        formData.append('file', file)
        return apiClient.post('/leads/import', formData, {
            headers: { 'Content-Type': 'multipart/form-data' }
        })
    },
    downloadLeadImportTemplate() {
        return apiClient.get('/leads/import-template', { responseType: 'blob' })
    }
}
