import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { apiClient } from '@/services/apiService'
import signalRService from '@/services/signalRService'

export const useDashboardStore = defineStore('dashboard', () => {
    const stats = ref(null)
    const leadsOverTime = ref([])
    const performanceBySource = ref([])
    const recentLeads = ref([])
    const upcomingTasks = ref([])

    // Metas
    const userGoal = ref(null)
    const teamGoal = ref(null)

    const loading = ref(false)
    const error = ref(null)

    // ============================================================
    // 🔵 CARREGA TUDO DO DASHBOARD
    // ============================================================
    async function fetchDashboard() {
        loading.value = true
        error.value = null

        try {
            const [
                statsRes,
                leadsRes,
                perfRes,
                recentRes,
                tasksRes
            ] = await Promise.all([
                apiClient.get('/dashboard/statistics'),
                apiClient.get('/dashboard/leads-over-time'),
                apiClient.get('/dashboard/performance-by-source'),
                apiClient.get('/dashboard/recent-leads'),
                apiClient.get('/dashboard/upcoming-tasks')
            ])

            stats.value = statsRes.data
            leadsOverTime.value = leadsRes.data
            performanceBySource.value = perfRes.data
            recentLeads.value = recentRes.data
            upcomingTasks.value = tasksRes.data
        } catch (err) {
            console.error('Erro ao carregar dashboard:', err)
            error.value = 'Não foi possível carregar o dashboard.'
        } finally {
            loading.value = false
        }
    }

    // ============================================================
    // 🔵 CARREGA METAS
    // ============================================================
    async function fetchUserGoal(userId, period) {
        try {
            const res = await apiClient.get(`/goals/user/${userId}?period=${period}`)
            userGoal.value = res.data
        } catch (err) {
            console.error('Erro ao carregar meta individual:', err)
        }
    }

    async function fetchTeamGoal(period) {
        try {
            const res = await apiClient.get(`/goals/team?period=${period}`)
            teamGoal.value = res.data
        } catch (err) {
            console.error('Erro ao carregar meta do time:', err)
        }
    }

    // ============================================================
    // 🔵 DADOS DERIVADOS PARA O DASHBOARD
    // ============================================================
    const dashboardMetrics = computed(() => {
        if (!stats.value) return {
            leads: 0,
            opportunities: 0,
            converted: 0,
            revenue: 0
        }

        return {
            leads: stats.value.totalLeads ?? 0,
            opportunities: stats.value.totalOpportunities ?? 0,
            converted: stats.value.totalConvertedClients ?? 0,
            revenue: stats.value.totalRevenue ?? 0
        }
    })

    // ============================================================
    // 🔵 INTEGRAÇÃO COM SIGNALR
    // ============================================================
    function registerSignalREvents() {
        if (registerSignalREvents._registered) return
        registerSignalREvents._registered = true

        signalRService.on('DashboardUpdated', (data) => {
            stats.value = data.stats
            leadsOverTime.value = data.leadsOverTime
            performanceBySource.value = data.performanceBySource
            recentLeads.value = data.recentLeads
            upcomingTasks.value = data.upcomingTasks
        })
    }

    registerSignalREvents()

    return {
        stats,
        leadsOverTime,
        performanceBySource,
        recentLeads,
        upcomingTasks,

        userGoal,
        teamGoal,

        loading,
        error,

        fetchDashboard,
        fetchUserGoal,
        fetchTeamGoal,

        dashboardMetrics
    }
})
