import axios from 'axios';
import { useAuthStore } from '../stores/authStore';

const apiClient = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor: adiciona token se existir
apiClient.interceptors.request.use(
  config => {
    const authStore = useAuthStore();
    const token = authStore.token; // token é um ref; seu store já trata isso
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

// Response interceptor: trata erro 401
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
  // 🔐 Auth
  register(userData) {
    return apiClient.post('/auth/register', userData);
  },
  login(credentials) {
    return apiClient.post('/auth/login', credentials);
  },

  // 👥 Contacts
  getContacts(search = '', status = '') {
    return apiClient.get('/contacts', { params: { search, status } });
  },
  getContactById(id) {
    return apiClient.get(`/contacts/${id}`);
  },
  createContact(contactData) {
    return apiClient.post('/contacts', contactData);
  },
  updateContact(id, contactData) {
    return apiClient.put(`/contacts/${id}`, contactData);
  },
  deleteContact(id) {
    return apiClient.delete(`/contacts/${id}`);
  },
  exportContacts() {
    return apiClient.get('/contacts/export', { responseType: 'blob' });
  },
  importContacts(file) {
    const formData = new FormData();
    formData.append('file', file);
    return apiClient.post('/contacts/import', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  downloadImportTemplate() {
    return apiClient.get('/contacts/import-template', { responseType: 'blob' });
  },

  // ✅ Tasks
  getTasksForContact(contactId) {
    return apiClient.get(`/tasks/contact/${contactId}`);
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

  // 📊 Dashboard
  getDashboardStats() {
    return apiClient.get('/dashboard/statistics');
  },
  getLeadsOverTime() {
    return apiClient.get('/dashboard/leads-over-time');
  },
  getPerformanceBySource() {
    return apiClient.get('/dashboard/performance-by-source');
  },
  getRecentContacts() {
    return apiClient.get('/dashboard/recent-contacts');
  },
  getUpcomingTasks() {
    return apiClient.get('/dashboard/upcoming-tasks');
  },

  // 🤖 Chatbot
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

  // 🌐 Network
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

  // 💡 Insights
  getInsightsOverview(days = 30) {
    return apiClient.get(`/insights/overview?days=${days}`);
  },

  // ⚙️ User Preferences
  getUserPreferences(userId) {
    return apiClient.get(`/userpreferences/${userId}`);
  },
  saveUserPreferences(preferences) {
    return apiClient.post('/userpreferences', preferences);
  },

  // 🔥 Admin / Dashboard avançado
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

  // 👤 Usuários (Admin)
  // Lista todos os usuários (apenas Admin)
  getUsers() {
    return apiClient.get('/user');
  },
  // Deleta usuário (apenas Admin)
  deleteUser(id) {
    return apiClient.delete(`/user/${id}`);
  },
  // Cria um novo administrador (apenas Admin)
  createAdmin(data) {
    return apiClient.post('/user/create-admin', data);
  }
};

export default apiService;
