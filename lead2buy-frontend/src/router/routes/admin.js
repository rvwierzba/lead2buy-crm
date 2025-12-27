export const adminRoutes = [
    {
        path: '/admin',
        component: () => import('@/layouts/AdminLayout.vue'),
        meta: { requiresAuth: true, requiresAdmin: true },

        children: [

            // ============================================================
            // DASHBOARD / RELATÓRIOS DO ADMIN
            // ============================================================
            {
                path: 'reports',
                name: 'admin-reports',
                component: () => import('@/views/Admin/AdminReportsView.vue')
            },

            // ============================================================
            // ADMINISTRAÇÃO DE USUÁRIOS
            // ============================================================
            {
                path: 'users',
                name: 'admin-users',
                component: () => import('@/views/Users/UsersListView.vue')
            },
            {
                path: 'users/create',
                name: 'admin-users-create',
                component: () => import('@/views/Users/UserCreateView.vue')
            },
            {
                path: 'users/:id',
                name: 'admin-users-edit',
                component: () => import('@/views/Users/UserEditView.vue')
            },

            // ============================================================
            // CRIAÇÃO DE OUTRO ADMIN
            // ============================================================
            {
                path: 'create-admin',
                name: 'admin-create-admin',
                component: () => import('@/views/Admin/AdminCreateAdminView.vue')
            },

            // ============================================================
            // ADMINISTRAÇÃO DE METAS (CRUD)
            // ============================================================
            {
                path: 'goals',
                name: 'admin-goals',
                component: () => import('@/views/Goals/GoalsAdminView.vue')
            },
            {
                path: 'goals/create',
                name: 'admin-goals-create',
                component: () => import('@/views/Goals/GoalCreateView.vue')
            },
            {
                path: 'goals/:id',
                name: 'admin-goals-edit',
                component: () => import('@/views/Goals/GoalEditView.vue')
            },

            // ============================================================
            // HISTÓRICO DE METAS
            // ============================================================
            {
                path: 'goals/history',
                name: 'admin-goals-history',
                component: () => import('@/views/Goals/GoalsHistoryView.vue')
            },

            // ============================================================
            // RELATÓRIO DE METAS (GRÁFICOS + TABELAS)
            // ============================================================
            {
                path: 'goals/report',
                name: 'admin-goals-report',
                component: () => import('@/views/Goals/GoalsReportView.vue')
            },

            // ============================================================
            // AUDITORIA DE METAS
            // ============================================================
            {
                path: 'goals/audit',
                name: 'admin-goals-audit',
                component: () => import('@/views/Goals/GoalsAuditView.vue')
            },

            // ============================================================
            // ORIGEM DAS METAS
            // ============================================================
            {
                path: 'goals/origin',
                name: 'admin-goals-origin',
                component: () => import('@/views/Goals/GoalsOriginView.vue')
            },

            // ============================================================
            // RANKING DE RESPONSÁVEIS
            // ============================================================
            {
                path: 'goals/ranking',
                name: 'admin-goals-ranking',
                component: () => import('@/views/Goals/GoalsRankingView.vue')
            },

            // ============================================================
            // FUNIL DE METAS
            // ============================================================
            {
                path: 'goals/funnel',
                name: 'admin-goals-funnel',
                component: () => import('@/views/Goals/GoalsFunnelView.vue')
            },

            // ============================================================
            // INSIGHTS DE METAS (versão antiga)
            // ============================================================
            {
                path: 'goals/insights',
                name: 'admin-goals-insights',
                component: () => import('@/views/Goals/GoalsInsightsView.vue')
            },

            // ============================================================
            // INSIGHTS IA (TELA NOVA COMPLETA)
            // ============================================================
            {
                path: 'insights/ia',
                name: 'admin-insights-ia',
                component: () => import('@/views/Insights/InsightsIaView.vue')
            }

        ]
    }
]
