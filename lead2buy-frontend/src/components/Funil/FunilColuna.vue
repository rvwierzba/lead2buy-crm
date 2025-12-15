<template>
  <div class="funnel-column" :data-stage-id="stageId">
    <h3 class="column-title">{{ title }} ({{ leads.length }})</h3>

    <draggable
      :list="leads"
      group="leads"
      item-key="id"
      class="card-list"
      @end="$emit('drag-end', $event)"
    >
      <template #item="{ element }">
        <LeadCard :lead="element" />
      </template>
    </draggable>
  </div>
</template>

<script setup>
import draggable from 'vuedraggable';
import LeadCard from '@/components/Lead/LeadCard.vue';

defineProps({
  title: { type: String, required: true },
  stageId: { type: Number, required: true },
  leads: { type: Array, required: true }
});

defineEmits(['drag-end']);
</script>

<style scoped>
.funnel-column {
  flex: 1 0 300px;
  max-width: 350px;
  height: fit-content;

  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 12px;
  padding: 1rem;

  display: flex;
  flex-direction: column;
}

.column-title {
  color: var(--text-color);
  padding: 0 0.5rem 0.5rem 0.5rem;
  margin-top: 0;
  border-bottom: 2px solid var(--ui-border);
}

.card-list {
  min-height: 400px;
  padding: 0.5rem;
  border-radius: 8px;
  flex-grow: 1;
}
</style>
