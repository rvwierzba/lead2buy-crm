<template>
  <div class="toast-container">
    <div
      v-for="toast in notificationStore.toasts"
      :key="toast.id"
      class="toast"
      :class="`toast--${toast.type}`"
    >
      <span>{{ toast.message }}</span>
      <button class="toast-close" @click="notificationStore.removeToast(toast.id)">
        ×
      </button>
    </div>
  </div>
</template>

<script setup>
import { useNotificationStore } from '@/stores/notificationStore'

const notificationStore = useNotificationStore()
</script>

<style scoped>
.toast-container {
  position: fixed;
  right: 1rem;
  bottom: 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  z-index: 9999;
}

.toast {
  min-width: 220px;
  max-width: 320px;
  padding: 0.6rem 0.75rem;
  border-radius: 6px;
  font-size: 0.9rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  color: #fff;
  box-shadow: 0 2px 6px rgba(0,0,0,0.2);
}

.toast--success {
  background-color: #27ae60;
}

.toast--error {
  background-color: #c0392b;
}

.toast--info {
  background-color: #2980b9;
}

.toast-close {
  background: transparent;
  border: none;
  color: inherit;
  font-size: 1rem;
  cursor: pointer;
}
</style>
