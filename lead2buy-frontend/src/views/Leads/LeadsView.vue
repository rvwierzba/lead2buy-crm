<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Leads</h2>

      <div class="actions">
        <input
          v-model="search"
          @input="onSearch"
          type="text"
          placeholder="Buscar lead..."
          class="input"
        />

        <select v-model="status" @change="onFilter" class="input">
          <option value="">Todos</option>
          <option value="0">Novo</option>
          <option value="1">Contato</option>
          <option value="2">Oportunidade</option>
          <option value="3">Follow-Up</option>
          <option value="4">Venda</option>
          <option value="5">Perdido</option>
        </select>

        <button class="btn-small-outline" @click="exportCsv">Exportar CSV</button>

        <!-- ✅ Criar Lead → gestor ou admin -->
        <button class="btn" @click="goToCreate" v-can="'gestor'">+ Novo Lead</button>
      </div>
    </div>

    <div v-if="leadStore.loading" class="loading">Carregando leads...</div>

    <div v-if="leadStore.error" class="error">
      {{ leadStore.error }}
    </div>

    <div v-if="!leadStore.loading" class="card">
      <table class="table">
        <thead>
          <tr>
            <th>Nome</th>
            <th>Email</th>
            <th>Status</th>
            <th>Criado em</th>
            <th></th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="lead in leadStore.leads" :key="lead.id">
            <td>{{ lead.name }}</td>
            <td>{{ lead.email }}</td>
            <td>{{ formatStatus(lead.status) }}</td>
            <td>{{ formatDate(lead.createdAt) }}</td>

            <td class="actions-cell">
              <!-- ✅ Abrir Lead → todos podem -->
              <button class="btn-small" @click="goToDetail(lead.id)">Abrir</button>

              <!-- ✅ Editar Lead → gestor ou admin -->
              <button class="btn-small-outline" @click="openEditModal(lead)" v-can="'gestor'">
                Editar
              </button>
            </td>
          </tr>

          <tr v-if="leadStore.leads.length === 0">
            <td colspan="5" class="empty">Nenhum lead encontrado.</td>
          </tr>
        </tbody>
      </table>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { ref, onMounted, h } from 'vue'
import { useRouter } from 'vue-router'
import { useLeadStore } from '@/stores/leadStore'
import { useModalStore } from '@/stores/modalStore'
import apiService from '@/services/apiService'
import LeadEditModal from '@/components/leads/LeadEditModal.vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'

const router = useRouter()
const leadStore = useLeadStore()
const modal = useModalStore()

const search = ref('')
const status = ref('')

onMounted(() => {
  leadStore.fetchLeads()
})

function onSearch() {
  leadStore.fetchLeads(search.value, status.value)
}

function onFilter() {
  leadStore.fetchLeads(search.value, status.value)
}

function goToDetail(id) {
  router.push(`/leads/${id}`)
}

function goToCreate() {
  router.push('/leads/novo')
}

async function exportCsv() {
  try {
    const res = await apiService.exportLeads()
    const url = window.URL.createObjectURL(new Blob([res.data]))
    const link = document.createElement('a')
    link.href = url
    link.setAttribute('download', 'leads.csv')
    document.body.appendChild(link)
    link.click()
    link.remove()
  } catch (err) {
    console.error('Erro ao exportar leads:', err)
  }
}

/* ✅ Abrir modal de edição */
function openEditModal(lead) {
  modal.open({
    title: 'Editar Lead',
    content: () => h(LeadEditModal, { lead }),
  })
}

function formatDate(date) {
  if (!date) return '-'
  return new Date(date).toLocaleDateString('pt-BR')
}

function formatStatus(s) {
  const map = {
    0: 'Novo',
    1: 'Contato',
    2: 'Oportunidade',
    3: 'Follow-Up',
    4: 'Venda',
    5: 'Perdido',
    Novo: 'Novo',
    Contato: 'Contato',
    Oportunidade: 'Oportunidade',
    FollowUp: 'Follow-Up',
    Venda: 'Venda',
    Perdido: 'Perdido',
  }
  return map[s] ?? s
}
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.25rem;
}

.actions {
  display: flex;
  gap: 0.5rem;
}

.input {
  padding: 0.45rem 0.6rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}

.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.55rem 1rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-small {
  padding: 0.35rem 0.6rem;
  border-radius: 6px;
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  cursor: pointer;
}

.btn-small-outline {
  padding: 0.35rem 0.6rem;
  border-radius: 6px;
  background-color: transparent;
  border: 1px solid var(--ui-border);
  color: var(--text-color);
  cursor: pointer;
}

.actions-cell {
  display: flex;
  gap: 0.4rem;
}

.table {
  width: 100%;
  border-collapse: collapse;
}

.table th {
  text-align: left;
  padding: 0.75rem;
  border-bottom: 1px solid var(--ui-border);
}

.table td {
  padding: 0.75rem;
  border-bottom: 1px solid var(--ui-border);
}

.empty {
  text-align: center;
  padding: 1rem;
  color: var(--text-color-muted);
}

.loading {
  padding: 1rem;
}

.error {
  padding: 1rem;
  color: red;
}
</style>
