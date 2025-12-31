import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useCalendarStore = defineStore('calendar', () => {
    const events = ref([])
    const loading = ref(false)

    async function fetchEvents(month, year) {
        loading.value = true
        try {
            const { data } = await apiClient.get(`/calendar?month=${month}&year=${year}`)
            events.value = data ?? []
        } finally {
            loading.value = false
        }
    }

    async function createEvent(payload) {
        const { data } = await apiClient.post('/calendar', payload)
        events.value.push(data)
    }

    async function updateEvent(id, payload) {
        const { data } = await apiClient.put(`/calendar/${id}`, payload)
        const index = events.value.findIndex(e => e.id === id)
        if (index !== -1) events.value[index] = data
    }

    async function deleteEvent(id) {
        await apiClient.delete(`/calendar/${id}`)
        events.value = events.value.filter(e => e.id !== id)
    }

    // Atualização em tempo real via SignalR
    function addEventRealtime(event) {
        events.value.push(event)
    }

    function updateEventRealtime(event) {
        const index = events.value.findIndex(e => e.id === event.id)
        if (index !== -1) events.value[index] = event
    }

    function removeEventRealtime(id) {
        events.value = events.value.filter(e => e.id !== id)
    }

    return {
        events,
        loading,
        fetchEvents,
        createEvent,
        updateEvent,
        deleteEvent,
        addEventRealtime,
        updateEventRealtime,
        removeEventRealtime
    }
})
