<template>
  <div class="column">
    <h3>{{ title }}</h3>

    <draggable
      v-if="canDrag"
      v-model="items"
      group="leads"
      item-key="id"
      @change="onChange"
      v-can="'gestor'"
    >
      <template #item="{ element }">
        <LeadCard :lead="element" @edit="openEditModal(element)" />
      </template>
    </draggable>

    <template v-else>
      <div v-for="lead in items" :key="lead.id">
        <LeadCard :lead="lead" />
      </div>
    </template>

    <p v-if="items.length === 0" class="empty">Nenhum lead aqui.</p>
  </div>
</template>

<script setup>
import { computed, h } from 'vue'
import draggable from 'vuedraggable'
import LeadCard from './LeadCard.vue'
import { useLeadStore } from '@/stores/leadStore'
import { useModalStore } from '@/stores/modalStore'
import { useAuthStore } from '@/stores/authStore'
import LeadEditModal from '@/components/leads/LeadEditModal.vue'

const props = defineProps({
  title: String,
  status: [String, Number],
  leads: Array,
})

const leadStore = useLeadStore()
const modal = useModalStore()
const auth = useAuthStore()

const canDrag = computed(() => auth.can('gestor'))

const items = computed({
  get: () => props.leads,
  set: () => {},
})

async function onChange(evt) {
  if (!canDrag.value) return

  const lead = evt?.added?.element
  if (!lead) return

  await leadStore.updateLeadStatus(lead.id, Number(props.status))
}

function openEditModal(lead) {
  if (!auth.can('gestor')) return

  modal.open({
    title: 'Editar Lead',
    content: () => h(LeadEditModal, { lead }),
  })
}
</script>

<style scoped>
.column {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
  min-height: 400px;
}

.empty {
  color: var(--text-color-muted);
  text-align: center;
  margin-top: 1rem;
}
</style>
