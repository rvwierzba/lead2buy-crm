<template>
  <div>
    <h2>Usuários</h2>

    <div v-if="loading" class="loading">Carregando usuários...</div>
    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="!loading" class="card">
      <table class="table">
        <thead>
          <tr>
            <th>Email</th>
            <th>Nome</th>
            <th>Perfil</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in users" :key="u.id">
            <td>{{ u.email }}</td>
            <td>{{ u.name }}</td>
            <td>{{ u.role }}</td>
            <td>
              <button class="btn-danger-small" @click="remove(u.id)">
                Excluir
              </button>
            </td>
          </tr>
          <tr v-if="users.length === 0">
            <td colspan="4" class="empty">Nenhum usuário encontrado.</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { adminApi } from '@/api'

const users = ref([])
const loading = ref(false)
const error = ref(null)

onMounted(() => {
  load()
})

async function load() {
  loading.value = true
  error.value = null
  try {
    const { data } = await adminApi.getUsers()
    users.value = data
  } catch (err) {
    console.error(err)
    error.value = 'Não foi possível carregar os usuários.'
  } finally {
    loading.value = false
  }
}

async function remove(id) {
  if (!confirm('Deseja mesmo excluir este usuário?')) return
  await adminApi.deleteUser(id)
  users.value = users.value.filter((u) => u.id !== id)
}
</script>

<style scoped>
.loading {
  padding: 1rem;
}
.error {
  padding: 1rem;
  color: red;
}
.table {
  width: 100%;
  border-collapse: collapse;
}
.table th,
.table td {
  padding: 0.7rem;
  border-bottom: 1px solid var(--ui-border);
}
.empty {
  text-align: center;
  color: var(--text-color-muted);
}
.btn-danger-small {
  padding: 0.3rem 0.7rem;
  border-radius: 6px;
  border: none;
  cursor: pointer;
  background-color: #c0392b;
  color: #fff;
}
</style>
