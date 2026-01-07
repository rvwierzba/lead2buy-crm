export const privateRoutes = [
    {
        path: '/',
        name: 'dashboard',
        component: () => import('@/views/Dashboard/DashboardView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/leads',
        name: 'leads',
        component: () => import('@/views/Leads/LeadsView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/leads/:id',
        name: 'lead-detail',
        component: () => import('@/views/Leads/LeadDetailView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/funil',
        name: 'funil',
        component: () => import('@/views/Leads/FunilView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/leads/novo',
        name: 'leads-create',
        component: () => import('@/views/Leads/CreateLeadView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/pipeline',
        name: 'pipeline',
        component: () => import('@/views/Leads/PipelineView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/network',
        name: 'network',
        component: () => import('@/views/Network/NetworkView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/relatorios',
        name: 'reports',
        component: () => import('@/views/Dashboard/ReportsView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/profile',
        name: 'profile',
        component: () => import('@/views/ProfileView.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/configuracoes-empresa',
        name: 'company-settings',
        component: () => import('@/views/CompanySettingsView.vue'),
        meta: { requiresAuth: true }
    }
]
