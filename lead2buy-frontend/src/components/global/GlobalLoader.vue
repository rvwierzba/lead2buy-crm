<template>
  <transition name="fade">
    <div v-if="visible" class="loader-backdrop">
      <div class="loader"></div>
    </div>
  </transition>
</template>

<script setup>
import { computed } from 'vue'
import { useLeadStore } from '@/stores/leadStore'
import { useTaskStore } from '@/stores/taskStore'
import { useDashboardStore } from '@/stores/dashboardStore'
import { useNetworkStore } from '@/stores/networkStore'
import { useAuthStore } from '@/stores/authStore'

const lead = useLeadStore()
const task = useTaskStore()
const dash = useDashboardStore()
const net = useNetworkStore()
const auth = useAuthStore()

const visible = computed(
  () => lead.loading || task.loading || dash.loading || net.loading || auth.loading,
)
</script>

<style scoped>
.loader-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.35);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 9999;
}

.loader {
  width: 55px;
  height: 55px;
  border: 6px solid var(--ui-border);
  border-top-color: var(--primary-color);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
