<template>
  <div class="modal-backdrop" @click.self="close">
    <div class="modal">
      <h3>{{ isEdit ? 'Editar Proposta' : 'Nova Proposta' }}</h3>

      <div class="form">
        <label>Valor (R$)</label>
        <input type="number" v-model="form.amount" />

        <label>Descrição</label>
        <textarea v-model="form.description"></textarea>

        <label>Validade</label>
        <input type="date" v-model="form.validUntil" />

        <label>Status</label>
        <select v-model="form.status">
          <option value="PENDING">Pendente</option>
          <option value="SENT">Enviada</option>
          <option value="ACCEPTED">Aprovada</option>
          <option value="REJECTED">Recusada</option>
        </select>
      </div>

      <div class="actions">
        <button class="cancel" @click="close">Cancelar</button>
        <button class="save" @click="save" :disabled="saving">
          {{ saving ? 'Salvando...' : 'Salvar' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import api from '@/services/apiService'

const props = defineProps({
  proposal: { type: Object, default: null },
  leadId: { type: Number, required: true },
})

const emit = defineEmits(['close', 'saved'])

const saving = ref(false)

const form = ref({
  amount: '',
  description: '',
  validUntil: '',
  status: 'PENDING',
})

const isEdit = computed(() => !!props.proposal)

watch(
  () => props.proposal,
  (p) => {
    if (p) {
      form.value = {
        amount: p.amount,
        description: p.description,
        validUntil: p.validUntil?.slice(0, 10) || '',
        status: p.status,
      }
    } else {
      form.value = {
        amount: '',
        description: '',
        validUntil: '',
        status: 'PENDING',
      }
    }
  },
  { immediate: true },
)

function close() {
  emit('close')
}

async function save() {
  saving.value = true

  try {
    if (isEdit.value) {
      await api.put(`/proposals/${props.proposal.id}`, {
        ...form.value,
        leadId: props.leadId,
      })
    } else {
      await api.post(`/leads/${props.leadId}/proposals`, {
        ...form.value,
      })
    }

    emit('saved')
    emit('close')
  } catch (err) {
    console.error('Erro ao salvar proposta', err)
  } finally {
    saving.value = false
  }
}
</script>

<style scoped>
.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 50;
}

.modal {
  background: #fff;
  padding: 1.25rem;
  border-radius: 8px;
  width: 420px;
  max-width: 95%;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.form {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  margin-top: 1rem;
}

input,
textarea,
select {
  width: 100%;
  padding: 0.45rem;
  border: 1px solid var(--ui-border);
  border-radius: 6px;
}

textarea {
  min-height: 80px;
}

.actions {
  margin-top: 1.25rem;
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

button {
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  border: none;
  cursor: pointer;
}

.cancel {
  background: #e5e7eb;
}

.save {
  background: var(--primary-color);
  color: #fff;
}
</style>
