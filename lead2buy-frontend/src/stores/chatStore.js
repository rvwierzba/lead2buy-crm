import { defineStore } from 'pinia'
import { ref } from 'vue'
import { apiClient } from '@/services/apiService'

export const useChatStore = defineStore('chat', () => {
    const conversations = ref([])
    const messages = ref([])
    const activeConversationId = ref(null)
    const loading = ref(false)

    async function fetchConversations() {
        loading.value = true
        try {
            const { data } = await apiClient.get('/chatbot/conversations')
            conversations.value = data ?? []
        } finally {
            loading.value = false
        }
    }

    async function openConversation(conversationId) {
        activeConversationId.value = conversationId
        loading.value = true
        try {
            const { data } = await apiClient.get(`/chatbot/messages/${conversationId}`)
            messages.value = data ?? []
        } finally {
            loading.value = false
        }
    }

    async function sendMessage(text) {
        if (!activeConversationId.value) return

        const { data } = await apiClient.post('/chatbot/send', {
            conversationId: activeConversationId.value,
            text
        })

        messages.value.push(data)
    }

    // Recebimento em tempo real via SignalR
    function receiveMessage(msg) {
        if (msg.conversationId === activeConversationId.value) {
            messages.value.push(msg)
        }

        const conv = conversations.value.find(c => c.id === msg.conversationId)
        if (conv) {
            conv.lastMessage = msg.text
            conv.updatedAt = msg.createdAt
        }
    }

    return {
        conversations,
        messages,
        activeConversationId,
        loading,
        fetchConversations,
        openConversation,
        sendMessage,
        receiveMessage
    }
})
