<template>
  <div>
    <h1>Novo Usuário</h1>

    <form @submit.prevent="save">
      <div>
        <label>Nome</label>
        <input v-model="form.fullName" required />
      </div>

      <div>
        <label>Email</label>
        <input v-model="form.email" required />
      </div>

      <div>
        <label>Senha</label>
        <input v-model="form.password" type="password" required />
      </div>

      <div>
        <label>Função</label>
        <select v-model="form.role">
          <option value="Admin">Admin</option>
          <option value="User">User</option>
        </select>
      </div>

      <button class="btn-primary">Salvar</button>
    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/stores/userStore'

const router = useRouter()
const store = useUserStore()

const form = ref({
  fullName: '',
  email: '',
  password: '',
  role: 'User'
})

async function save() {
  await store.createUser(form.value)
  router.push('/admin/users')
}
</script>
