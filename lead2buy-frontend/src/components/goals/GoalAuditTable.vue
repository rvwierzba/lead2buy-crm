<template>
  <table class="audit-table">
    <thead>
      <tr>
        <th>Data</th>
        <th>Ação</th>
        <th>Tipo</th>
        <th>Usuário</th>
        <th>Antes</th>
        <th>Depois</th>
      </tr>
    </thead>

    <tbody>
      <tr v-for="audit in audits" :key="audit.id">
        <td>{{ formatDate(audit.createdAt) }}</td>
        <td>{{ audit.action }}</td>
        <td>{{ audit.type }}</td>
        <td>{{ audit.userId ?? "Time" }}</td>

        <td>
          <pre>{{ audit.before }}</pre>
        </td>

        <td>
          <pre>{{ audit.after }}</pre>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<script setup>
const props = defineProps({
  audits: Array,
});

function formatDate(date) {
  return new Date(date).toLocaleString("pt-BR");
}
</script>

<style scoped>
.audit-table {
  width: 100%;
  border-collapse: collapse;
}

.audit-table th,
.audit-table td {
  border: 1px solid #ddd;
  padding: 8px;
}

pre {
  background: #f5f5f5;
  padding: 6px;
  border-radius: 4px;
  max-width: 300px;
  overflow-x: auto;
}
</style>
