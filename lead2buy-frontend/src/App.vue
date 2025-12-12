<script setup>
import { onMounted, watch } from 'vue';
import { RouterView } from 'vue-router';
import { useAuthStore } from './stores/authStore';
import signalRService from './services/signalRService';
import { useToast } from 'vue-toastification';

import FooterComponent from './components/FooterComponent.vue';
import Navbar from './components/Navbar.vue';
import ChatWidget from './components/Chatbot/ChatWidget.vue';

const authStore = useAuthStore();
const toast = useToast();

const showNotification = (message) => {
  toast.info(message, {
    timeout: 5000,
    closeOnClick: true,
    pauseOnFocusLoss: true,
    pauseOnHover: true,
    draggable: true,
    showCloseButtonOnHover: false,
    hideProgressBar: false,
    closeButton: 'button',
    icon: true,
  });
};

const setupSignalR = async () => {
  try {
    await signalRService.startConnection(); // usa /hubs/notifications padrão
    await signalRService.on('ReceiveNotification', showNotification);
  } catch (err) {
    console.error('❌ Erro ao configurar SignalR no App.vue:', err);
  }
};

onMounted(() => {
  if (authStore.isAuthenticated) {
    setupSignalR();
  }
});

watch(
  () => authStore.isAuthenticated,
  (isAuth) => {
    if (isAuth) {
      setupSignalR();
    } else {
      signalRService.stopAllConnections();
    }
  }
);
</script>

<template>
  <div id="app-wrapper">
    <Navbar v-if="authStore.isAuthenticated" />

    <main class="main-content">
      <RouterView />
    </main>

    <ChatWidget v-if="authStore.isAuthenticated" />

    <FooterComponent v-if="authStore.isAuthenticated" />
  </div>
</template>

<style>
#app-wrapper {
  position: relative;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.main-content {
  flex: 1;
}

#app-wrapper:has(.navbar) .main-content {
  padding-top: 60px;
}
</style>
