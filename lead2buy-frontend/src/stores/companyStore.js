import { defineStore } from 'pinia'
import companyService from '@/services/companyService'

export const useCompanyStore = defineStore('company', {
    state: () => ({
        company: null,
        loading: false
    }),

    actions: {
        async loadCompany() {
            this.loading = true
            try {
                const { data } = await companyService.getCompany()
                this.company = data
            } finally {
                this.loading = false
            }
        },

        async updateCompany(payload) {
            await companyService.updateCompany(payload)
            await this.loadCompany()
        }
    }
})
