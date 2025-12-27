<template>
  <DefaultLayout>
    <h2>Funil de Vendas</h2>

    <div class="kanban">
      <FunnelColumn
        title="Novos"
        status="novo"
        :leads="filter('novo')"
      />

      <FunnelColumn
        title="Em andamento"
        status="em_andamento"
        :leads="filter('em_andamento')"
      />

      <FunnelColumn
        title="Convertidos"
        status="convertido"
        :leads="filter('convertido')"
      />

      <FunnelColumn
        title="Perdidos"
        status="perdido"
        :leads="filter('perdido')"
      />
    </div>
  </DefaultLayout>
</template>

<script setup>
import { onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import FunnelColumn from '@/components/leads/FunnelColumn.vue'
import { useLeadStore } from '@/stores/leadStore'

const leadStore = useLeadStore()

onMounted(() => {
  leadStore.fetchLeads()
})

function filter(status) {
  return leadStore.leads.filter((l) => l.status === status)
}
</script>

<style scoped>
.kanban {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 1rem;
}
</style>
