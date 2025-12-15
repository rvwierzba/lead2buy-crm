<template>
  <div class="funnel-page">
    <header class="page-header">
      <h1>Funil de Vendas</h1>
    </header>

    <div v-if="loading" class="loading">Carregando...</div>

    <div class="funnel-board" v-else>
      <FunilColuna
        v-for="stage in funnelStages"
        :key="stage.id"
        :title="stage.name"
        :stage-id="stage.id"
        :leads="leadsByStage[stage.id] || []"
        @drag-end="handleDragEnd"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import apiService from '@/services/apiService';
import FunilColuna from '@/components/Funil/FunilColuna.vue';

const loading = ref(true);
const funnelStages = ref([]);
const allLeads = ref([]);

const leadsByStage = ref({});

// ✅ Carrega estágios e leads
onMounted(async () => {
  await loadFunnelStages();
  await loadLeads();
  groupLeadsByStage();
});

// ✅ Carrega estágios reais do funil
async function loadFunnelStages() {
  try {
    const res = await apiService.getFunnelStages();
    funnelStages.value = res.data.sort((a, b) => a.order - b.order);
  } catch (err) {
    console.error("Erro ao carregar estágios do funil:", err);
  }
}

// ✅ Carrega todos os leads
async function loadLeads() {
  try {
    const res = await apiService.getLeads();
    allLeads.value = res.data;
  } catch (err) {
    console.error("Erro ao carregar leads:", err);
  } finally {
    loading.value = false;
  }
}

// ✅ Agrupa leads por estágio
function groupLeadsByStage() {
  const grouped = {};

  funnelStages.value.forEach(stage => {
    grouped[stage.id] = allLeads.value.filter(
      lead => lead.funnelStageId === stage.id
    );
  });

  leadsByStage.value = grouped;
}

// ✅ Drag & Drop — Atualiza estágio do lead
async function handleDragEnd(event) {
  const leadId = parseInt(event.item.getAttribute("data-id"));

  // Descobre o novo estágio
  const newStageId = parseInt(
    event.to.getAttribute("data-stage-id")
  );

  const movedLead = allLeads.value.find(l => l.id === leadId);

  if (!movedLead || movedLead.funnelStageId === newStageId) return;

  try {
    await apiService.updateLead(leadId, {
      ...movedLead,
      funnelStageId: newStageId
    });

    // Atualiza localmente
    movedLead.funnelStageId = newStageId;

    // Reorganiza as colunas
    groupLeadsByStage();

  } catch (err) {
    console.error("Erro ao mover lead:", err);
    await loadLeads();
    groupLeadsByStage();
  }
}
</script>

<style scoped>
.funnel-page {
  padding: 2rem;
}

.page-header h1 {
  color: var(--text-color);
}

.loading {
  text-align: center;
  padding: 2rem;
  color: var(--text-color-muted);
}

.funnel-board {
  display: flex;
  gap: 1.5rem;
  overflow-x: auto;
  padding-bottom: 1rem;
}
</style>
