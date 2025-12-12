<template>
  <div class="contact-list">

    <table class="contact-table">
      <thead>
        <tr>
          <th>Nome</th>
          <th>Email</th>
          <th>Status</th>
          <th class="actions-col">Ações</th>
        </tr>
      </thead>

      <tbody>
        <tr
          v-for="contact in contacts"
          :key="contact.id"
          class="contact-row"
        >
          <td>{{ contact.name }}</td>
          <td>{{ contact.email || "—" }}</td>
          <td>
            <span class="status-tag" :class="contact.status.toLowerCase()">
              {{ contact.status }}
            </span>
          </td>

          <td class="actions">
            <button
              class="btn edit-btn"
              @click="$emit('open-edit-modal', contact)"
            >
              ✏️ Editar
            </button>

            <button
              class="btn delete-btn"
              @click="$emit('contact-deleted', contact.id)"
            >
              🗑️ Excluir
            </button>
          </td>
        </tr>

        <!-- ✅ Caso não haja contatos -->
        <tr v-if="contacts.length === 0">
          <td colspan="4" class="empty-state">
            Nenhum contato encontrado.
          </td>
        </tr>
      </tbody>
    </table>

  </div>
</template>

<script setup>
defineProps({
  contacts: {
    type: Array,
    required: true
  }
});

defineEmits(["contact-deleted", "open-edit-modal"]);
</script>

<style scoped>
.contact-list {
  width: 100%;
  overflow-x: auto;
}

.contact-table {
  width: 100%;
  border-collapse: collapse;
  background: var(--ui-bg);
  border-radius: 10px;
  overflow: hidden;
}

.contact-table th,
.contact-table td {
  padding: 12px 14px;
  border-bottom: 1px solid var(--ui-border);
  text-align: left;
  color: var(--text-color);
}

.contact-table th {
  background-color: var(--bg-color);
  font-weight: 700;
}

.actions-col {
  width: 160px;
}

.contact-row:hover {
  background-color: var(--color-background-soft);
}

.actions {
  display: flex;
  gap: 8px;
}

.btn {
  padding: 6px 12px;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
  color: white;
  transition: 0.2s ease;
}

.edit-btn {
  background-color: var(--primary-color);
}
.edit-btn:hover {
  background-color: #3A378A;
}

.delete-btn {
  background-color: #d9534f;
}
.delete-btn:hover {
  background-color: #c9302c;
}

.status-tag {
  padding: 4px 10px;
  border-radius: 6px;
  font-size: 0.85rem;
  font-weight: 600;
  text-transform: capitalize;
}

.status-tag.lead {
  background-color: #3498db33;
  color: #2980b9;
}

.status-tag.oportunidade {
  background-color: #f1c40f33;
  color: #d4ac0d;
}

.status-tag.convertido {
  background-color: #2ecc7133;
  color: #27ae60;
}

.empty-state {
  text-align: center;
  padding: 20px;
  color: var(--text-color-muted);
  font-style: italic;
}
</style>
