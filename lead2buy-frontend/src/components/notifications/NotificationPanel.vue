<template>
  <div class="panel">
    <div class="header">
      <h3>Notificações</h3>
      <button class="mark" @click="store.markAllAsRead">Marcar tudo como lido</button>
    </div>

    <div v-if="store.loading" class="loading">Carregando...</div>

    <ul v-else class="list">
      <li
        v-for="n in store.items"
        :key="n.id"
        :class="['item', { unread: !n.read }]"
        @click="open(n)"
      >
        <p class="msg">{{ n.message }}</p>
        <span class="time">{{ formatDate(n.createdAt) }}</span>
      </li>

      <li v-if="store.items.length === 0" class="empty">
        Nenhuma notificação.
      </li>
    </ul>
  </div>
</template>

<script setup>
import { useNotificationStore } from '@/stores/notificationStore'

const store = useNotificationStore()

function open(n) {
  store.markAsRead(n.id)
}

function formatDate(date) {
  return new Date(date).toLocaleString('pt-BR')
}
</script>

<style scoped>
.panel {
  width: 360px;
  height: 100vh;
  background: var(--ui-bg);
  border-left: 1px solid var(--ui-border);
  padding: 1rem;
  display: flex;
  flex-direction: column;
}

.header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 1rem;
}

.list {
  list-style: none;
  padding: 0;
  margin: 0;
  overflow-y: auto;
}

.item {
  padding: 0.75rem;
  border-bottom: 1px solid var(--ui-border);
  cursor: pointer;
}

.item.unread {
  background: var(--ui-hover);
}

.msg {
  margin: 0;
  font-weight: 500;
}

.time {
  font-size: 0.75rem;
  color: var(--text-color-muted);
}

.empty {
  padding: 1rem;
  color: var(--text-color-muted);
}
</style>
