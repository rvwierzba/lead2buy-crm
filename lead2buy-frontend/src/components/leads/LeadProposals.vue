<template>
  <div class="proposals-box">
    <h3>Propostas</h3>

    <div v-if="loading" class="loading">Carregando propostas...</div>

    <div v-else-if="proposals.length === 0" class="empty">
      Nenhuma proposta cadastrada.
    </div>

    <div v-else class="proposal-list">
      <div
        v-for="p in proposals"
        :key="p.id"
        class="proposal-item"
        @click="toggle(p.id)"
      >
        <div class="header">
          <strong>Proposta #{{ p.id }}</strong>
          <span class="status" :class="p.status.toLowerCase()">
            {{ statusLabel(p.status) }}
          </span>
        </div>

        <div class="summary">
          <span>Valor: <strong>R$ {{ format(p.amount) }}</strong></span>
          <span>Criada em: {{ formatDate(p.createdAt) }}</span>
        </div>

        <transition name="fade">
          <div v-if="openId === p.id" class="details">
            <p><strong>Descrição:</strong> {{ p.description || '—' }}</p>
            <p><strong>Validade:</strong> {{ formatDate(p.validUntil) }}</p>
            <p><strong>Responsável:</strong> {{ p.ownerName }}</p>

            <div class="actions">
              <button @click.stop="download(p.id)">Baixar PDF</button>
              <button @click.stop="openEditor(p)">Editar</button>
            </div>
          </div>
        </transition>
      </div>
    </div>

    <ProposalEditor
      v-if="showEditor"
      :proposal="selected"
      :leadId="leadId"
      @close="showEditor = false"
      @saved="reload"
    />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import api from '@/services/apiService'
import ProposalEditor from './ProposalEditor.vue'

const props = defineProps({
  leadId: { type: Number, required: true }
})

const proposals = ref([])
const loading = ref(true)
const openId = ref(null)

const showEditor = ref(false)
const selected = ref(null)

function toggle(id) {
  openId.value = openId.value === id ? null : id
}

function statusLabel(status) {
  const map = {
    PENDING: 'Pendente',
    SENT: 'Enviada',
    ACCEPTED: 'Aprovada',
    REJECTED: 'Recusada'
  }
  return map[status] || status
}

function format(value) {
  return Number(value).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

function formatDate(date) {
  if (!date) return '—'
  return new Date(date).toLocaleDateString('pt-BR')
}

async function reload() {
  loading.value = true
  const res = await api.get(`/leads/${props.leadId}/proposals`)
  proposals.value = res.data
  loading.value = false
}

function openEditor(p) {
  selected.value = p
  showEditor.value = true
}

async function download(id) {
  const res = await api.get(`/proposals/${id}/pdf`, {
    responseType: 'blob'
  })

  const url = URL.createObjectURL(res.data)
  const a = document.createElement('a')
  a.href = url
  a.download = `proposta-${id}.pdf`
  a.click()
  URL.revokeObjectURL(url)
}

onMounted(() => {
  reload()
})
</script>

<style scoped>
.proposals-box {
  background: #fff;
  padding: 1rem;
  border-radius: 8px;
}

.proposal-item {
  border: 1px solid var(--ui-border);
  padding: 0.75rem;
  border-radius: 6px;
  margin-bottom: 0.75rem;
  cursor: pointer;
}

.header {
  display: flex;
  justify-content: space-between;
}

.status {
  padding: 2px 6px;
  border-radius: 4px;
  font-size: 0.75rem;
  color: #fff;
}

.status.pending { background: #f59e0b; }
.status.sent { background: #3b82f6; }
.status.accepted { background: #16a34a; }
.status.rejected { background: #dc2626; }

.summary {
  margin-top: 0.5rem;
  font-size: 0.9rem;
  display: flex;
  justify-content: space-between;
}

.details {
  margin-top: 0.75rem;
  background: #f9fafb;
  padding: 0.75rem;
  border-radius: 6px;
}

.actions {
  margin-top: 0.75rem;
  display: flex;
  gap: 0.5rem;
}

button {
  padding: 0.4rem 0.8rem;
  border-radius: 4px;
  border: 1px solid var(--ui-border);
  background: var(--ui-bg);
  cursor: pointer;
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
