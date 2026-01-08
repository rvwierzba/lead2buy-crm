<template>
  <transition name="fade">
    <div v-if="modal.visible" class="modal-backdrop" @click.self="modal.close">
      <div class="modal">
        <header class="modal-header">
          <h3>{{ modal.title }}</h3>
          <button class="close-btn" @click="modal.close">×</button>
        </header>

        <div class="modal-body">
          <component :is="modal.content" />
        </div>

        <footer class="modal-footer">
          <component v-if="modal.footer" :is="modal.footer" />
        </footer>
      </div>
    </div>
  </transition>
</template>

<script setup>
import { useModalStore } from '@/stores/modalStore'
const modal = useModalStore()
</script>

<style scoped>
.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 9998;
}

.modal {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  width: 100%;
  max-width: 480px;
  padding: 1rem;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.close-btn {
  background: transparent;
  border: none;
  font-size: 1.4rem;
  cursor: pointer;
}

.modal-body {
  margin-top: 1rem;
}

.modal-footer {
  margin-top: 1rem;
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
}
</style>
