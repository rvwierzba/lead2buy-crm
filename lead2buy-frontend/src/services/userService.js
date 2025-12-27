import api from './api'

export default {
    getAll() {
        return api.get('/users')
    },

    create(data) {
        return api.post('/users', data)
    },

    update(id, data) {
        return api.put(`/users/${id}`, data)
    }
}
