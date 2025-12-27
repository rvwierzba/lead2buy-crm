import apiClient from '../http'

export const interactionsApi = {
    getInteractionsForLead(leadId) {
        return apiClient.get(`/interactions/lead/${leadId}`)
    },
    createInteraction(leadId, interactionData) {
        return apiClient.post(`/interactions/lead/${leadId}`, interactionData)
    }
}
