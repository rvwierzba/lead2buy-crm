import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useAuditStore = defineStore('audit', () => {
    const logs = ref([])
    const loading = ref(false)
    const error = ref(null)

    async function fetchLogsForLead(leadId) {
        loading.value = true
        error.value = null

        try {
            const { data } = await apiClient.get(`/audit/logs/${leadId}`)
            logs.value = data ?? []
        } catch (err) {
            console.error('Erro ao carregar auditoria:', err)
            error.value = 'Erro ao carregar histórico'
        } finally {
            loading.value = false
        }
    }

    // Atualização em tempo real via SignalR
    function addLog(entry) {
        logs.value.unshift(entry)
    }

    return {
        logs,
        loading,
        error,
        fetchLogsForLead,
        addLog
    }
})
