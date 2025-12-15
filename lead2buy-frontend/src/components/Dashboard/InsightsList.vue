<template>
  <div class="insights-wrapper">
    <!-- Filtro com botões -->
    <div class="filter-bar">
      <span class="filter-label">Período:</span>
      <div class="filter-buttons">
        <button
          v-for="option in [7, 30, 90]"
          :key="option"
          :class="['filter-button', selectedDays === option ? 'active' : '']"
          @click="selectPeriod(option)"
        >
          {{ option }} dias
        </button>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="loading-container">
      <div class="spinner"></div>
      <p>Carregando insights...</p>
    </div>

    <!-- Erro -->
    <div v-else-if="error" class="error-text">{{ error }}</div>

    <!-- Lista -->
    <div v-else>
      <div v-if="insights.length === 0" class="empty-text">
        Nenhum insight disponível.
      </div>

      <div v-else class="insights-list">
        <InsightCard
          v-for="(insight, index) in insights"
          :key="index"
          :category="insight.category || 'Informação'"
          :message="insight.message || 'Sem mensagem'"
          :value="insight.value || null"
          :icon="getIcon(insight.category)"
        />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onBeforeUnmount } from "vue";
import apiService from "@/services/apiService";
import signalRService from "@/services/signalRService";
import InsightCard from "./InsightCard.vue";
import {
  CheckCircleIcon,
  ExclamationTriangleIcon,
  ChartBarIcon,
  InformationCircleIcon
} from "@heroicons/vue/24/outline";

const insights = ref([]);
const loading = ref(true);
const error = ref(null);
const selectedDays = ref(30);

async function fetchInsights() {
  loading.value = true;
  error.value = null;

  try {
    const { data } = await apiService.getInsightsOverview(selectedDays.value);

    // ✅ Proteção contra API retornando null, undefined ou objeto
    insights.value = Array.isArray(data) ? data : [];
  } catch (err) {
    console.error("Erro ao carregar insights:", err);
    error.value = "Não foi possível carregar os insights.";
  } finally {
    loading.value = false;
  }
}

function selectPeriod(days) {
  if (selectedDays.value !== days) {
    selectedDays.value = days;
    fetchInsights();
  }
}

function getIcon(category) {
  switch (category) {
    case "Alerta": return ExclamationTriangleIcon;
    case "Parabéns": return CheckCircleIcon;
    case "Conversão": return ChartBarIcon;
    default: return InformationCircleIcon;
  }
}

onMounted(async () => {
  await fetchInsights();

  // ✅ Conecta ao hub
  await signalRService.startConnection("/hubs/notifications");

  // ✅ Proteção contra insights incompletos
  signalRService.on("/hubs/notifications", "NewInsight", (insight) => {
    if (!insight || typeof insight !== "object") return;

    insights.value.unshift({
      category: insight.category ?? "Informação",
      message: insight.message || "Sem mensagem",
      value: insight.value || null
    });
  });
});

onBeforeUnmount(() => {
  signalRService.stopConnection("/hubs/notifications");
});
</script>

<style scoped>
.insights-wrapper {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.filter-bar {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.filter-label {
  font-size: 0.9rem;
  color: var(--color-text-mute);
}

.filter-buttons {
  display: flex;
  gap: 0.5rem;
}

.filter-button {
  padding: 0.4rem 0.8rem;
  border-radius: 6px;
  border: 1px solid var(--color-border);
  background-color: var(--color-background-soft);
  color: var(--color-text);
  font-size: 0.85rem;
  cursor: pointer;
  transition: all 0.2s ease;
}
.filter-button:hover {
  background-color: var(--color-background);
}
.filter-button.active {
  background-color: var(--color-primary);
  color: white;
  border-color: var(--color-primary);
}

/* Grid responsivo */
.insights-list {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1rem;
  max-height: 400px;
  overflow-y: auto;
  padding-right: 0.5rem;
}
@media (min-width: 768px) {
  .insights-list {
    grid-template-columns: 1fr 1fr;
  }
}

/* Scroll estilizado */
.insights-list::-webkit-scrollbar {
  width: 6px;
}
.insights-list::-webkit-scrollbar-thumb {
  background: var(--color-border);
  border-radius: 3px;
}

/* Loading spinner */
.loading-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  color: var(--color-text-mute);
}
.spinner {
  border: 4px solid var(--color-border);
  border-top: 4px solid var(--color-heading);
  border-radius: 50%;
  width: 32px;
  height: 32px;
  animation: spin 1s linear infinite;
  margin-bottom: 0.5rem;
}
@keyframes spin {
  to { transform: rotate(360deg); }
}

.error-text {
  text-align: center;
  color: #ef4444;
}

.empty-text {
  text-align: center;
  color: var(--color-text-mute);
  padding: 1rem 0;
}

</style>
