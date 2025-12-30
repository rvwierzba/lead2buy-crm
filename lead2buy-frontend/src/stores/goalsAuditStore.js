import { defineStore } from "pinia";
import { apiClient } from "@/services/apiService"

export const useGoalsAuditStore = defineStore("goalsAudit", {
    state: () => ({
        audits: [],
        loading: false,
    }),

    actions: {
        async fetchAudits(filters) {
            this.loading = true;

            try {
                const params = {};

                if (filters.period) params.period = filters.period;
                if (filters.userId) params.userId = filters.userId;
                if (filters.type) params.type = filters.type;
                if (filters.action) params.action = filters.action;

                const { data } = await apiClient.get("/goals/audit", { params });
                this.audits = data;
            } finally {
                this.loading = false;
            }
        },
    },
});
