<template>
  <div class="network-view">
    <header class="view-header">
      <h1><i class="fas fa-handshake"></i> Minhas Parcerias</h1>
      <button @click="openModal(null)" class="add-btn">
        <i class="fas fa-plus"></i> Adicionar Parceria
      </button>
    </header>

    <div class="contact-grid">
      <div v-for="partner in partners" :key="partner.id" class="contact-card">
        <h3>{{ partner.name }}</h3>
        <p v-if="partner.email"><i class="fas fa-envelope"></i> {{ partner.email }}</p>
        <p v-if="partner.phone"><i class="fas fa-phone"></i> {{ partner.phone }}</p>

        <SocialLinks :contact="partner" />

        <div class="card-actions">
          <button @click="openModal(partner)" class="action-btn edit-btn">
            <i class="fas fa-edit"></i>
          </button>
          <button @click="confirmDelete(partner)" class="action-btn delete-btn">
            <i class="fas fa-trash"></i>
          </button>
        </div>
      </div>
    </div>

    <NetworkContactModal
      v-if="isModalVisible"
      :contact="selectedPartner"
      @close="closeModal"
      @saved="fetchPartners"
    />

    <ConfirmModal
      v-if="isConfirmModalVisible"
      title="Confirmar Exclusão"
      message="Tem certeza que deseja excluir esta parceria?"
      @confirm="deletePartner"
      @cancel="closeConfirmModal"
    />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import apiService from '@/services/apiService';
import NetworkContactModal from '@/components/Network/NetworkContactModal.vue';
import ConfirmModal from '@/components/ConfirmModal.vue';
import SocialLinks from '@/components/Network/SocialLinks.vue';

const partners = ref([]);

const isModalVisible = ref(false);
const selectedPartner = ref(null);

const isConfirmModalVisible = ref(false);
const partnerToDelete = ref(null);

const openModal = (partner) => {
  selectedPartner.value = partner;
  isModalVisible.value = true;
};

const closeModal = () => {
  isModalVisible.value = false;
  selectedPartner.value = null;
};

const openConfirmModal = (partner) => {
  partnerToDelete.value = partner;
  isConfirmModalVisible.value = true;
};

const closeConfirmModal = () => {
  isConfirmModalVisible.value = false;
  partnerToDelete.value = null;
};

const fetchPartners = async () => {
  try {
    const response = await apiService.getNetworkContacts();
    partners.value = response.data;
  } catch (error) {
    console.error('Erro ao buscar parcerias:', error);
  }
};

const confirmDelete = (partner) => {
  openConfirmModal(partner);
};

const deletePartner = async () => {
  try {
    await apiService.deleteNetworkContact(partnerToDelete.value.id);
    fetchPartners();
  } catch (error) {
    console.error('Erro ao deletar parceria:', error);
  } finally {
    closeConfirmModal();
  }
};

onMounted(fetchPartners);
</script>

<style scoped>
/* Seu CSS continua o mesmo */
.network-view {
  padding: 2rem;
}
.view-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
}
.view-header h1 {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  color: var(--color-heading);
}
.add-btn {
  background-color: var(--primary-color);
  color: white;
  border: none;
  padding: 10px 20px;
  border-radius: 8px;
  cursor: pointer;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}
.contact-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1.5rem;
}
.contact-card {
  background: var(--color-background-soft);
  border-radius: 12px;
  padding: 1.5rem;
  border: 1px solid var(--color-border);
  display: flex;
  flex-direction: column;
}
.contact-card h3 {
  margin-top: 0;
  color: var(--color-heading);
}
.contact-card p {
  margin: 0.25rem 0;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: var(--color-text-light);
}
.card-actions {
  margin-top: auto;
  padding-top: 1rem;
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
}
.action-btn {
  background: none;
  border: 1px solid var(--color-border);
  color: var(--color-text-light);
  width: 36px;
  height: 36px;
  border-radius: 50%;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
}
.action-btn:hover {
  background-color: var(--color-background-mute);
  color: var(--color-text);
}
</style>
