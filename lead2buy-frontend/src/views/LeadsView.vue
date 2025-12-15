<template>
  <div class="leads-view">
    <header class="header">
      <h2 class="title">Leads</h2>
      <p class="subtitle">Gerencie seus leads e mantenha seu funil atualizado.</p>
    </header>

    <div class="actions-bar">

      <!-- ✅ Botão de Novo Lead -->
      <button
        class="btn btn-primary"
        @click="openCreateModal"
      >
        ➕ Novo Lead
      </button>

      <!-- Exportar/Importar só para Admin -->
      <button
        v-if="authStore.isAdmin"
        @click="handleExport"
        class="btn btn-primary"
        :disabled="exporting"
      >
        <span v-if="exporting">📤 Exportando...</span>
        <span v-else>📤 Exportar Leads</span>
      </button>

      <label v-if="authStore.isAdmin" class="btn btn-secondary upload-label">
        📥 Importar CSV
        <input
          type="file"
          accept=".csv"
          @change="handleImport"
          :disabled="importing"
          hidden
        />
      </label>

      <button
        v-if="authStore.isAdmin"
        @click="downloadTemplate"
        class="btn btn-tertiary"
        :disabled="downloadingTemplate"
      >
        📄 Baixar modelo CSV
      </button>
    </div>

    <ContactList
      :contacts="leads"
      @contact-deleted="deleteLead"
      @open-edit-modal="openEditModal"
    />

    <!-- ✅ Modal de Edição / Criação -->
    <EditContactModal
      v-if="showEditModal"
      :contact="selectedLead"
      @close="closeModal"
      @contact-updated="refreshLeads"
      @contact-created="refreshLeads"
    />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useToast } from 'vue-toastification';
import { useAuthStore } from '@/stores/authStore';
import apiService from '@/services/apiService';

// ✅ Componentes (você pode renomear depois)
import ContactList from '@/components/Lead/LeadList.vue';
import EditContactModal from '@/components/Lead/EditLeadModal.vue';

const toast = useToast();
const authStore = useAuthStore();

const leads = ref([]);
const selectedLead = ref(null);
const showEditModal = ref(false);

const exporting = ref(false);
const importing = ref(false);
const downloadingTemplate = ref(false);

onMounted(async () => {
  await refreshLeads();
});

async function refreshLeads() {
  try {
    const response = await apiService.getLeads();
    leads.value = response.data;
  } catch {
    toast.error('Erro ao carregar leads.');
  }
}

function deleteLead(id) {
  leads.value = leads.value.filter(l => l.id !== id);
  toast.success('Lead excluído com sucesso.');
}

function openEditModal(lead) {
  selectedLead.value = lead;
  showEditModal.value = true;
}

function openCreateModal() {
  selectedLead.value = null; // ✅ modo criação
  showEditModal.value = true;
}

function closeModal() {
  showEditModal.value = false;
  selectedLead.value = null;
}

async function handleExport() {
  if (!authStore.isAdmin) {
    toast.warning('Funcionalidade disponível apenas para administradores.');
    return;
  }
  try {
    exporting.value = true;
    const response = await apiService.exportLeads();
    const blob = new Blob([response.data], { type: 'text/csv' });
    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = url;
    link.download = 'leads_exportados.csv';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);

    toast.success('Leads exportados com sucesso!');
  } catch {
    toast.error('Erro ao exportar leads.');
  } finally {
    exporting.value = false;
  }
}

async function handleImport(event) {
  if (!authStore.isAdmin) {
    toast.warning('Funcionalidade disponível apenas para administradores.');
    return;
  }

  const file = event.target.files?.[0];
  if (!file) {
    toast.info('Nenhum arquivo selecionado.');
    return;
  }

  const isCsv =
    file.type === 'text/csv' ||
    file.name.toLowerCase().endsWith('.csv');

  if (!isCsv) {
    toast.error('Por favor, selecione um arquivo CSV válido.');
    event.target.value = '';
    return;
  }

  try {
    importing.value = true;
    await apiService.importLeads(file);
    toast.success('Leads importados com sucesso!');
    await refreshLeads();
  } catch {
    toast.error('Erro ao importar leads.');
  } finally {
    importing.value = false;
    event.target.value = '';
  }
}

async function downloadTemplate() {
  if (!authStore.isAdmin) {
    toast.warning('Funcionalidade disponível apenas para administradores.');
    return;
  }
  try {
    downloadingTemplate.value = true;
    const response = await apiService.downloadLeadImportTemplate();
    const blob = new Blob([response.data], { type: 'text/csv' });
    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = url;
    link.download = 'modelo_importacao_leads.csv';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  } catch {
    toast.error('Erro ao baixar o modelo de importação.');
  } finally {
    downloadingTemplate.value = false;
  }
}
</script>

<style scoped>
.leads-view {
  padding: 2rem;
  background-color: var(--color-background);
  min-height: calc(100vh - 60px);
}

.header {
  margin-bottom: 1rem;
}
.title {
  font-size: 1.75rem;
  font-weight: 700;
  color: var(--color-heading);
}
.subtitle {
  color: var(--color-text-mute);
  margin-top: 0.25rem;
}

.actions-bar {
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
  margin: 1rem 0 1.5rem;
}

.btn {
  padding: 10px 16px;
  border: 1px solid var(--color-border);
  border-radius: 8px;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.2s ease, color 0.2s ease, border-color 0.2s ease;
}

.btn-primary {
  background-color: var(--primary-color);
  color: #ffffff;
  border-color: var(--primary-color);
}
.btn-primary:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}
.btn-primary:hover {
  filter: brightness(0.95);
}

.btn-secondary {
  background-color: var(--color-background-soft);
  color: var(--color-text);
}
.btn-secondary:hover {
  background-color: var(--color-background-mute);
}

.btn-tertiary {
  background-color: transparent;
  color: var(--color-text);
}
.btn-tertiary:hover {
  background-color: var(--color-background-soft);
}

.upload-label {
  display: inline-flex;
  align-items: center;
}

@media (max-width: 640px) {
  .actions-bar {
    justify-content: stretch;
    flex-wrap: wrap;
  }
  .btn {
    width: 100%;
    text-align: center;
  }
}
</style>
