<template>
  <DefaultLayout>
    <div class="page-header">
      <h2>Network</h2>

      <div class="actions">
        <input
          v-model="search"
          type="text"
          placeholder="Buscar contato..."
          class="input"
        />
        <button class="btn" @click="openCreate">
          + Novo Contato
        </button>
      </div>
    </div>

    <div v-if="networkStore.loading" class="loading">
      Carregando contatos...
    </div>

    <div v-if="networkStore.error" class="error">
      {{ networkStore.error }}
    </div>

    <div v-if="!networkStore.loading" class="card">
      <table class="table">
        <thead>
          <tr>
            <th>Nome</th>
            <th>Empresa</th>
            <th>Email</th>
            <th></th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="c in filteredContacts" :key="c.id">
            <td>{{ c.name }}</td>
            <td>{{ c.company }}</td>
            <td>{{ c.email }}</td>
            <td>
              <button class="btn-small-outline" @click="remove(c.id)">
                Excluir
              </button>
            </td>
          </tr>

          <tr v-if="filteredContacts.length === 0">
            <td colspan="4" class="empty">Nenhum contato encontrado.</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- modal simples usando v-if -->
    <div v-if="showCreate" class="modal-backdrop">
      <div class="modal">
        <h3>Novo contato</h3>

        <div class="form">
          <input v-model="form.name" class="input" placeholder="Nome" />
          <input v-model="form.company" class="input" placeholder="Empresa" />
          <input v-model="form.email" class="input" placeholder="Email" />
        </div>

        <div class="modal-actions">
          <button class="btn" @click="save">Salvar</button>
          <button class="btn-secondary" @click="closeCreate">Cancelar</button>
        </div>
      </div>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import { useNetworkStore } from '@/stores/networkStore'

const networkStore = useNetworkStore()

const search = ref('')
const showCreate = ref(false)
const form = ref({
  name: '',
  company: '',
  email: ''
})

onMounted(() => {
  networkStore.fetchContacts()
})

const filteredContacts = computed(() => {
  if (!search.value) return networkStore.contacts
  const s = search.value.toLowerCase()
  return networkStore.contacts.filter(
    (c) =>
      c.name?.toLowerCase().includes(s) ||
      c.company?.toLowerCase().includes(s) ||
      c.email?.toLowerCase().includes(s)
  )
})

function openCreate() {
  showCreate.value = true
}

function closeCreate() {
  showCreate.value = false
  form.value = { name: '', company: '', email: '' }
}

async function save() {
  if (!form.value.name) return
  await networkStore.createContact({ ...form.value })
  closeCreate()
}

async function remove(id) {
  if (!confirm('Deseja mesmo excluir este contato?')) return
  await networkStore.deleteContact(id)
}
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.25rem;
}

.actions {
  display: flex;
  gap: 0.5rem;
}

.input {
  padding: 0.45rem 0.6rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}

.btn {
  background-color: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.5rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-secondary {
  background-color: transparent;
  border: 1px solid var(--ui-border);
  padding: 0.4rem 0.8rem;
  border-radius: 6px;
  cursor: pointer;
}

.btn-small-outline {
  padding: 0.3rem 0.7rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: transparent;
  cursor: pointer;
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

.loading {
  padding: 1rem;
}

.error {
  padding: 1rem;
  color: red;
}

/* modal bem simples */
.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.4);
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal {
  background-color: var(--ui-bg);
  border-radius: 10px;
  padding: 1.25rem;
  border: 1px solid var(--ui-border);
  width: 100%;
  max-width: 400px;
}

.form {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  margin: 0.75rem 0;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
}
</style>
