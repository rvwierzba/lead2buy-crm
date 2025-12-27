<template>
  <div class="layout">

    <!-- ✅ Navbar -->
    <Navbar
      @toggle-chat="toggleChat"
      @toggle-notifications="toggleNotifications"
    />

    <!-- ✅ Toggle de Tema (Light / Dark / System) -->
    <div class="theme-toggle-wrapper">
      <ThemeToggle />
    </div>

    <div class="layout-body">
      <aside class="sidebar">
        <div class="sidebar-logo">
          <AppLogo />
        </div>

        <Sidebar />
      </aside>

      <main class="layout-content">
        <slot />
      </main>
    </div>

    <FooterComponent />

    <!-- ✅ Painel de Chat -->
    <div class="chat-panel" :class="{ open: isChatOpen }">
      <div class="chat-container">
        <ChatSidebar />
        <ChatWindow />
      </div>
    </div>

    <!-- ✅ Painel de Notificações -->
    <div class="notif-panel" :class="{ open: isNotificationsOpen }">
      <NotificationPanel />
    </div>

    <!-- ✅ Overlay do Chat -->
    <div
      v-if="isChatOpen"
      class="overlay"
      @click="toggleChat"
    ></div>

    <!-- ✅ Overlay das Notificações -->
    <div
      v-if="isNotificationsOpen"
      class="overlay"
      @click="toggleNotifications"
    ></div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

import Navbar from '@/components/layout/Navbar.vue'
import Sidebar from '@/components/layout/Sidebar.vue'
import AppLogo from '@/components/base/AppLogo.vue'
import FooterComponent from '@/components/layout/FooterComponent.vue'

import ChatSidebar from '@/components/chat/ChatSidebar.vue'
import ChatWindow from '@/components/chat/ChatWindow.vue'
import NotificationPanel from '@/components/notifications/NotificationPanel.vue'

import ThemeToggle from '@/components/ui/ThemeToggle.vue'

const isChatOpen = ref(false)
const isNotificationsOpen = ref(false)

function toggleChat() {
  if (isNotificationsOpen.value) isNotificationsOpen.value = false
  isChatOpen.value = !isChatOpen.value
}

function toggleNotifications() {
  if (isChatOpen.value) isChatOpen.value = false
  isNotificationsOpen.value = !isNotificationsOpen.value
}
</script>

<style scoped>
.layout {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.layout-body {
  display: flex;
  flex: 1;
}

.sidebar {
  width: 220px;
  background-color: var(--ui-bg);
  border-right: 1px solid var(--ui-border);
  padding: 1rem 0.75rem;
}

.sidebar-logo {
  display: flex;
  justify-content: center;
  margin-bottom: 1rem;
}

.layout-content {
  flex: 1;
  padding: 1.25rem;
}

/* ✅ Toggle de Tema */
.theme-toggle-wrapper {
  position: absolute;
  top: 0.9rem;
  right: 1rem;
  z-index: 2000;
}

/* ✅ Painel de Chat */
.chat-panel {
  position: fixed;
  top: 0;
  right: -480px;
  width: 480px;
  height: 100vh;
  background: var(--ui-bg);
  border-left: 1px solid var(--ui-border);
  box-shadow: -4px 0 12px rgba(0, 0, 0, 0.15);
  transition: right 0.3s ease;
  z-index: 9999;
  display: flex;
  flex-direction: column;
}

.chat-panel.open {
  right: 0;
}

.chat-container {
  display: flex;
  height: 100%;
}

/* ✅ Painel de Notificações */
.notif-panel {
  position: fixed;
  top: 0;
  right: -360px;
  width: 360px;
  height: 100vh;
  background: var(--ui-bg);
  border-left: 1px solid var(--ui-border);
  box-shadow: -4px 0 12px rgba(0, 0, 0, 0.15);
  transition: right 0.3s ease;
  z-index: 9999;
  display: flex;
  flex-direction: column;
}

.notif-panel.open {
  right: 0;
}

/* ✅ Overlay compartilhado */
.overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.35);
  z-index: 9998;
}
</style>
