import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useNetworkStore = defineStore('network', () => {
    const contacts = ref([])
    const loading = ref(false)
    const error = ref(null)

    async function fetchContacts() {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.get('/network')
            contacts.value = data ?? []
        } catch (err) {
            console.error('Erro ao carregar network:', err)
            error.value = 'Não foi possível carregar os contatos.'
        } finally {
            loading.value = false
        }
    }

    async function createContact(payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.post('/network', payload)
            contacts.value.push(data)
            return data
        } catch (err) {
            console.error('Erro ao criar contato:', err)
            error.value = 'Não foi possível criar o contato.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function updateContact(id, payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.put(`/network/${id}`, payload)
            const idx = contacts.value.findIndex((c) => c.id === id)
            if (idx !== -1) contacts.value[idx] = data
            return data
        } catch (err) {
            console.error('Erro ao atualizar contato:', err)
            error.value = 'Não foi possível atualizar o contato.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function deleteContact(id) {
        loading.value = true
        error.value = null
        try {
            await apiClient.delete(`/network/${id}`)
            contacts.value = contacts.value.filter((c) => c.id !== id)
        } catch (err) {
            console.error('Erro ao excluir contato:', err)
            error.value = 'Não foi possível excluir o contato.'
            throw err
        } finally {
            loading.value = false
        }
    }

    return {
        contacts,
        loading,
        error,
        fetchContacts,
        createContact,
        updateContact,
        deleteContact
    }
})
