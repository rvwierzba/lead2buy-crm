export const adminRoutes = [
    {
        path: '/admin',
        component: () => import('@/layouts/AdminLayout.vue'),
        meta: { requiresAuth: true }, // 🔥 apenas login aqui

        children: [

            // ============================================================
            // DASHBOARD / RELATÓRIOS DO ADMIN
            // ============================================================
            {
                path: 'reports',
                name: 'admin-reports',
                component: () => import('@/views/Admin/AdminReportsView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // ADMINISTRAÇÃO DE USUÁRIOS
            // ============================================================
            {
                path: 'users',
                name: 'admin-users',
                component: () => import('@/views/Users/UsersListView.vue'),
                meta: { requiresAdmin: true }
            },
            {
                path: 'users/create',
                name: 'admin-users-create',
                component: () => import('@/views/Users/UserCreateView.vue'),
                meta: { requiresAdmin: true }
            },
            {
                path: 'users/:id',
                name: 'admin-users-edit',
                component: () => import('@/views/Users/UserEditView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // CRIAÇÃO DE OUTRO ADMIN
            // ============================================================
            {
                path: 'create-admin',
                name: 'admin-create-admin',
                component: () => import('@/views/Admin/AdminCreateAdminView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // ADMINISTRAÇÃO DE METAS (CRUD)
            // ============================================================
            {
                path: 'goals',
                name: 'admin-goals',
                component: () => import('@/views/Goals/GoalsAdminView.vue'),
                meta: { requiresAdmin: true }
            },
            {
                path: 'goals/create',
                name: 'admin-goals-create',
                component: () => import('@/views/Goals/GoalCreateView.vue'),
                meta: { requiresAdmin: true }
            },
            {
                path: 'goals/:id',
                name: 'admin-goals-edit',
                component: () => import('@/views/Goals/GoalEditView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // HISTÓRICO DE METAS
            // ============================================================
            {
                path: 'goals/history',
                name: 'admin-goals-history',
                component: () => import('@/views/Goals/GoalsHistoryView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // RELATÓRIO DE METAS
            // ============================================================
            {
                path: 'goals/report',
                name: 'admin-goals-report',
                component: () => import('@/views/Goals/GoalsReportView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // AUDITORIA DE METAS
            // ============================================================
            {
                path: 'goals/audit',
                name: 'admin-goals-audit',
                component: () => import('@/views/Goals/GoalsAuditView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // ORIGEM DAS METAS
            // ============================================================
            {
                path: 'goals/origin',
                name: 'admin-goals-origin',
                component: () => import('@/views/Goals/GoalsOriginView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // RANKING DE RESPONSÁVEIS
            // ============================================================
            {
                path: 'goals/ranking',
                name: 'admin-goals-ranking',
                component: () => import('@/views/Goals/GoalsRankingView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // FUNIL DE METAS
            // ============================================================
            {
                path: 'goals/funnel',
                name: 'admin-goals-funnel',
                component: () => import('@/views/Goals/GoalsFunnelView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // INSIGHTS DE METAS (versão antiga)
            // ============================================================
            {
                path: 'goals/insights',
                name: 'admin-goals-insights',
                component: () => import('@/views/Goals/GoalsInsightsView.vue'),
                meta: { requiresAdmin: true }
            },

            // ============================================================
            // INSIGHTS IA (TELA NOVA COMPLETA)
            // ============================================================
            {
                path: 'insights/ia',
                name: 'admin-insights-ia',
                component: () => import('@/views/Insights/InsightsIaView.vue'),
                meta: { requiresAdmin: true }
            }

        ]
    }
]
