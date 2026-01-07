export const leadStatusMap = {
    0: 'Novo',
    1: 'Contato',
    2: 'Oportunidade',
    3: 'FollowUp',
    4: 'Venda',
    5: 'Perdido'
};

export function formatLeadStatus(status) {
    return leadStatusMap[status] || 'Desconhecido';
}
