import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useFileStore = defineStore('files', () => {
    const files = ref([])
    const loading = ref(false)

    async function fetchFiles(leadId) {
        loading.value = true
        try {
            const { data } = await apiClient.get(`/files/lead/${leadId}`)
            files.value = data ?? []
        } finally {
            loading.value = false
        }
    }

    async function uploadFile(leadId, file) {
        const formData = new FormData()
        formData.append('file', file)

        const { data } = await apiClient.post(`/files/upload/${leadId}`, formData)
        files.value.push(data)
    }

    async function deleteFile(id) {
        await apiClient.delete(`/files/${id}`)
        files.value = files.value.filter(f => f.id !== id)
    }

    // Atualização em tempo real via SignalR
    function addFileRealtime(file) {
        files.value.push(file)
    }

    function removeFileRealtime(id) {
        files.value = files.value.filter(f => f.id !== id)
    }

    return {
        files,
        loading,
        fetchFiles,
        uploadFile,
        deleteFile,
        addFileRealtime,
        removeFileRealtime
    }
})
