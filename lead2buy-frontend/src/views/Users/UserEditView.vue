<template>
  <div>
    <h1>Editar Usuário</h1>

    <form @submit.prevent="save">
      <div>
        <label>Nome</label>
        <input v-model="form.fullName" required />
      </div>

      <div>
        <label>Função</label>
        <select v-model="form.role">
          <option value="Admin">Admin</option>
          <option value="User">User</option>
        </select>
      </div>

      <div>
        <label>Ativo</label>
        <input type="checkbox" v-model="form.isActive" />
      </div>

      <button class="btn-primary">Salvar</button>
    </form>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useUserStore } from '@/stores/userStore'

const route = useRoute()
const router = useRouter()
const store = useUserStore()

const form = ref({
  fullName: '',
  role: 'User',
  isActive: true,
})

onMounted(async () => {
  await store.loadUsers()
  const user = store.users.find((u) => u.id === route.params.id)
  Object.assign(form.value, user)
})

async function save() {
  await store.updateUser(route.params.id, form.value)
  router.push('/admin/users')
}
</script>
