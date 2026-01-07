<template>
  <div class="lead-card">
    <div class="lead-info">
      <strong>{{ lead.name }}</strong>
      <p class="muted">{{ lead.email }}</p>
      <p class="muted responsible" v-if="lead.responsibleName">
        <i class="fas fa-user"></i> {{ lead.responsibleName }}
      </p>
    </div>

    <!-- ✅ Botão de editar (somente gestor/admin) -->
    <button
      class="edit-btn"
      @click.stop="$emit('edit', lead)"
      v-can="'gestor'"
    >
      ✏️
    </button>
  </div>
</template>

<script setup>
defineProps({
  lead: Object
})

defineEmits(['edit'])
</script>

<style scoped>
.lead-card {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 8px;
  padding: 0.75rem;
  margin-bottom: 0.5rem;
  cursor: grab;
  transition: 0.2s;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.lead-card:hover {
  background-color: var(--ui-hover);
}

.lead-info {
  display: flex;
  flex-direction: column;
}

.responsible {
  margin-top: 0.5rem;
  font-size: 0.8rem;
  display: flex;
  align-items: center;
  gap: 0.25rem;
}

.muted {
  color: var(--text-color-muted);
  font-size: 0.85rem;
}

/* ✅ Botão de editar */
.edit-btn {
  background: transparent;
  border: none;
  cursor: pointer;
  font-size: 1rem;
  opacity: 0.7;
  transition: 0.2s;
}

.edit-btn:hover {
  opacity: 1;
}
</style>
