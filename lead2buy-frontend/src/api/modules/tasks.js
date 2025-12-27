import apiClient from '../http'

export const tasksApi = {
    getTasksForLead(leadId) {
        return apiClient.get(`/tasks/lead/${leadId}`)
    },
    createTask(taskData) {
        return apiClient.post('/tasks', taskData)
    },
    updateTask(id, taskData) {
        return apiClient.put(`/tasks/${id}`, taskData)
    },
    deleteTask(id) {
        return apiClient.delete(`/tasks/${id}`)
    }
}
