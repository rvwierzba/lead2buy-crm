<template>
  <div>
    <h1>Usuários da Empresa</h1>

    <button @click="goCreate" class="btn-primary">Novo Usuário</button>

    <table class="table">
      <thead>
        <tr>
          <th>Nome</th>
          <th>Email</th>
          <th>Função</th>
          <th>Ativo</th>
          <th>Ações</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="u in users" :key="u.id">
          <td>{{ u.fullName }}</td>
          <td>{{ u.email }}</td>
          <td>{{ u.role }}</td>
          <td>{{ u.isActive ? 'Sim' : 'Não' }}</td>
          <td>
            <button @click="edit(u.id)">Editar</button>
          </td>
        </tr>
      </tbody>
    </table>

  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/stores/userStore'

const router = useRouter()
const store = useUserStore()

const users = store.users

onMounted(() => {
  store.loadUsers()
})

function goCreate() {
  router.push('/admin/users/create')
}

function edit(id) {
  router.push(`/admin/users/${id}`)
}
</script>
