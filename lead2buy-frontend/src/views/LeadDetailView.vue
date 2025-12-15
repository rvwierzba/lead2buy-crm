<template>
  <div class="lead-detail-page">
    <div v-if="loading" class="loading">Carregando...</div>
    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="lead" class="lead-container">
      <header class="page-header">
        <router-link to="/" class="back-link">&larr; Voltar para a lista</router-link>
        <h1>{{ lead.name }}</h1>
        <span :class="['status-badge', getStatusClass(lead.status)]">
          {{ lead.status || "Lead" }}
        </span>
      </header>

      <div class="details-grid">
        <!-- ✅ Painel de detalhes -->
        <div class="details-panel">
          <h3>Detalhes do Lead</h3>

          <div class="detail-item"><strong>Email:</strong> {{ lead.email || 'Não informado' }}</div>
          <div class="detail-item"><strong>Telefone:</strong> {{ lead.phone || 'Não informado' }}</div>
          <div class="detail-item"><strong>WhatsApp:</strong> {{ lead.whatsapp || 'Não informado' }}</div>
          <div class="detail-item"><strong>Origem:</strong> {{ lead.source || 'Não informada' }}</div>
          <div class="detail-item"><strong>Interesse:</strong> {{ lead.interest || 'Não informado' }}</div>

          <div class="detail-item">
            <strong>Responsável:</strong>
            {{ lead.responsibleUser?.name || "Não atribuído" }}
          </div>

          <div class="detail-item">
            <strong>Estágio do Funil:</strong>
            {{ lead.funnelStage?.name || "Não definido" }}
          </div>

          <div class="detail-item">
            <strong>Data de Criação:</strong>
            {{ new Date(lead.createdAt).toLocaleDateString('pt-BR') }}
          </div>
        </div>

        <!-- ✅ Coluna da direita -->
        <div class="right-column">

          <!-- ✅ Interações -->
          <div class="interactions-panel">
            <h3>Histórico de Interações</h3>

            <ul v-if="interactions.length > 0" class="interaction-list">
              <li v-for="interaction in interactions" :key="interaction.id" class="interaction-item">
                <div class="interaction-header">
                  <strong>{{ interaction.type }}</strong>
                  <span class="interaction-date">
                    {{ new Date(interaction.createdAt).toLocaleString('pt-BR') }}
                  </span>
                </div>
                <p class="interaction-notes">{{ interaction.notes }}</p>
              </li>
            </ul>

            <p v-else>Nenhuma interação registrada.</p>
          </div>

          <!-- ✅ Tarefas -->
          <TaskList
            :tasks="tasks"
            @add-task="addTask"
            @delete-task="deleteTask"
            @toggle-complete="toggleTaskComplete"
          />

        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute } from 'vue-router';
import apiService from '@/services/apiService';
import TaskList from '@/components/Task/TaskList.vue';

const route = useRoute();
const lead = ref(null);
const tasks = ref([]);
const interactions = ref([]);
const loading = ref(true);
const error = ref('');

onMounted(() => {
  const leadId = route.params.id;
  fetchLeadDetails(leadId);
});

async function fetchLeadDetails(leadId) {
  loading.value = true;
  error.value = '';

  try {
    const leadResponse = await apiService.getLeadById(leadId);
    lead.value = leadResponse.data;

    await fetchTasks(leadId);
    await fetchInteractions(leadId);

  } catch (err) {
    error.value = "Não foi possível carregar o lead.";
    console.error(err);
  } finally {
    loading.value = false;
  }
}

async function fetchTasks(leadId) {
  try {
    const response = await apiService.getTasksForLead(leadId);
    tasks.value = response.data;
  } catch (err) {
    console.error("Erro ao buscar tarefas:", err);
  }
}

async function fetchInteractions(leadId) {
  try {
    const response = await apiService.getInteractionsForLead(leadId);
    interactions.value = response.data;
  } catch (err) {
    console.error("Erro ao buscar interações:", err);
  }
}

async function addTask(taskData) {
  try {
    await apiService.createTask({ ...taskData, leadId: lead.value.id });
    await fetchTasks(lead.value.id);
  } catch (err) {
    console.error("Erro ao adicionar tarefa:", err);
  }
}

async function deleteTask(taskId) {
  try {
    await apiService.deleteTask(taskId);
    tasks.value = tasks.value.filter(t => t.id !== taskId);
  } catch (err) {
    console.error("Erro ao deletar tarefa:", err);
  }
}

async function toggleTaskComplete(task) {
  try {
    const updated = { ...task, isCompleted: !task.isCompleted };
    const response = await apiService.updateTask(task.id, updated);

    const index = tasks.value.findIndex(t => t.id === task.id);
    if (index !== -1) tasks.value[index] = response.data;

  } catch (err) {
    console.error("Erro ao atualizar tarefa:", err);
  }
}

function getStatusClass(status) {
  if (status === 'Convertido') return 'status-converted';
  if (status === 'Oportunidade') return 'status-opportunity';
  return 'status-lead';
}
</script>

<style scoped>
.lead-detail-page {
  padding: 2rem 3rem;
  background-color: var(--bg-color);
  min-height: calc(100vh - 120px);
}

.loading, .error {
  text-align: center;
  padding: 2rem;
  font-size: 1.2rem;
  color: var(--text-color-muted);
}

.page-header {
  display: flex;
  align-items: center;
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.page-header h1 {
  color: var(--text-color);
  margin: 0;
}

.back-link {
  color: var(--primary-color);
  text-decoration: none;
  font-weight: bold;
  font-size: 16px;
}

.details-grid {
  display: grid;
  grid-template-columns: 1fr 1.5fr;
  gap: 2rem;
  align-items: start;
}

.details-panel, .interactions-panel {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  padding: 1.5rem 2rem;
  border-radius: 12px;
}

.detail-item {
  margin-bottom: 1.2rem;
  color: var(--text-color);
  font-size: 14px;
}

.detail-item strong {
  display: block;
  color: var(--text-color-muted);
  font-size: 12px;
  margin-bottom: 4px;
}

.right-column {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.interactions-panel h3 {
  margin-top: 0;
  color: var(--text-color);
}

.interaction-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.interaction-item {
  border-bottom: 1px solid var(--ui-border);
  padding: 1rem 0;
}

.interaction-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 0.5rem;
  color: var(--text-color);
}

.interaction-date {
  font-size: 12px;
  color: var(--text-color-muted);
}

.interaction-notes {
  margin: 0;
  color: var(--text-color);
  white-space: pre-wrap;
}

.status-badge {
  padding: 5px 12px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: bold;
  color: #fff;
}

.status-lead { background-color: #007bff; }
.status-opportunity { background-color: #ffc107; color: #333; }
.status-converted { background-color: #28a745; }
</style>
