<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Lead</h2>

      <button class="btn-secondary" @click="goBack">Voltar</button>
    </div>

    <div v-if="leadStore.loading" class="loading">
      Carregando lead...
    </div>

    <div v-if="leadStore.error" class="error">
      {{ leadStore.error }}
    </div>

    <div v-if="lead" class="grid">
      <!-- ✅ Coluna da esquerda: dados do lead -->
      <div class="card">
        <h3>Dados do Lead</h3>
        <p><strong>Nome:</strong> {{ lead.name }}</p>
        <p><strong>Email:</strong> {{ lead.email }}</p>
        <p><strong>Status:</strong> {{ formatStatus(lead.status) }}</p>
        <p><strong>Criado em:</strong> {{ formatDate(lead.createdAt) }}</p>

        <div class="actions">
          <button class="btn" @click="onEdit" v-can="'gestor'">Editar</button>
          <button class="btn-danger" @click="onDelete" v-can="'admin'">Excluir</button>
        </div>
      </div>

      <!-- ✅ Coluna da direita: tabs (Tarefas / Histórico / Arquivos / Propostas) -->
      <div class="card">
        <div class="tabs-header">
          <button
            class="tab-btn"
            :class="{ 'tab-btn--active': activeTab === 'tasks' }"
            @click="activeTab = 'tasks'"
          >
            Tarefas
          </button>

          <button
            class="tab-btn"
            :class="{ 'tab-btn--active': activeTab === 'history' }"
            @click="activeTab = 'history'"
          >
            Histórico
          </button>

          <button
            class="tab-btn"
            :class="{ 'tab-btn--active': activeTab === 'files' }"
            @click="activeTab = 'files'"
          >
            Arquivos
          </button>

          <button
            class="tab-btn"
            :class="{ 'tab-btn--active': activeTab === 'proposals' }"
            @click="activeTab = 'proposals'"
          >
            Propostas
          </button>
        </div>

        <!-- ✅ Aba TAREFAS -->
        <div v-if="activeTab === 'tasks'">
          <div class="task-form">
            <input
              v-model="taskTitle"
              type="text"
              placeholder="Título da tarefa"
              class="input"
              v-can="'vendedor'"
            />
            <input
              v-model="taskDueDate"
              type="date"
              class="input"
              v-can="'vendedor'"
            />

            <button class="btn-small" @click="createTaskHandler" v-can="'vendedor'">
              Adicionar
            </button>
          </div>

          <ul class="list">
            <li v-for="task in taskStore.tasks" :key="task.id" class="task-item">
              <div>
                <strong>{{ task.title }}</strong>
                <span class="muted">
                  — {{ task.dueDate ? formatDate(task.dueDate) : 'Sem data' }}
                </span>
              </div>

              <div class="task-actions">
                <button class="btn-small-outline" @click="editTask(task)" v-can="'vendedor'">
                  Editar
                </button>

                <button class="btn-small-outline" @click="deleteTaskHandler(task.id)" v-can="'gestor'">
                  Concluir
                </button>
              </div>
            </li>

            <li v-if="taskStore.tasks.length === 0" class="empty">
              Nenhuma tarefa para este lead.
            </li>
          </ul>
        </div>

        <!-- ✅ Aba HISTÓRICO -->
        <div v-else-if="activeTab === 'history'">
          <AuditTimeline :logs="auditStore.logs" :loading="auditStore.loading" />
        </div>

        <!-- ✅ Aba ARQUIVOS -->
        <div v-else-if="activeTab === 'files'">
          <LeadFiles />
        </div>

        <!-- ✅ Aba PROPOSTAS -->
        <div v-else>
          <LeadProposals />
        </div>
      </div>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { computed, onMounted, ref, h } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import { useLeadStore } from '@/stores/leadStore'
import { useTaskStore } from '@/stores/taskStore'
import { useModalStore } from '@/stores/modalStore'
import { useAuditStore } from '@/stores/auditStore'
import LeadEditModal from '@/components/leads/LeadEditModal.vue'
import TaskEditModal from '@/components/tasks/TaskEditModal.vue'
import AuditTimeline from '@/components/audit/AuditTimeline.vue'
import LeadFiles from '@/components/leads/LeadFiles.vue'
import LeadProposals from '@/components/leads/LeadProposals.vue'

