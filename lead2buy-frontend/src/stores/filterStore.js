import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useFilterStore = defineStore('filters', () => {
    const start = ref(null)
    const end = ref(null)
    const responsibleId = ref(null)
    const sourceId = ref(null)

    function setPeriod(days) {
        const now = new Date()
        end.value = now.toISOString()

        const past = new Date()
        past.setDate(now.getDate() - days)
        start.value = past.toISOString()
    }

    function setCustomPeriod(s, e) {
        start.value = s
        end.value = e
    }

    function clearFilters() {
        start.value = null
        end.value = null
        responsibleId.value = null
        sourceId.value = null
    }

    return {
        start,
        end,
        responsibleId,
        sourceId,
        setPeriod,
        setCustomPeriod,
        clearFilters
    }
})
