<template>
  <div class="card">
    <h3 class="card-header">Leads Recentes</h3>

    <div v-if="loading" class="loading">Carregando...</div>

    <ul v-else-if="leads.length" class="lead-list">
      <li v-for="lead in leads" :key="lead.id" class="lead-item">
        <div class="lead-info">
          <strong>{{ lead.name }}</strong>
          <span class="lead-date">
            {{ new Date(lead.createdAt).toLocaleDateString('pt-BR') }}
          </span>
        </div>

        <router-link
          :to="`/leads/${lead.id}`"
          class="details-link"
        >
          Ver detalhes →
        </router-link>
      </li>
    </ul>

    <p v-else class="empty-message">Nenhum lead recente encontrado.</p>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import apiService from '@/services/apiService';

const leads = ref([]);
const loading = ref(true);

onMounted(async () => {
  try {
    const res = await apiService.getRecentLeads();
    leads.value = res.data || [];
  } catch (err) {
    console.error("Erro ao carregar leads recentes:", err);
  } finally {
    loading.value = false;
  }
});
</script>

<style scoped>
.lead-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.lead-item {
  padding: 0.75rem 0;
  border-bottom: 1px solid var(--color-border);
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.lead-item:last-child {
  border-bottom: none;
}

.lead-info {
  display: flex;
  flex-direction: column;
}

.lead-date {
  font-size: 0.85rem;
  color: var(--color-text-mute);
}

.details-link {
  color: var(--primary-color);
  font-weight: 600;
  text-decoration: none;
}

.loading {
  text-align: center;
  color: var(--color-text-mute);
}

.empty-message {
  text-align: center;
  color: var(--color-text-mute);
  padding: 1rem 0;
}
</style>
