import api from './api'

export default {
    getCompany() {
        return api.get('/company')
    },

    updateCompany(data) {
        return api.put('/company', data)
    }
}
