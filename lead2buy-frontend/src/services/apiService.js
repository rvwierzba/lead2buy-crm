import axios from 'axios'
import { useAuthStore } from '../stores/authStore'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'https://crm.rvwtech.com.br/api',
  timeout: 15000,
  headers: {
    'Content-Type': 'application/json',
  },
})

// ===============================
// REQUEST INTERCEPTOR
// ===============================
apiClient.interceptors.request.use(
  (config) => {
    const authStore = useAuthStore()
    const token = authStore.token

    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }

    return config
  },
  (error) => Promise.reject(error),
)

// ===============================
// RESPONSE INTERCEPTOR
// ===============================
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const authStore = useAuthStore()

    // Evita loop infinito ao validar token
    if (error.response?.status === 401 && error.config?.url !== '/auth/me') {
      console.warn('Token inválido ou expirado')
      authStore.logout()
    }

    if (!error.response) {
      console.error('Erro de rede ou servidor offline')
    }

    return Promise.reject(error)
  },
)

const apiService = {
  // 🔐 AUTH
  register(data) {
    return apiClient.post('/auth/register', data)
  },

  login(credentials) {
    return apiClient.post('/auth/login', credentials)
  },

  forgotPassword(data) {
    return apiClient.post('/auth/forgot-password', data)
  },

  resetPassword(data) {
    return apiClient.post('/auth/reset-password', data)
  },

  me() {
    return apiClient.get('/auth/me')
  },

  // 👥 LEADS
  getLeads(search = '', status = '') {
    return apiClient.get('/leads', { params: { search, status } })
  },
  getLeadById(id) {
    return apiClient.get(`/leads/${id}`)
  },
  createLead(data) {
    return apiClient.post('/leads', data)
  },
  updateLead(id, data) {
    return apiClient.put(`/leads/${id}`, data)
  },
  deleteLead(id) {
    return apiClient.delete(`/leads/${id}`)
  },

  // 📤 Importação / Exportação
  exportLeads() {
    return apiClient.get('/leads/export', { responseType: 'blob' })
  },
  importLeads(file) {
    const formData = new FormData()
    formData.append('file', file)
    return apiClient.post('/leads/import', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
  },
  downloadLeadImportTemplate() {
    return apiClient.get('/leads/import-template', { responseType: 'blob' })
  },

  // ✅ TASKS
  getTasksForLead(leadId) {
    return apiClient.get(`/tasks/lead/${leadId}`)
  },
  createTask(data) {
    return apiClient.post('/tasks', data)
  },
  updateTask(id, data) {
    return apiClient.put(`/tasks/${id}`, data)
  },
  deleteTask(id) {
    return apiClient.delete(`/tasks/${id}`)
  },

  // 🗣️ INTERACTIONS
  getInteractionsForLead(leadId) {
    return apiClient.get(`/interactions/lead/${leadId}`)
  },
  createInteraction(leadId, data) {
    return apiClient.post(`/interactions/lead/${leadId}`, data)
  },

  // 📈 FUNIL
  getFunnelStages() {
    return apiClient.get('/funnel-stages')
  },

  // 📊 DASHBOARD
  getDashboardStats() {
    return apiClient.get('/dashboard/statistics')
  },
  getLeadsOverTime() {
    return apiClient.get('/dashboard/leads-over-time')
  },
  getPerformanceBySource() {
    return apiClient.get('/dashboard/performance-by-source')
  },
  getRecentLeads() {
    return apiClient.get('/dashboard/recent-leads')
  },
  getUpcomingTasks() {
    return apiClient.get('/dashboard/upcoming-tasks')
  },

  // 🤖 CHATBOT
  converseWithChatbot(prompt) {
    return apiClient.post('/chatbot/converse', { prompt })
  },
  converseWithAttachment(prompt, file, userId) {
    const formData = new FormData()
    formData.append('prompt', prompt)
    formData.append('file', file)
    formData.append('userId', userId)
    return apiClient.post('/chatbot/converse-with-attachment', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
  },

  // 🌐 NETWORK
  getNetworkContacts() {
    return apiClient.get('/network')
  },
  createNetworkContact(data) {
    return apiClient.post('/network', data)
  },
  updateNetworkContact(id, data) {
    return apiClient.put(`/network/${id}`, data)
  },
  deleteNetworkContact(id) {
    return apiClient.delete(`/network/${id}`)
  },

  // 💡 INSIGHTS
  getInsightsOverview(days = 30) {
    return apiClient.get(`/insights/overview?days=${days}`)
  },

  // ⚙️ USER PREFERENCES
  getUserPreferences(userId) {
    return apiClient.get(`/userpreferences/${userId}`)
  },
  saveUserPreferences(data) {
    return apiClient.post('/userpreferences', data)
  },

  // 🔥 ADMIN
  getAdminDashboardStats() {
    return apiClient.get('/dashboard/admin-statistics')
  },
  getAdminReports() {
    return apiClient.get('/reports/admin')
  },
  getTeamPerformance(team) {
    return apiClient.get(`/reports/team-performance?team=${team}`)
  },
  getCampaignPerformance() {
    return apiClient.get('/reports/campaign-performance')
  },
  getConversionIndicators() {
    return apiClient.get('/reports/conversion-indicators')
  },

  // 👤 USERS (fluxo novo SaaS)
  getUsers() {
    return apiClient.get('/users')
  },
  deleteUser(id) {
    return apiClient.delete(`/users/${id}`)
  },
  createAdmin(data) {
    return apiClient.post('/auth/register-admin', data)
  },
}

export { apiClient }
export default apiService
