<template>
  <header class="navbar">
    <div class="navbar-left">
      <AppLogo />
    </div>

    <div class="navbar-right">
      <!-- ✅ Botão de Notificações -->
      <button class="notif-btn" @click="$emit('toggle-notifications')">
        🔔
        <span v-if="unread > 0" class="badge">{{ unread }}</span>
      </button>

      <!-- ✅ Botão de Chat -->
      <button class="chat-btn" @click="$emit('toggle-chat')">💬</button>

      <ThemeToggle />

      <span v-if="authStore.user?.fullName" class="user-badge">
        {{ authStore.user.fullName }}
      </span>

      <button class="navbar-user" @click="logout">Sair</button>
    </div>
  </header>
</template>

<script setup>
import { computed } from 'vue'
import { useAuthStore } from '@/stores/authStore'
import ThemeToggle from '@/components/ui/ThemeToggle.vue'
import AppLogo from '@/components/base/AppLogo.vue'
import { useNotificationStore } from '@/stores/notificationStore'

const authStore = useAuthStore()
const notifStore = useNotificationStore()

const unread = computed(() => notifStore.unread)

function logout() {
  authStore.logout()
}
</script>

<style scoped>
.navbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.75rem 1.5rem;
  background-color: var(--navbar-footer-bg);
  border-bottom: 1px solid var(--navbar-footer-border);
}

.navbar-right {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

/* ✅ Botão de notificações */
.notif-btn {
  position: relative;
  background: transparent;
  border: 1px solid var(--ui-border);
  padding: 0.35rem 0.7rem;
  border-radius: 6px;
  cursor: pointer;
  font-size: 1rem;
  color: var(--text-color);
  transition: 0.2s;
}

.notif-btn:hover {
  background: var(--ui-hover);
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

/* ✅ Botão de chat */
.chat-btn {
  background: transparent;
  border: 1px solid var(--ui-border);
  padding: 0.35rem 0.7rem;
  border-radius: 6px;
  cursor: pointer;
  font-size: 1rem;
  color: var(--text-color);
  transition: 0.2s;
}

.chat-btn:hover {
  background: var(--ui-hover);
}

.navbar-user {
  background-color: transparent;
  color: var(--text-color);
  border: 1px solid var(--ui-border);
  padding: 0.35rem 0.7rem;
  border-radius: 6px;
  font-size: 0.85rem;
  cursor: pointer;
}

.user-badge {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}
</style>
