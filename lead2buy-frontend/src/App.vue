<script setup>
import { onMounted, watch } from 'vue';
import { RouterView } from 'vue-router';
import { useAuthStore } from './stores/authStore';
import signalRService from './services/signalRService';
import { useToast } from 'vue-toastification';

// Componentes de layout
import FooterComponent from './components/FooterComponent.vue';
import Navbar from './components/Navbar.vue';
import ChatWidget from './components/Chatbot/ChatWidget.vue';

const authStore = useAuthStore();
const toast = useToast();

// Exibe notificação recebida via SignalR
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

// Conecta ao SignalR ao montar
onMounted(() => {
  if (authStore.isAuthenticated) {
    signalRService.startConnection();
    signalRService.on('ReceiveNotification', showNotification);
  }
});

// Reconecta ou desconecta com base na autenticação
watch(() => authStore.isAuthenticated, (isAuth) => {
  if (isAuth) {
    signalRService.startConnection();
    signalRService.on('ReceiveNotification', showNotification);
  } else {
    signalRService.stopConnection();
  }
});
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

/* Aplica padding-top se a navbar estiver presente */
#app-wrapper:has(.navbar) .main-content {
  padding-top: 60px;
}
</style>
