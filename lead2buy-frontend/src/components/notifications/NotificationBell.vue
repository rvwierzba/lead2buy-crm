<template>
  <button class="bell" @click="$emit('toggle')">
    🔔
    <span v-if="unread > 0" class="badge">{{ unread }}</span>
  </button>
</template>

<script setup>
import { useNotificationStore } from '@/stores/notificationStore'

const store = useNotificationStore()
const unread = store.unread
</script>

<style scoped>
.bell {
  position: relative;
  background: transparent;
  border: 1px solid var(--ui-border);
  padding: 0.35rem 0.7rem;
  border-radius: 6px;
  cursor: pointer;
  font-size: 1rem;
}

.badge {
  position: absolute;
  top: -4px;
  right: -4px;
  background: var(--primary-color);
  color: #fff;
  font-size: 0.7rem;
  padding: 0 5px;
  border-radius: 10px;
}
</style>
