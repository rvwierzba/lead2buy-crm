<template>
  <div class="auth-wrapper">
    <div class="auth-container">
      <div class="logo-container">
        <AppLogo />
      </div>

      <section class="auth-card">
        <slot />
      </section>
    </div>
  </div>
</template>

<script setup>
import AppLogo from '@/components/base/AppLogo.vue'
</script>

<style scoped>
.auth-wrapper {
  height: 100vh;
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: var(--bg-color);
  padding: 1.5rem;
}

.auth-container {
  width: 100%;
  max-width: 420px;
}

.logo-container {
  display: flex;
  justify-content: center;
  margin-bottom: 1.25rem;
}

.auth-card {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1.5rem;
  box-shadow: var(--ui-shadow);
  animation: fadeIn 0.25s ease;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(4px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}
</style>
