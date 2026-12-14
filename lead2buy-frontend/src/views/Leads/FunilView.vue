<template>
  <DefaultLayout>
    <h2>Funil de Vendas</h2>

    <div class="kanban">
      <FunnelColumn title="Novo" :status="0" :leads="filter(0)" />

      <FunnelColumn title="Contato" :status="1" :leads="filter(1)" />

      <FunnelColumn title="Oportunidade" :status="2" :leads="filter(2)" />

      <FunnelColumn title="Follow-Up" :status="3" :leads="filter(3)" />

      <FunnelColumn title="Venda" :status="4" :leads="filter(4)" />

      <FunnelColumn title="Perdido" :status="5" :leads="filter(5)" />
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
  return leadStore.leads.filter((l) => Number(l.status) === Number(status))
}
</script>

<style scoped>
.kanban {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
  gap: 1rem;
}
</style>
