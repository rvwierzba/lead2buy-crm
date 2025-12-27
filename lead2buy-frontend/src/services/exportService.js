// src/services/exportUserService.js
import jsPDF from 'jspdf'
import autoTable from 'jspdf-autotable'
import * as XLSX from 'xlsx'

export function exportUserPDF(payload) {
    const { user, history, sources, insights } = payload

    const doc = new jsPDF()

    // Título
    doc.setFontSize(16)
    doc.text(`Relatório do Usuário: ${user.user}`, 14, 18)

    // Dados principais
    doc.setFontSize(12)
    doc.text('Resumo', 14, 28)
    autoTable(doc, {
        startY: 32,
        head: [['Métrica', 'Valor']],
        body: [
            ['Leads', user.leads],
            ['Oportunidades', user.opportunities],
            ['Vendas', user.converted],
            ['Conversão', `${user.conversionRate.toFixed(1)}%`],
            ['Receita', `R$ ${user.revenue.toLocaleString('pt-BR')}`]
        ]
    })

    // Fontes
    if (sources && sources.length) {
        autoTable(doc, {
            startY: doc.lastAutoTable.finalY + 8,
            head: [['Fonte', 'Leads', 'Oportunidades', 'Vendas', 'Conv. %', 'Receita']],
            body: sources.map(s => [
                s.source,
                s.leads,
                s.opportunities,
                s.converted,
                s.conversionRate.toFixed(1),
                `R$ ${s.revenue.toLocaleString('pt-BR')}`
            ])
        })
    }

    // Insights
    if (insights && insights.length) {
        const startY = doc.lastAutoTable ? doc.lastAutoTable.finalY + 10 : 60
        doc.text('Insights', 14, startY)
        let y = startY + 6
        insights.forEach(i => {
            doc.text(`• ${i}`, 16, y)
            y += 6
        })
    }

    doc.save(`relatorio-${user.user}.pdf`)
}

export function exportUserExcel(payload) {
    const { user, history, sources, insights } = payload

    const wb = XLSX.utils.book_new()

    // Aba Resumo
    const resumoData = [
        ['Métrica', 'Valor'],
        ['Leads', user.leads],
        ['Oportunidades', user.opportunities],
        ['Vendas', user.converted],
        ['Conversão (%)', user.conversionRate],
        ['Receita', user.revenue]
    ]
    const resumoWS = XLSX.utils.aoa_to_sheet(resumoData)
    XLSX.utils.book_append_sheet(wb, resumoWS, 'Resumo')

    // Aba Fontes
    if (sources && sources.length) {
        const sourcesData = [
            ['Fonte', 'Leads', 'Oportunidades', 'Vendas', 'Conversão (%)', 'Receita']
        ]
        sources.forEach(s => {
            sourcesData.push([
                s.source,
                s.leads,
                s.opportunities,
                s.converted,
                s.conversionRate,
                s.revenue
            ])
        })
        const sourcesWS = XLSX.utils.aoa_to_sheet(sourcesData)
        XLSX.utils.book_append_sheet(wb, sourcesWS, 'Fontes')
    }

    // Aba Histórico
    if (history && history.months) {
        const histData = [
            ['Mês', 'Leads', 'Oportunidades', 'Vendas', 'Receita', 'Conversão (%)']
        ]
        history.months.forEach((m, idx) => {
            histData.push([
                m,
                history.leads?.[idx] ?? 0,
                history.opportunities?.[idx] ?? 0,
                history.converted?.[idx] ?? 0,
                history.revenue?.[idx] ?? 0,
                history.conversionRate?.[idx] ?? 0
            ])
        })
        const histWS = XLSX.utils.aoa_to_sheet(histData)
        XLSX.utils.book_append_sheet(wb, histWS, 'Histórico')
    }

    // Aba Insights
    if (insights && insights.length) {
        const insightsData = [['Insights']]
        insights.forEach(i => insightsData.push([i]))
        const insightsWS = XLSX.utils.aoa_to_sheet(insightsData)
        XLSX.utils.book_append_sheet(wb, insightsWS, 'Insights')
    }

    XLSX.writeFile(wb, `relatorio-${user.user}.xlsx`)
}
