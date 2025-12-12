<template>
  <div class="insight-card">
    <div class="flex items-start">
      <div class="icon-container" :class="categoryClass">
        <component :is="icon" class="insight-icon" />
      </div>

      <div class="card-content">
        <div class="card-header">
          <span class="card-title">{{ safeCategory }}</span>
          <span class="badge" :class="badgeClass">{{ safeCategory }}</span>
        </div>

        <p class="card-message">{{ safeMessage }}</p>

        <p v-if="safeValue !== null" class="card-value">
          {{ safeValue }}
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { defineProps, computed } from "vue";

const props = defineProps({
  category: { type: String, default: "Informação" },
  message: { type: String, default: "Sem mensagem" },
  value: { type: [String, Number], default: null },
  icon: { type: Object, required: true }
});

// ✅ Fallbacks seguros
const safeCategory = computed(() => props.category || "Informação");
const safeMessage = computed(() => props.message || "Sem mensagem");
const safeValue = computed(() => props.value ?? null);

const categoryClass = computed(() => {
  switch (safeCategory.value) {
    case "Alerta": return "alert";
    case "Parabéns": return "success";
    case "Conversão": return "conversion";
    default: return "default";
  }
});

const badgeClass = computed(() => {
  switch (safeCategory.value) {
    case "Alerta": return "badge-alert";
    case "Parabéns": return "badge-success";
    case "Conversão": return "badge-conversion";
    default: return "badge-default";
  }
});
</script>

<style scoped>
/* Mantive todo o seu estilo original */
.insight-card {
  background-color: var(--color-background-soft);
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 1.25rem;
  transition: all 0.3s ease;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
}
.dark .insight-card {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.icon-container {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  width: 2.5rem;
  height: 2.5rem;
  border-radius: 9999px;
  margin-right: 1rem;
  transition: background-color 0.3s ease;
}

/* Categorias */
.icon-container.default { background-color: #e5e7eb; }
.icon-container.conversion { background-color: #dbeafe; }
.icon-container.success { background-color: #dcfce7; }
.icon-container.alert { background-color: #fee2e2; }

.dark .icon-container.default { background-color: #374151; }
.dark .icon-container.conversion { background-color: rgba(30, 64, 175, 0.4); }
.dark .icon-container.success { background-color: rgba(22, 163, 74, 0.4); }
.dark .icon-container.alert { background-color: rgba(220, 38, 38, 0.4); }

.insight-icon {
  width: 1.25rem;
  height: 1.25rem;
  color: var(--color-heading);
}

.card-content {
  flex: 1;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.25rem;
}

.card-title {
  font-size: 13px;
  color: var(--color-text-mute);
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.badge {
  font-size: 11px;
  font-weight: 600;
  padding: 2px 8px;
  border-radius: 999px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

/* Badge cores */
.badge-default {
  background-color: #e5e7eb;
  color: #374151;
}
.badge-conversion {
  background-color: #3b82f6;
  color: white;
}
.badge-success {
  background-color: #22c55e;
  color: white;
}
.badge-alert {
  background-color: #ef4444;
  color: white;
}
</style>