const route = useRoute()
const router = useRouter()
const leadStore = useLeadStore()
const taskStore = useTaskStore()
const modal = useModalStore()
const auditStore = useAuditStore()

const taskTitle = ref('')
const taskDueDate = ref('')
const activeTab = ref('tasks')

const leadId = computed(() => route.params.id)
const lead = computed(() => leadStore.selectedLead)

onMounted(async () => {
  await leadStore.fetchLeadById(leadId.value)
  await taskStore.fetchTasksForLead(leadId.value)
  await auditStore.fetchLogsForLead(leadId.value)
})

function goBack() {
  router.push('/leads')
}

function onEdit() {
  modal.open({
    title: 'Editar Lead',
    content: () => h(LeadEditModal, { lead: lead.value })
  })
}

function editTask(task) {
  modal.open({
    title: 'Editar Tarefa',
    content: () => h(TaskEditModal, { task })
  })
}

async function onDelete() {
  if (!confirm('Tem certeza que deseja excluir este lead?')) return
  await leadStore.deleteLead(leadId.value)
  router.push('/leads')
}

async function createTaskHandler() {
  if (!taskTitle.value) return

  await taskStore.createTask({
    title: taskTitle.value,
    dueDate: taskDueDate.value || null,
    leadId: leadId.value
  })

  taskTitle.value = ''
  taskDueDate.value = ''
  await taskStore.fetchTasksForLead(leadId.value)
  await auditStore.fetchLogsForLead(leadId.value)
}

async function deleteTaskHandler(id) {
  await taskStore.deleteTask(id)
  await taskStore.fetchTasksForLead(leadId.value)
  await auditStore.fetchLogsForLead(leadId.value)
}

function formatDate(date) {
  if (!date) return '-'
  return new Date(date).toLocaleDateString('pt-BR')
}

function formatStatus(s) {
  const map = {
    novo: 'Novo',
    em_andamento: 'Em andamento',
    convertido: 'Convertido',
    perdido: 'Perdido'
  }
  return map[s] || s
}
</script>


<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.25rem;
}

.grid {
  display: grid;
  grid-template-columns: minmax(0, 1.4fr) minmax(0, 1.6fr);
  gap: 1rem;
}

.actions {
  margin-top: 1rem;
  display: flex;
  gap: 0.5rem;
}

.task-actions {
  display: flex;
  gap: 0.4rem;
}

.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-danger {
  background-color: #c0392b;
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-secondary {
  background-color: transparent;
  border: 1px solid var(--ui-border);
  padding: 0.35rem 0.8rem;
  border-radius: 6px;
  cursor: pointer;
}

.task-form {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 0.75rem;
}

.input {
  padding: 0.4rem 0.6rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}

.list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.task-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.35rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.muted {
  color: var(--text-color-muted);
  font-size: 0.85rem;
}

.btn-small,
.btn-small-outline {
  padding: 0.25rem 0.6rem;
  border-radius: 6px;
  font-size: 0.85rem;
  cursor: pointer;
}

.btn-small {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
}

.btn-small-outline {
  background-color: transparent;
  border: 1px solid var(--ui-border);
  color: var(--text-color);
}

.empty {
  padding: 0.5rem 0;
  color: var(--text-color-muted);
}

.loading {
  padding: 1rem;
}

.error {
  padding: 1rem;
  color: red;
}

/* ✅ Tabs */
.tabs-header {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 0.75rem;
  border-bottom: 1px solid var(--ui-border);
}

.tab-btn {
  background: transparent;
  border: none;
  padding: 0.4rem 0.6rem;
  cursor: pointer;
  font-size: 0.9rem;
  color: var(--text-color-muted);
  border-bottom: 2px solid transparent;
}

.tab-btn--active {
  color: var(--text-color);
  border-bottom-color: var(--primary-color);
  font-weight: 600;
}
</style>
