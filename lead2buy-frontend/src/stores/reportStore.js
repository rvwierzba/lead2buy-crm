import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'
import { useFilterStore } from './filterStore'

export const useReportStore = defineStore('reports', () => {
    const filters = useFilterStore()

    // ============================
    // DADOS PRINCIPAIS
    // ============================
    const funnel = ref(null)
    const funnelCompare = ref(null)
    const salesByCity = ref([])
    const performanceBySource = ref([])
    const performanceByUser = ref([])
    const insights = ref(null)
    const geoMap = ref(null)
    const timeline = ref([])

    // ============================
    // DRILL-DOWN DO USUÁRIO
    // ============================
    const userHistory = ref(null)
    const userSources = ref([])
    const userInsights = ref([])
    const userForecast = ref(null)
    const userScore = ref(null)
    const userAlerts = ref([])

    // ============================
    // LOADING
    // ============================
    const loading = ref(false)
    const globalLoading = ref(false)

    // ============================
    // PARAMETROS DE FILTRO
    // ============================
    function buildParams() {
        const params = {}

        if (filters.start.value) params.start = filters.start.value
        if (filters.end.value) params.end = filters.end.value
        if (filters.responsibleId.value) params.responsibleId = filters.responsibleId.value
        if (filters.sourceId.value) params.sourceId = filters.sourceId.value

        return params
    }

    // ============================
    // ENDPOINTS PRINCIPAIS
    // ============================
    async function fetchFunnel() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/funnel', { params: buildParams() })
            funnel.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchFunnelCompare() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/funnel/compare', { params: buildParams() })
            funnelCompare.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchSalesByCity() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/sales-by-city', { params: buildParams() })
            salesByCity.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchPerformanceBySource() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/performance-by-source', { params: buildParams() })
            performanceBySource.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchPerformanceByUser() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/performance-by-user', { params: buildParams() })
            performanceByUser.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchInsights() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/insights', { params: buildParams() })
            insights.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchGeoMap() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/map', { params: buildParams() })
            geoMap.value = data
        } finally {
            loading.value = false
        }
    }

    async function fetchTimeline() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/reports/timeline', { params: buildParams() })
            timeline.value = data
        } finally {
            loading.value = false
        }
    }

    // ============================
    // DRILL-DOWN: HISTÓRICO MENSAL
    // ============================
    async function fetchUserHistory(userId) {
        loading.value = true
        try {
            const { data } = await apiClient.get(`/reports/user-history/${userId}`)
            userHistory.value = data
        } finally {
            loading.value = false
        }
    }

    // ============================
    // DRILL-DOWN: FONTES DO USUÁRIO
    // ============================
    async function fetchUserSources(userId) {
        loading.value = true
        try {
            const { data } = await apiClient.get(`/reports/user-sources/${userId}`)
            userSources.value = data
        } finally {
            loading.value = false
        }
    }

    // ============================
    // IA LEVE: INSIGHTS DO USUÁRIO
    // ============================
    function generateUserInsights(userId) {
        const insightsList = []
        const history = userHistory.value
        const sources = userSources.value
        const users = performanceByUser.value

        if (!history || !history.months) {
            userInsights.value = []
            return
        }

        // Tendência de conversão
        const conv = history.conversionRate || []
        if (conv.length >= 3) {
            const last3 = conv.slice(-3)
            if (last3[2] < last3[1] && last3[1] < last3[0]) {
                insightsList.push("A conversão do usuário caiu por 3 meses consecutivos.")
            }
            if (last3[2] > last3[1] && last3[1] > last3[0]) {
                insightsList.push("A conversão do usuário está crescendo mês a mês.")
            }
        }

        // Tendência de receita
        const rev = history.revenue || []
        if (rev.length >= 3) {
            const last3 = rev.slice(-3)
            if (last3[2] > last3[1] && last3[1] > last3[0]) {
                insightsList.push("A receita do usuário está em forte crescimento.")
            }
            if (last3[2] < last3[1] && last3[1] < last3[0]) {
                insightsList.push("A receita do usuário está em queda contínua.")
            }
        }

        // Comparativo com o time
        const user = users.find(u => u.userId === userId)
        if (user) {
            const avgConv = users.reduce((acc, u) => acc + u.conversionRate, 0) / users.length

            if (user.conversionRate > avgConv * 1.2) {
                insightsList.push("O usuário está com conversão acima da média do time.")
            }

            if (user.conversionRate < avgConv * 0.7) {
                insightsList.push("O usuário está com conversão muito abaixo da média do time.")
            }
        }

        // Fontes fortes e fracas
        if (sources.length > 0) {
            const best = [...sources].sort((a, b) => b.conversionRate - a.conversionRate)[0]
            const worst = [...sources].sort((a, b) => a.conversionRate - b.conversionRate)[0]

            if (best) {
                insightsList.push(`A fonte com melhor desempenho do usuário é "${best.source}" (${best.conversionRate.toFixed(1)}% de conversão).`)
            }

            if (worst) {
                insightsList.push(`A fonte com pior desempenho do usuário é "${worst.source}" (${worst.conversionRate.toFixed(1)}% de conversão).`)
            }
        }

        userInsights.value = insightsList
    }

    // ============================
    // IA LEVE: PREVISÃO DO USUÁRIO
    // ============================
    function generateUserForecast() {
        const history = userHistory.value
        if (!history || !history.months || history.months.length < 3) {
            userForecast.value = null
            return
        }

        const leads = history.leads || []
        const converted = history.converted || []
        const revenue = history.revenue || []

        function linearForecast(arr) {
            const n = arr.length
            const x = [...Array(n).keys()]
            const y = arr

            const sumX = x.reduce((a, b) => a + b, 0)
            const sumY = y.reduce((a, b) => a + b, 0)
            const sumXY = x.reduce((acc, xi, i) => acc + xi * y[i], 0)
            const sumX2 = x.reduce((acc, xi) => acc + xi * xi, 0)

            const slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX)
            const intercept = (sumY - slope * sumX) / n

            return Math.max(0, slope * n + intercept)
        }

        userForecast.value = {
            leads: Math.round(linearForecast(leads)),
            converted: Math.round(linearForecast(converted)),
            revenue: Math.round(linearForecast(revenue)),
            conversionRate:
                leads.length > 0
                    ? Number(((linearForecast(converted) / linearForecast(leads)) * 100).toFixed(1))
                    : 0
        }
    }

    // ============================
    // IA LEVE: SCORE DE PERFORMANCE
    // ============================
    function generateUserScore(userId) {
        const history = userHistory.value
        const sources = userSources.value
        const users = performanceByUser.value

        if (!history || !history.months) {
            userScore.value = null
            return
        }

        // 1. Conversão (0–100)
        const convScore = Math.min(history.conversionRate?.slice(-1)[0] || 0, 100)

        // 2. Receita (normalizada)
        const lastRevenue = history.revenue?.slice(-1)[0] || 0
        const revenueScore = Math.min((lastRevenue / 10000) * 100, 100)

        // 3. Crescimento
        const rev = history.revenue || []
        let growthScore = 50
        if (rev.length >= 3) {
            const last3 = rev.slice(-3)
            if (last3[2] > last3[1] && last3[1] > last3[0]) growthScore = 100
            if (last3[2] < last3[1] && last3[1] < last3[0]) growthScore = 20
        }

        // 4. Fontes
        let sourceScore = 50
        if (sources.length > 0) {
            const avgConv = sources.reduce((a, b) => a + b.conversionRate, 0) / sources.length
            sourceScore = Math.min(avgConv, 100)
        }

        // 5. Comparativo com o time
        let teamScore = 50
        const user = users.find(u => u.userId === userId)
        if (user) {
            const avgTeam = users.reduce((a, b) => a + b.conversionRate, 0) / users.length
            teamScore = Math.min((user.conversionRate / avgTeam) * 50 + 50, 100)
        }

        userScore.value = Math.round(
            (convScore + revenueScore + growthScore + sourceScore + teamScore) / 5
        )
    }

    // ============================
    // IA LEVE: ALERTAS INTERNOS
    // ============================
    function generateUserAlerts(userId) {
        const alerts = []
        const history = userHistory.value
        const forecast = userForecast.value
        const score = userScore.value
        const insights = userInsights.value

        if (!history || !history.months) {
            userAlerts.value = []
            return
        }

        // Score baixo
        if (score < 50) alerts.push("⚠️ O score de performance está abaixo de 50.")

        // Previsão negativa
        if (forecast && forecast.revenue < (history.revenue?.slice(-1)[0] || 0)) {
            alerts.push("⚠️ A previsão indica queda de receita no próximo período.")
        }

        // Conversão em queda
        const conv = history.conversionRate || []
        if (conv.length >= 3) {
            const last3 = conv.slice(-3)
            if (last3[2] < last3[1] && last3[1] < last3[0]) {
                alerts.push("⚠️ A conversão caiu por 3 meses consecutivos.")
            }
        }

        // Receita em queda
        const rev = history.revenue || []
        if (rev.length >= 3) {
            const last3 = rev.slice(-3)
            if (last3[2] < last3[1] && last3[1] < last3[0]) {
                alerts.push("⚠️ A receita está em queda contínua.")
            }
        }

        // Insights críticos viram alertas
        insights.forEach(i => {
            if (i.includes("pior") || i.includes("queda") || i.includes("abaixo")) {
                alerts.push("⚠️ " + i)
            }
        })

        userAlerts.value = alerts
    }

    // ============================
    // ATUALIZAÇÃO GLOBAL
    // ============================
    async function refreshAllReports() {
        globalLoading.value = true
        try {
            await Promise.all([
                fetchFunnel(),
                fetchFunnelCompare(),
                fetchSalesByCity(),
                fetchPerformanceBySource(),
                fetchPerformanceByUser(),
                fetchInsights(),
                fetchGeoMap(),
                fetchTimeline()
            ])
        } finally {
            globalLoading.value = false
        }
    }

    return {
        // dados
        funnel,
        funnelCompare,
        salesByCity,
        performanceBySource,
        performanceByUser,
        insights,
        geoMap,
        timeline,

        // drill-down
        userHistory,
        userSources,
        userInsights,
        userForecast,
        userScore,
        userAlerts,

        // loading
        loading,
        globalLoading,

        // métodos
        fetchFunnel,
        fetchFunnelCompare,
        fetchSalesByCity,
        fetchPerformanceBySource,
        fetchPerformanceByUser,
        fetchInsights,
        fetchGeoMap,
        fetchTimeline,
        fetchUserHistory,
        fetchUserSources,
        generateUserInsights,
        generateUserForecast,
        generateUserScore,
        generateUserAlerts,
        refreshAllReports
    }
})
