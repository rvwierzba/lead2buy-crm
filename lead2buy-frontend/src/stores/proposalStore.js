import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useProposalStore = defineStore('proposals', () => {
    const proposals = ref([])
    const loading = ref(false)

    async function fetchProposals(leadId) {
        loading.value = true
        try {
            const { data } = await apiClient.get(`/proposals/lead/${leadId}`)
            proposals.value = data ?? []
        } finally {
            loading.value = false
        }
    }

    async function createProposal(payload) {
        const { data } = await apiClient.post('/proposals', payload)
        proposals.value.push(data)
        return data
    }

    async function updateProposal(id, payload) {
        const { data } = await apiClient.put(`/proposals/${id}`, payload)
        const index = proposals.value.findIndex(p => p.id === id)
        if (index !== -1) proposals.value[index] = data
    }

    async function changeStatus(id, status) {
        const { data } = await apiClient.put(`/proposals/${id}/status`, { status })
        const index = proposals.value.findIndex(p => p.id === id)
        if (index !== -1) proposals.value[index] = data
    }

    async function deleteProposal(id) {
        await apiClient.delete(`/proposals/${id}`)
        proposals.value = proposals.value.filter(p => p.id !== id)
    }

    // Atualização em tempo real via SignalR
    function addProposalRealtime(p) {
        proposals.value.push(p)
    }

    function updateProposalRealtime(p) {
        const index = proposals.value.findIndex(x => x.id === p.id)
        if (index !== -1) proposals.value[index] = p
    }

    function removeProposalRealtime(id) {
        proposals.value = proposals.value.filter(p => p.id !== id)
    }

    return {
        proposals,
        loading,
        fetchProposals,
        createProposal,
        updateProposal,
        changeStatus,
        deleteProposal,
        addProposalRealtime,
        updateProposalRealtime,
        removeProposalRealtime
    }
})
