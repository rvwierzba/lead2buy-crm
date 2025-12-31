import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'
import signalRService from '@/services/signalRService'

export const useTaskStore = defineStore('tasks', () => {
    const tasks = ref([])
    const loading = ref(false)
    const error = ref(null)

    async function fetchTasksForLead(leadId) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.get(`/tasks/lead/${leadId}`)
            tasks.value = data ?? []
        } catch (err) {
            console.error('Erro ao buscar tarefas:', err)
            error.value = 'Não foi possível carregar as tarefas.'
        } finally {
            loading.value = false
        }
    }

    async function createTask(payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.post('/tasks', payload)
            tasks.value.push(data)
            return data
        } catch (err) {
            console.error('Erro ao criar tarefa:', err)
            error.value = 'Não foi possível criar a tarefa.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function updateTask(id, payload) {
        loading.value = true
        error.value = null
        try {
            const { data } = await apiClient.put(`/tasks/${id}`, payload)
            const idx = tasks.value.findIndex((t) => t.id === id)
            if (idx !== -1) tasks.value[idx] = data
            return data
        } catch (err) {
            console.error('Erro ao atualizar tarefa:', err)
            error.value = 'Não foi possível atualizar a tarefa.'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function deleteTask(id) {
        loading.value = true
        error.value = null
        try {
            await apiClient.delete(`/tasks/${id}`)
            tasks.value = tasks.value.filter((t) => t.id !== id)
        } catch (err) {
            console.error('Erro ao excluir tarefa:', err)
            error.value = 'Não foi possível excluir a tarefa.'
            throw err
        } finally {
            loading.value = false
        }
    }

    // INTEGRAÇÃO COM SIGNALR
    function registerSignalREvents() {
        if (registerSignalREvents._registered) return
        registerSignalREvents._registered = true

        signalRService.on('TaskCreated', (task) => {
            tasks.value.push(task)
        })

        signalRService.on('TaskUpdated', (task) => {
            const idx = tasks.value.findIndex((t) => t.id === task.id)
            if (idx !== -1) tasks.value[idx] = task
        })

        signalRService.on('TaskDeleted', (taskId) => {
            tasks.value = tasks.value.filter((t) => t.id !== taskId)
        })
    }

    registerSignalREvents()

    return {
        tasks,
        loading,
        error,
        fetchTasksForLead,
        createTask,
        updateTask,
        deleteTask
    }
})
