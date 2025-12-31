import api from '@/services/api'

export default {
    // Lista todos os usuários da empresa do admin logado
    getAll() {
        return api.get('/users')
    },

    // Cria um usuário comum (funcionário)
    createUser(payload) {
        return api.post('/auth/register', payload)
    },

    // Cria um administrador interno
    createAdmin(payload) {
        return api.post('/auth/register-admin', payload)
    },

    // Atualiza usuário
    update(id, payload) {
        return api.put(`/users/${id}`, payload)
    }
}
