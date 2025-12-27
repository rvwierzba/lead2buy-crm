<template>
  <div class="modal-body">
    <h3>{{ event ? 'Editar Evento' : 'Novo Evento' }}</h3>

    <div class="form">
      <label>Título</label>
      <input v-model="form.title" type="text" />

      <label>Data</label>
      <input v-model="form.date" type="date" />

      <label>Descrição</label>
      <textarea v-model="form.description"></textarea>
    </div>

    <div class="actions">
      <button class="btn" @click="save">Salvar</button>

      <button
        v-if="event"
        class="btn-danger"
        @click="remove"
      >
        Excluir
      </button>
    </div>
  </div>
</template>

<script setup>
import { reactive, onMounted } from 'vue'
import { useCalendarStore } from '@/stores/calendarStore'

const props = defineProps({
  event: Object,
  date: String
})

const emit = defineEmits(['saved', 'deleted'])

const calendar = useCalendarStore()

const form = reactive({
  title: '',
  date: '',
  description: ''
})

onMounted(() => {
  if (props.event) {
    Object.assign(form, props.event)
  } else if (props.date) {
    form.date = props.date
  }
})

async function save() {
  if (props.event) {
    await calendar.updateEvent(props.event.id, form)
  } else {
    await calendar.createEvent(form)
  }
  emit('saved')
}

async function remove() {
  await calendar.deleteEvent(props.event.id)
  emit('deleted')
}
</script>

<style scoped>
.modal-body {
  padding: 1rem;
}

.form {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

input,
textarea {
  padding: 0.5rem;
  border: 1px solid var(--ui-border);
  border-radius: 6px;
}

.actions {
  margin-top: 1rem;
  display: flex;
  gap: 0.5rem;
}

.btn {
  background: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-danger {
  background: #c0392b;
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}
</style>
