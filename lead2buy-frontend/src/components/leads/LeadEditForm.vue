<template>
  <form class="form" @submit.prevent="save">
    <BaseInput label="Nome" v-model="form.name" />
    <BaseInput label="Email" v-model="form.email" type="email" />
    <BaseInput label="Telefone" v-model="form.phone" />
    <BaseInput label="Empresa" v-model="form.company" />

    <label class="label">Status</label>
    <select v-model="form.status" class="select">
      <option value="0">Novo</option>
      <option value="1">Contato</option>
      <option value="2">Oportunidade</option>
      <option value="3">FollowUp</option>
      <option value="5">Perdido</option>
    </select>

    <BaseButton full variant="primary" type="submit">
      Salvar alterações
    </BaseButton>
  </form>
</template>

<script setup>
import { reactive } from 'vue'
import BaseInput from '@/components/base/BaseInput.vue'
import BaseButton from '@/components/base/BaseButton.vue'
import { useLeadStore } from '@/stores/leadStore'
import { useModalStore } from '@/stores/modalStore'
import { notifySuccess, notifyError } from '@/utils/toast'

const props = defineProps({
  lead: Object
})

const leadStore = useLeadStore()
const modal = useModalStore()

const form = reactive({
  name: props.lead.name,
  email: props.lead.email,
  phone: props.lead.phone,
  company: props.lead.company,
  status: props.lead.status
})

async function save() {
  try {
    await leadStore.updateLead(props.lead.id, { ...form })
    notifySuccess('Lead atualizado com sucesso')
    modal.close()
  } catch (err) {
    notifyError('Erro ao atualizar lead')
  }
}
</script>

<style scoped>
.form {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.label {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}

.select {
  padding: 0.5rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}
</style>
