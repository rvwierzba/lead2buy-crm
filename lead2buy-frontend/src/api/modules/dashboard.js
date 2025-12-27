import apiClient from '../http'

export const dashboardApi = {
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

    getAdminDashboardStats() {
        return apiClient.get('/dashboard/admin-statistics')
    }
}
