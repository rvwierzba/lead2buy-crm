<template>
  <div class="contact-list">
    <table>
      <thead>
        <tr>
          <th>Nome</th>
          <th>Email</th>
          <th>Status</th>
          <th>Ações</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="contact in contacts" :key="contact.id">
          <td>{{ contact.name }}</td>
          <td>{{ contact.email }}</td>
          <td>{{ contact.status }}</td>
          <td>
            <button @click="$emit('open-edit-modal', contact)">✏️ Editar</button>
            <button @click="$emit('contact-deleted', contact.id)">🗑️ Excluir</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
defineProps({
  contacts: Array
});
defineEmits(['contact-deleted', 'open-edit-modal']);
</script>

<style scoped>
.contact-list table {
  width: 100%;
  border-collapse: collapse;
}
.contact-list th,
.contact-list td {
  padding: 12px;
  border-bottom: 1px solid var(--ui-border);
  text-align: left;
}
.contact-list th {
  background-color: var(--ui-bg);
  color: var(--text-color);
}
.contact-list button {
  margin-right: 8px;
  padding: 6px 10px;
  border: none;
  border-radius: 6px;
  background-color: var(--primary-color);
  color: white;
  cursor: pointer;
}
.contact-list button:hover {
  background-color: #3A378A;
}
</style>
