import api from '@/services/apiService'

export const fileApi = {
    upload(file) {
        const formData = new FormData()
        formData.append('file', file)

        return api.post('/files/upload', formData, {
            headers: { 'Content-Type': 'multipart/form-data' }
        })
    },

    delete(fileId) {
        return api.delete(`/files/${fileId}`)
    },

    list() {
        return api.get('/files')
    }
}
