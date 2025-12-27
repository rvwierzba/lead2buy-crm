import jsPDF from 'jspdf'
import autoTable from 'jspdf-autotable'

export function exportTablePDF(title, filename, columns, rows) {
    const doc = new jsPDF()

    doc.setFontSize(16)
    doc.text(title, 14, 18)

    autoTable(doc, {
        startY: 28,
        head: [columns],
        body: rows
    })

    doc.save(filename)
}
