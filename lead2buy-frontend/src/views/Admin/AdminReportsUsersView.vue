<template>
  <div>
    <h3>Relatório de Usuários</h3>

    <div v-if="loading" class="loading">Carregando...</div>
    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="!loading" class="card">
      <ul class="list">
        <li v-for="u in users" :key="u.id">
          <strong>{{ u.name }}</strong> — {{ u.email }} ({{ u.role }})
        </li>
        <li v-if="users.length === 0" class="empty">Nenhum usuário encontrado.</li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { adminApi } from '@/api'

const users = ref([])
const loading = ref(false)
const error = ref(null)

onMounted(async () => {
  loading.value = true
  try {
    const { data } = await adminApi.getUsers()
    users.value = data
  } catch (err) {
    error.value = 'Erro ao carregar usuários.'
  } finally {
    loading.value = false
  }
})
</script>

<style scoped>
.list {
  list-style: none;
  padding: 0;
  margin: 0;
}
.empty {
  color: var(--text-color-muted);
}
</style>
