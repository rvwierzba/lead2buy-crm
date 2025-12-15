import axios from 'axios';
import { useAuthStore } from '../stores/authStore';

const apiClient = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

// ✅ Intercepta requisições e adiciona token
apiClient.interceptors.request.use(
  config => {
    const authStore = useAuthStore();
    const token = authStore.token;
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

// ✅ Intercepta respostas e trata 401
apiClient.interceptors.response.use(
  response => response,
  error => {
    const authStore = useAuthStore();
    if (error.response?.status === 401) {
      console.warn('Token inválido ou expirado');
      authStore.logout();
    }
    return Promise.reject(error);
  }
);

const apiService = {
  // 🔐 AUTH
  register(userData) {
    return apiClient.post('/auth/register', userData);
  },
  login(credentials) {
    return apiClient.post('/auth/login', credentials);
  },

  // 👥 LEADS (substitui Contacts)
  getLeads(search = '', status = '') {
    return apiClient.get('/leads', { params: { search, status } });
  },
  getLeadById(id) {
    return apiClient.get(`/leads/${id}`);
  },
  createLead(leadData) {
    return apiClient.post('/leads', leadData);
  },
  updateLead(id, leadData) {
    return apiClient.put(`/leads/${id}`, leadData);
  },
  deleteLead(id) {
    return apiClient.delete(`/leads/${id}`);
  },

  // 📤 Importação / Exportação
  exportLeads() {
    return apiClient.get('/leads/export', { responseType: 'blob' });
  },
  importLeads(file) {
    const formData = new FormData();
    formData.append('file', file);
    return apiClient.post('/leads/import', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  downloadLeadImportTemplate() {
    return apiClient.get('/leads/import-template', { responseType: 'blob' });
  },

  // ✅ TASKS (agora por Lead)
  getTasksForLead(leadId) {
    return apiClient.get(`/tasks/lead/${leadId}`);
  },
  createTask(taskData) {
    return apiClient.post('/tasks', taskData);
  },
  updateTask(id, taskData) {
    return apiClient.put(`/tasks/${id}`, taskData);
  },
  deleteTask(id) {
    return apiClient.delete(`/tasks/${id}`);
  },

  // 🗣️ INTERACTIONS (novo)
  getInteractionsForLead(leadId) {
    return apiClient.get(`/interactions/lead/${leadId}`);
  },
  createInteraction(leadId, interactionData) {
    return apiClient.post(`/interactions/lead/${leadId}`, interactionData);
  },

  // 📈 FUNIL (Funnel Stages)
  getFunnelStages() {
    return apiClient.get('/funnel-stages');
  },

  // 📊 DASHBOARD
  getDashboardStats() {
    return apiClient.get('/dashboard/statistics');
  },
  getLeadsOverTime() {
    return apiClient.get('/dashboard/leads-over-time');
  },
  getPerformanceBySource() {
    return apiClient.get('/dashboard/performance-by-source');
  },
  getRecentLeads() {
    return apiClient.get('/dashboard/recent-leads');
  },
  getUpcomingTasks() {
    return apiClient.get('/dashboard/upcoming-tasks');
  },

  // 🤖 CHATBOT
  converseWithChatbot(prompt) {
    return apiClient.post('/chatbot/converse', { prompt });
  },
  converseWithAttachment(prompt, file, userId) {
    const formData = new FormData();
    formData.append('prompt', prompt);
    formData.append('file', file);
    formData.append('userId', userId);
    return apiClient.post('/chatbot/converse-with-attachment', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 🌐 NETWORK
  getNetworkContacts() {
    return apiClient.get('/network');
  },
  createNetworkContact(contactData) {
    return apiClient.post('/network', contactData);
  },
  updateNetworkContact(id, contactData) {
    return apiClient.put(`/network/${id}`, contactData);
  },
  deleteNetworkContact(id) {
    return apiClient.delete(`/network/${id}`);
  },

  // 💡 INSIGHTS
  getInsightsOverview(days = 30) {
    return apiClient.get(`/insights/overview?days=${days}`);
  },

  // ⚙️ USER PREFERENCES
  getUserPreferences(userId) {
    return apiClient.get(`/userpreferences/${userId}`);
  },
  saveUserPreferences(preferences) {
    return apiClient.post('/userpreferences', preferences);
  },

  // 🔥 ADMIN
  getAdminDashboardStats() {
    return apiClient.get('/dashboard/admin-statistics');
  },
  getAdminReports() {
    return apiClient.get('/reports/admin');
  },
  getTeamPerformance(team) {
    return apiClient.get(`/reports/team-performance?team=${team}`);
  },
  getCampaignPerformance() {
    return apiClient.get('/reports/campaign-performance');
  },
  getConversionIndicators() {
    return apiClient.get('/reports/conversion-indicators');
  },

  // 👤 USERS (Admin)
  getUsers() {
    return apiClient.get('/user');
  },
  deleteUser(id) {
    return apiClient.delete(`/user/${id}`);
  },
  createAdmin(data) {
    return apiClient.post('/user/create-admin', data);
  }
};

export default apiService;
