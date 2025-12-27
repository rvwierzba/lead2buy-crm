import api from '@/services/apiService'

export const calendarApi = {
    getEvents() {
        return api.get('/calendar/events')
    },

    createEvent(payload) {
        return api.post('/calendar/events', payload)
    },

    deleteEvent(id) {
        return api.delete(`/calendar/events/${id}`)
    }
}
