<template>
  <div class="chat-sidebar">
    <h3>Conversas</h3>

    <div v-if="loading" class="loading">Carregando...</div>

    <ul v-else class="conversation-list">
      <li
        v-for="c in conversations"
        :key="c.id"
        :class="['conversation-item', { active: c.id === activeConversationId }]"
        @click="open(c.id)"
      >
        <strong>{{ c.name }}</strong>
        <p class="last">{{ c.lastMessage || 'Sem mensagens' }}</p>
      </li>

      <li v-if="conversations.length === 0" class="empty">
        Nenhuma conversa encontrada.
      </li>
    </ul>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useChatStore } from '@/stores/chatStore'

const chat = useChatStore()

const conversations = chat.conversations
const loading = chat.loading
const activeConversationId = chat.activeConversationId

onMounted(() => {
  chat.fetchConversations()
})

function open(id) {
  chat.openConversation(id)
}
</script>

<style scoped>
.chat-sidebar {
  width: 260px;
  border-right: 1px solid var(--ui-border);
  padding: 1rem;
  background: var(--ui-bg);
}

.conversation-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.conversation-item {
  padding: 0.6rem;
  border-radius: 6px;
  cursor: pointer;
  transition: 0.2s;
}

.conversation-item:hover {
  background: var(--ui-hover);
}

.conversation-item.active {
  background: var(--primary-color);
  color: #fff;
}

.last {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

.empty {
  padding: 1rem;
  color: var(--text-color-muted);
}
</style>
