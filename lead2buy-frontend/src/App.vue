<template>
  <router-view />

  <!-- Loader global -->
  <GlobalLoader />

  <!-- Modal global -->
  <GlobalModal />

  <!-- ✅ Toasts globais -->
  <ToastContainer />
</template>

<script setup>
import GlobalLoader from '@/components/global/GlobalLoader.vue'
import GlobalModal from '@/components/global/GlobalModal.vue'
import ToastContainer from '@/components/ui/ToastContainer.vue'
</script>

<style>
/* Você pode adicionar estilos globais aqui se quiser */
</style>
