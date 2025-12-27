<template>
  <div class="timeline">
    <div v-if="loading" class="loading">Carregando histórico...</div>

    <div v-else-if="logs.length === 0" class="empty">
      Nenhum evento registrado para este lead.
    </div>

    <ul v-else class="timeline-list">
      <li v-for="log in logs" :key="log.id" class="timeline-item">
        <div class="dot"></div>

        <div class="content">
          <p class="message">{{ log.message }}</p>
          <p class="meta">
            {{ formatDate(log.createdAt) }} — {{ log.userName || 'Sistema' }}
          </p>
        </div>
      </li>
    </ul>
  </div>
</template>

<script setup>
defineProps({
  logs: Array,
  loading: Boolean
})

function formatDate(date) {
  return new Date(date).toLocaleString('pt-BR')
}
</script>

<style scoped>
.timeline {
  padding: 0.5rem 0;
}

.loading {
  padding: 1rem;
}

.empty {
  padding: 1rem;
  color: var(--text-color-muted);
}

.timeline-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.timeline-item {
  display: flex;
  gap: 0.75rem;
  padding: 0.75rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.dot {
  width: 10px;
  height: 10px;
  background-color: var(--primary-color);
  border-radius: 50%;
  margin-top: 6px;
}

.content {
  flex: 1;
}

.message {
  margin: 0;
  font-weight: 500;
}

.meta {
  margin: 0;
  font-size: 0.8rem;
  color: var(--text-color-muted);
}
</style>
