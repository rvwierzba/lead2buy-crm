import { defineStore } from 'pinia'
import { ref } from 'vue'
import { proposalApi } from '@/api'

export const useProposalStore = defineStore('proposals', () => {
    const proposals = ref([])
    const loading = ref(false)

    async function fetchProposals(leadId) {
        loading.value = true
        try {
            const { data } = await proposalApi.getProposals(leadId)
            proposals.value = data
        } finally {
            loading.value = false
        }
    }

    async function createProposal(payload) {
        const { data } = await proposalApi.createProposal(payload)
        proposals.value.push(data)
        return data
    }

    async function updateProposal(id, payload) {
        const { data } = await proposalApi.updateProposal(id, payload)
        const index = proposals.value.findIndex(p => p.id === id)
        if (index !== -1) proposals.value[index] = data
    }

    async function changeStatus(id, status) {
        const { data } = await proposalApi.changeStatus(id, status)
        const index = proposals.value.findIndex(p => p.id === id)
        if (index !== -1) proposals.value[index] = data
    }

    async function deleteProposal(id) {
        await proposalApi.deleteProposal(id)
        proposals.value = proposals.value.filter(p => p.id !== id)
    }

    // ✅ Atualização em tempo real via SignalR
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
