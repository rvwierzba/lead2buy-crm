<template>
  <div class="auth-layout">
    <main class="auth-main">
      <div class="logo-container">
        <AppLogo />
      </div>

      <section class="auth-card">
        <slot />
      </section>
    </main>
  </div>
</template>

<script setup>
import AppLogo from '@/components/base/AppLogo.vue'
</script>

<style scoped>
.auth-layout {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: var(--bg-color);
}

.auth-main {
  width: 100%;
  max-width: 420px;
  padding: 1rem;
}

.logo-container {
  display: flex;
  justify-content: center;
  margin-bottom: 1rem;
}

.auth-card {
  background-color: var(--ui-bg);
  border-radius: 10px;
  border: 1px solid var(--ui-border);
  padding: 1.5rem;
}
</style>
