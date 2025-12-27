<template>
  <div class="filters">
    <input v-model="filters.period" placeholder="Período (ex: 2025-01)" />

    <input v-model="filters.userId" placeholder="UserId (opcional)" />

    <select v-model="filters.type">
      <option value="">Tipo</option>
      <option value="Individual">Individual</option>
      <option value="Team">Team</option>
    </select>

    <select v-model="filters.action">
      <option value="">Ação</option>
      <option value="create">Create</option>
      <option value="update">Update</option>
      <option value="delete">Delete</option>
    </select>

    <button @click="$emit('apply', filters)">Filtrar</button>
  </div>
</template>

<script setup>
import { reactive } from "vue";

const filters = reactive({
  period: "",
  userId: "",
  type: "",
  action: "",
});
</script>

<style scoped>
.filters {
  display: flex;
  gap: 10px;
  margin-bottom: 20px;
}
</style>
