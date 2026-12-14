<template>
  <DefaultLayout>
    <div class="pipeline-view">
      <h1>Pipeline de Vendas</h1>
      <div class="pipeline-board">
        <FunnelColumn title="Novo" :status="0" :leads="leadsByStatus(0)" />
        <FunnelColumn title="Contato" :status="1" :leads="leadsByStatus(1)" />
        <FunnelColumn title="Oportunidade" :status="2" :leads="leadsByStatus(2)" />
        <FunnelColumn title="Follow-Up" :status="3" :leads="leadsByStatus(3)" />
        <FunnelColumn title="Venda" :status="4" :leads="leadsByStatus(4)" />
        <FunnelColumn title="Perdido" :status="5" :leads="leadsByStatus(5)" />
      </div>
    </div>
  </DefaultLayout>
</template>

<script setup>
import { onMounted, computed } from 'vue'
import { useLeadStore } from '@/stores/leadStore'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import FunnelColumn from '@/components/leads/FunnelColumn.vue'

const leadStore = useLeadStore()
const leads = computed(() => leadStore.leads)

onMounted(() => {
  leadStore.fetchLeads()
})

function leadsByStatus(status) {
  return leads.value.filter((lead) => Number(lead.status) === Number(status))
}
</script>

<style scoped>
.pipeline-view {
  padding: 1.5rem;
}

h1 {
  font-size: 1.5rem;
  font-weight: 600;
  margin-bottom: 1.5rem;
}

.pipeline-board {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1rem;
}
</style>
