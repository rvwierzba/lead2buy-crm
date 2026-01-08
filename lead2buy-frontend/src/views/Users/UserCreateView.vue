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
        <label>Confirmar Senha</label>
        <input v-model="form.confirmPassword" type="password" required />
      </div>

      <div>
        <label>Função</label>
        <select v-model="form.isAdmin">
          <option :value="false">Usuário</option>
          <option :value="true">Administrador</option>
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
import { useAuthStore } from '@/stores/authStore'

const router = useRouter()
const store = useUserStore()
const auth = useAuthStore()

const form = ref({
  fullName: '',
  email: '',
  password: '',
  confirmPassword: '',
  companyName: auth.user.companyName, // pega automaticamente a empresa do admin logado
  isAdmin: false,
})

async function save() {
  await store.createUser(form.value)
  router.push('/admin/users')
}
</script>
