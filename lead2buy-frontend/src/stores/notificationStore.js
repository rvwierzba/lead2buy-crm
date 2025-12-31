import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useNotificationStore = defineStore('notifications', () => {
    const items = ref([])
    const unread = ref(0)
    const loading = ref(false)

    async function fetchNotifications() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/notifications')
            items.value = data ?? []
            unread.value = items.value.filter(n => !n.read).length
        } finally {
            loading.value = false
        }
    }

    function addNotification(n) {
        items.value.unshift(n)
        if (!n.read) unread.value++
    }

    function markAsRead(id) {
        const n = items.value.find(x => x.id === id)
        if (n && !n.read) {
            n.read = true
            unread.value--
        }
    }

    function markAllAsRead() {
        items.value.forEach(n => (n.read = true))
        unread.value = 0
    }

    return {
        items,
        unread,
        loading,
        fetchNotifications,
        addNotification,
        markAsRead,
        markAllAsRead
    }
})
