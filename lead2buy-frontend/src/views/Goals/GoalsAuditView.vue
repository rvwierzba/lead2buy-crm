<template>
  <div>
    <h1>Auditoria de Metas</h1>

    <GoalAuditFilters @apply="applyFilters" />

    <GoalAuditTable :audits="store.audits" />

    <div v-if="store.loading">Carregando...</div>
  </div>
</template>

<script setup>
import { useGoalsAuditStore } from "@/stores/goalsAuditStore";
import GoalAuditFilters from "@/components/goals/GoalAuditFilters.vue";
import GoalAuditTable from "@/components/goals/GoalAuditTable.vue";

const store = useGoalsAuditStore();

function applyFilters(filters) {
  store.fetchAudits(filters);
}
</script>
