<template>
  <div class="lead-list">

    <table class="lead-table">
      <thead>
        <tr>
          <th>Nome</th>
          <th>Email</th>
          <th>Telefone</th>
          <th>Status</th>
          <th class="actions-col">Ações</th>
        </tr>
      </thead>

      <tbody>
        <tr
          v-for="lead in leads"
          :key="lead.id"
          class="lead-row"
        >
          <td>{{ lead.name }}</td>
          <td>{{ lead.email || "—" }}</td>
          <td>{{ lead.phone || "—" }}</td>

          <td>
            <span class="status-tag" :class="lead.status?.toLowerCase()">
              {{ lead.status || "—" }}
            </span>
          </td>

          <td class="actions">
            <button
              class="btn edit-btn"
              @click="$emit('open-edit-modal', lead)"
            >
              ✏️ Editar
            </button>

            <button
              class="btn delete-btn"
              @click="$emit('lead-deleted', lead.id)"
            >
              🗑️ Excluir
            </button>
          </td>
        </tr>

        <!-- ✅ Caso não haja leads -->
        <tr v-if="leads.length === 0">
          <td colspan="5" class="empty-state">
            Nenhum lead encontrado.
          </td>
        </tr>
      </tbody>
    </table>

  </div>
</template>

<script setup>
defineProps({
  leads: {
    type: Array,
    required: true
  }
});

defineEmits(["lead-deleted", "open-edit-modal"]);
</script>

<style scoped>
.lead-list {
  width: 100%;
  overflow-x: auto;
}

.lead-table {
  width: 100%;
  border-collapse: collapse;
  background: var(--ui-bg);
  border-radius: 10px;
  overflow: hidden;
}

.lead-table th,
.lead-table td {
  padding: 12px 14px;
  border-bottom: 1px solid var(--ui-border);
  text-align: left;
  color: var(--text-color);
}

.lead-table th {
  background-color: var(--bg-color);
  font-weight: 700;
}

.actions-col {
  width: 160px;
}

.lead-row:hover {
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
