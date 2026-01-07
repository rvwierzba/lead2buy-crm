<template>
  <form @submit.prevent="finish">
    <div class="form-group">
      <label class="label">Status</label>
      <select v-model="form.status" class="select">
        <option value="0">Novo</option>
        <option value="1">Contato</option>
        <option value="2">Oportunidade</option>
        <option value="3">FollowUp</option>
        <option value="5">Perdido</option>
      </select>
    </div>

    <div class="form-group">
      <label class="label">Temperatura</label>
      <select v-model="form.temperature" class="select">
        <option :value="null">Sem temperatura</option>
        <option value="0">Frio</option>
        <option value="1">Morno</option>
        <option value="2">Quente</option>
      </select>
    </div>

    <div class="form-group">
      <label class="label">Responsável</label>
       <select v-model="form.responsibleUserId" class="select">
        <option :value="null">Sem responsável</option>
        <option v-for="user in users" :key="user.id" :value="user.id">{{ user.fullName }}</option>
      </select>
    </div>

    <BaseButton full variant="primary" type="submit">
      Finalizar
    </BaseButton>
  </form>
</template>

<script setup>
import { reactive, onMounted, ref } from 'vue'
import { useUserStore } from '@/stores/userStore'
import BaseButton from '@/components/base/BaseButton.vue'

const emit = defineEmits(['finish'])
const userStore = useUserStore()
const users = ref([])

const form = reactive({
  status: 0, // Novo
  temperature: null,
  responsibleUserId: null
})

onMounted(async () => {
    await userStore.fetchUsers()
    users.value = userStore.users
})

function finish() {
  emit('finish', { ...form })
}
</script>

<style scoped>
.form-group {
    margin-bottom: 1rem;
}
.label {
  font-size: 0.85rem;
  color: var(--text-color-muted);
  display: block;
  margin-bottom: 0.25rem;
}
.select {
  width: 100%;
  padding: 0.5rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}
</style>
