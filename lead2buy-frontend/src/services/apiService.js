import axios from 'axios';
import { useAuthStore } from '../stores/authStore';

const apiClient = axios.create({
  baseURL: '/',
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor: adiciona token se existir
apiClient.interceptors.request.use(config => {
  const authStore = useAuthStore();
  const token = authStore.token;
  if (token?.value) {
    config.headers.Authorization = `Bearer ${token.value}`;
  }
  return config;
}, error => Promise.reject(error));

// Response interceptor: trata erro 401
apiClient.interceptors.response.use(
  response => response,
  error => {
    const authStore = useAuthStore();
    if (error.response?.status === 401) {
      authStore.logout();
    }
    return Promise.reject(error);
  }
);

export default {
  // 🔐 Auth
  register(userData) {
    return apiClient.post('/api/auth/register', userData);
  },
  login(credentials) {
    return apiClient.post('/api/auth/login', credentials);
  },

  // 👥 Contacts
  getContacts(search = '', status = '') {
    return apiClient.get('/api/contacts', { params: { search, status } });
  },
  getContactById(id) {
    return apiClient.get(`/api/contacts/${id}`);
  },
  createContact(contactData) {
    return apiClient.post('/api/contacts', contactData);
  },
  updateContact(id, contactData) {
    return apiClient.put(`/api/contacts/${id}`, contactData);
  },
  deleteContact(id) {
    return apiClient.delete(`/api/contacts/${id}`);
  },
  exportContacts() {
    return apiClient.get('/api/contacts/export', { responseType: 'blob' });
  },
  importContacts(file) {
    const formData = new FormData();
    formData.append('file', file);
    return apiClient.post('/api/contacts/import', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  downloadImportTemplate() {
    return apiClient.get('/api/contacts/import-template', { responseType: 'blob' });
  },

  // ✅ Tasks
  getTasksForContact(contactId) {
    return apiClient.get(`/api/tasks/contact/${contactId}`);
  },
  createTask(taskData) {
    return apiClient.post('/api/tasks', taskData);
  },
  updateTask(id, taskData) {
    return apiClient.put(`/api/tasks/${id}`, taskData);
  },
  deleteTask(id) {
    return apiClient.delete(`/api/tasks/${id}`);
  },

  // 📊 Dashboard
  getDashboardStats() {
    return apiClient.get('/api/dashboard/statistics');
  },
  getLeadsOverTime() {
    return apiClient.get('/api/dashboard/leads-over-time');
  },
  getPerformanceBySource() {
    return apiClient.get('/api/dashboard/performance-by-source');
  },
  getRecentContacts() {
    return apiClient.get('/api/dashboard/recent-contacts');
  },
  getUpcomingTasks() {
    return apiClient.get('/api/dashboard/upcoming-tasks');
  },

  // 🤖 Chatbot
  converseWithChatbot(prompt) {
    return apiClient.post('/api/chatbot/converse', { prompt });
  },
  converseWithAttachment(prompt, file, userId) {
    const formData = new FormData();
    formData.append('prompt', prompt);
    formData.append('file', file);
    formData.append('userId', userId);
    return apiClient.post('/api/chatbot/converse-with-attachment', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 🌐 Network
  getNetworkContacts() {
    return apiClient.get('/api/network');
  },
  createNetworkContact(contactData) {
    return apiClient.post('/api/network', contactData);
  },
  updateNetworkContact(id, contactData) {
    return apiClient.put(`/api/network/${id}`, contactData);
  },
  deleteNetworkContact(id) {
    return apiClient.delete(`/api/network/${id}`);
  },

  // 💡 Insights
  getInsightsOverview(days = 30) {
    return apiClient.get(`/api/insights/overview?days=${days}`);
  },

  // ⚙️ User Preferences
  getUserPreferences(userId) {
    return apiClient.get(`/api/userpreferences/${userId}`);
  },
  saveUserPreferences(preferences) {
    return apiClient.post('/api/userpreferences', preferences);
  },

  // 🔥 Admin Endpoints (novos)
  getAdminDashboardStats() {
    return apiClient.get('/api/dashboard/admin-statistics');
  },
  getAdminReports() {
    return apiClient.get('/api/reports/admin');
  },
  getTeamPerformance(team) {
    return apiClient.get(`/api/reports/team-performance?team=${team}`);
  },
  getCampaignPerformance() {
    return apiClient.get('/api/reports/campaign-performance');
  },
  getConversionIndicators() {
    return apiClient.get('/api/reports/conversion-indicators');
  },
  getAdminUsers() {
    return apiClient.get('/api/admin/users');
  },
  deleteAdminUser(id) {
    return apiClient.delete(`/api/admin/users/${id}`);
  }
};
