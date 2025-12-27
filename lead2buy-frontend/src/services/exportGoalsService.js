// src/services/exportGoalsService.js
import { exportToCSV } from '@/utils/csv'
import { exportTablePDF } from '@/utils/pdf'
import * as XLSX from 'xlsx'

function enrichGoalsWithUserName(goals, users = []) {
    if (!Array.isArray(goals)) return []

    return goals.map(g => {
        const user = users.find(u => u.id === g.userId)
        return {
            ...g,
            userName: user ? user.name : g.userName || '—'
        }
    })
}

export const exportGoalsService = {
    exportGoalsCSV(goals, users = [], filename = 'metas.csv') {
        const enriched = enrichGoalsWithUserName(goals, users)

        const rows = enriched.map(g => ({
            Usuario: g.userName,
            Periodo: g.period,
            Leads: g.leads,
            Oportunidades: g.opportunities,
            Convertidos: g.converted,
            Receita: g.revenue,
            'Taxa (%)': g.conversionRate,
            Tipo: g.type || ''
        }))

        exportToCSV(filename, rows)
    },

    exportGoalsPDF(goals, users = [], filename = 'metas.pdf', title = 'Relatório de Metas') {
        const enriched = enrichGoalsWithUserName(goals, users)

        const columns = [
            'Usuário',
            'Período',
            'Leads',
            'Oportunidades',
            'Convertidos',
            'Receita',
            'Taxa (%)',
            'Tipo'
        ]

        const rows = enriched.map(g => [
            g.userName,
            g.period,
            g.leads,
            g.opportunities,
            g.converted,
            g.revenue,
            g.conversionRate,
            g.type || ''
        ])

        exportTablePDF(title, filename, columns, rows)
    },

    exportGoalsExcel(goals, users = [], filename = 'metas.xlsx') {
        const enriched = enrichGoalsWithUserName(goals, users)

        const wb = XLSX.utils.book_new()

        const data = [
            ['Usuário', 'Período', 'Leads', 'Oportunidades', 'Convertidos', 'Receita', 'Taxa (%)', 'Tipo'],
            ...enriched.map(g => [
                g.userName,
                g.period,
                g.leads,
                g.opportunities,
                g.converted,
                g.revenue,
                g.conversionRate,
                g.type || ''
            ])
        ]

        const ws = XLSX.utils.aoa_to_sheet(data)
        XLSX.utils.book_append_sheet(wb, ws, 'Metas')

        XLSX.writeFile(wb, filename)
    }
}
