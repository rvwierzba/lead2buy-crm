<template>
  <form class="form" @submit.prevent="save">
    <BaseInput label="Título" v-model="form.title" />

    <label class="label">Data de vencimento</label>
    <input type="date" v-model="form.dueDate" class="input" />

    <label class="label">Status</label>
    <select v-model="form.status" class="input">
      <option value="pendente">Pendente</option>
      <option value="concluida">Concluída</option>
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
import { useTaskStore } from '@/stores/taskStore'
import { useModalStore } from '@/stores/modalStore'
import { notifySuccess, notifyError } from '@/utils/toast'

const props = defineProps({
  task: Object
})

const taskStore = useTaskStore()
const modal = useModalStore()

const form = reactive({
  title: props.task.title,
  dueDate: props.task.dueDate ? props.task.dueDate.split('T')[0] : '',
  status: props.task.status
})

async function save() {
  try {
    await taskStore.updateTask(props.task.id, { ...form })
    notifySuccess('Tarefa atualizada com sucesso')
    modal.close()
  } catch (err) {
    notifyError('Erro ao atualizar tarefa')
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

.input {
  padding: 0.45rem 0.6rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}
</style>
