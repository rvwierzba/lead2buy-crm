<template>
  <div class="contacts-view">
    <h2>Contatos</h2>

    <div class="actions-bar">
      <button @click="handleExport" class="export-btn">📤 Exportar Contatos</button>

      <label class="import-label">
        📥 Importar CSV
        <input type="file" accept=".csv" @change="handleImport" hidden />
      </label>
    </div>

    <ContactList
      :contacts="contacts"
      @contact-deleted="deleteContact"
      @open-edit-modal="openEditModal"
    />

    <EditContactModal
      v-if="showEditModal"
      :contact="selectedContact"
      @close="showEditModal = false"
      @contact-updated="refreshContacts"
    />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useToast } from 'vue-toastification';
import apiService from '@/services/apiService';
import ContactList from '@/components/ContactList.vue';
import EditContactModal from '@/components/EditContactModal.vue';

const contacts = ref([]);
const toast = useToast();

const selectedContact = ref(null);
const showEditModal = ref(false);

onMounted(async () => {
  await refreshContacts();
});

async function refreshContacts() {
  try {
    const response = await apiService.getContacts();
    contacts.value = response.data;
  } catch {
    toast.error('Erro ao carregar contatos.');
  }
}

function deleteContact(id) {
  contacts.value = contacts.value.filter(c => c.id !== id);
  toast.success('Contato excluído com sucesso.');
}

function openEditModal(contact) {
  selectedContact.value = contact;
  showEditModal.value = true;
}

async function handleExport() {
  try {
    const response = await apiService.exportContacts();
    const blob = new Blob([response.data], { type: 'text/csv' });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = 'contatos_exportados.csv';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);

    toast.success('Contatos exportados com sucesso!');
  } catch {
    toast.error('Erro ao exportar contatos.');
  }
}

async function handleImport(event) {
  const file = event.target.files[0];
  if (!file || file.type !== 'text/csv') {
    toast.error('Por favor, selecione um arquivo CSV válido.');
    return;
  }

  const formData = new FormData();
  formData.append('file', file);

  try {
    await apiService.importContacts(formData);
    toast.success('Contatos importados com sucesso!');
    await refreshContacts();
  } catch {
    toast.error('Erro ao importar contatos.');
  }
}
</script>

<style scoped>
.contacts-view {
  padding: 2rem;
}
.actions-bar {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  margin-bottom: 1rem;
}
.export-btn,
.import-label {
  padding: 10px 16px;
  background-color: #3A378A;
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: bold;
  cursor: pointer;
  transition: background-color 0.3s ease;
}
.export-btn:hover,
.import-label:hover {
  background-color: #2f2c6e;
}
.import-label {
  display: inline-block;
  cursor: pointer;
}
.import-label input {
  display: none;
}
</style>
