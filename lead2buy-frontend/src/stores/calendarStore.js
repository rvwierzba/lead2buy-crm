import { defineStore } from 'pinia'
import { ref } from 'vue'
import { calendarApi } from '@/api'

export const useCalendarStore = defineStore('calendar', () => {
    const events = ref([])
    const loading = ref(false)

    async function fetchEvents(month, year) {
        loading.value = true
        try {
            const { data } = await calendarApi.getEvents(month, year)
            events.value = data
        } finally {
            loading.value = false
        }
    }

    async function createEvent(payload) {
        const { data } = await calendarApi.createEvent(payload)
        events.value.push(data)
    }

    async function updateEvent(id, payload) {
        const { data } = await calendarApi.updateEvent(id, payload)
        const index = events.value.findIndex(e => e.id === id)
        if (index !== -1) events.value[index] = data
    }

    async function deleteEvent(id) {
        await calendarApi.deleteEvent(id)
        events.value = events.value.filter(e => e.id !== id)
    }

    // ✅ Atualização em tempo real via SignalR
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
