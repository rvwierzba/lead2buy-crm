import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'
import signalRService from '@/services/signalRService'

export const useLeadStore = defineStore('leads', () => {
    const leads = ref([])
    const selectedLead = ref(null)
    const loading = ref(false)
    const error = ref(null)

    async function fetchLeads(search = '', status = '') {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.get('/leads', {
                params: { search, status }
            })
            leads.value = data ?? []
        } catch (err) {
            console.error('Erro ao buscar leads:', err)
            error.value = 'Não foi possível carregar os leads.'
        } finally {
            loading.value = false
        }
    }

    async function fetchLeadById(id) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.get(`/leads/${id}`)
            selectedLead.value = data
        } catch (err) {
            console.error('Erro ao buscar lead:', err)
            error.value = 'Não foi possível carregar o lead.'
        } finally {
            loading.value = false
        }
    }

    async function createLead(payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.post('/leads', payload)
            leads.value.push(data)
            return data
        } catch (err) {
            console.error('Erro ao criar lead:', err)
            error.value = 'Não foi possível criar o lead.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function updateLead(id, payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.put(`/leads/${id}`, payload)
            const idx = leads.value.findIndex((l) => l.id === id)
            if (idx !== -1) leads.value[idx] = data
            if (selectedLead.value?.id === id) selectedLead.value = data
            return data
        } catch (err) {
            console.error('Erro ao atualizar lead:', err)
            error.value = 'Não foi possível atualizar o lead.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function deleteLead(id) {
        loading.value = true
        error.value = null
        try {
            await apiClient.delete(`/leads/${id}`)
            leads.value = leads.value.filter((l) => l.id !== id)
            if (selectedLead.value?.id === id) selectedLead.value = null
        } catch (err) {
            console.error('Erro ao excluir lead:', err)
            error.value = 'Não foi possível excluir o lead.'
            throw err
        } finally {
            loading.value = false
        }
    }

    // INTEGRAÇÃO COM SIGNALR
    function registerSignalREvents() {
        if (registerSignalREvents._registered) return
        registerSignalREvents._registered = true

        signalRService.on('LeadCreated', (lead) => {
            leads.value.push(lead)
        })

        signalRService.on('LeadUpdated', (lead) => {
            const idx = leads.value.findIndex((l) => l.id === lead.id)
            if (idx !== -1) leads.value[idx] = lead

            if (selectedLead.value?.id === lead.id) {
                selectedLead.value = lead
            }
        })

        signalRService.on('LeadDeleted', (leadId) => {
            leads.value = leads.value.filter((l) => l.id !== leadId)
            if (selectedLead.value?.id === leadId) selectedLead.value = null
        })
    }

    registerSignalREvents()

    return {
        leads,
        selectedLead,
        loading,
        error,
        fetchLeads,
        fetchLeadById,
        createLead,
        updateLead,
        deleteLead
    }
})
