<template>
  <div class="modal">
    <div class="modal-content">
      <h3>Editar Meta</h3>

      <label>Leads</label>
      <input v-model.number="form.leads" type="number" />

      <label>Oportunidades</label>
      <input v-model.number="form.opportunities" type="number" />

      <label>Convertidos</label>
      <input v-model.number="form.converted" type="number" />

      <label>Receita</label>
      <input v-model.number="form.revenue" type="number" />

      <label>Taxa Conversão (%)</label>
      <input v-model.number="form.conversionRate" type="number" />

      <button @click="save">Salvar</button>
      <button @click="$emit('close')">Cancelar</button>
    </div>
  </div>
</template>

<script setup>
import { reactive } from 'vue'
import { useGoalsStore } from '@/stores/goalsStore'

const props = defineProps({
  initialGoal: Object,
  userId: String,
  period: String,
})

const emit = defineEmits(['close', 'saved'])

const goalsStore = useGoalsStore()

const form = reactive({
  userId: props.userId ?? null,
  type: props.userId ? 'Individual' : 'Team',
  period: props.period,
  leads: props.initialGoal?.leads ?? 0,
  opportunities: props.initialGoal?.opportunities ?? 0,
  converted: props.initialGoal?.converted ?? 0,
  revenue: props.initialGoal?.revenue ?? 0,
  conversionRate: props.initialGoal?.conversionRate ?? 0,
})

async function save() {
  await goalsStore.saveGoal(form)
  emit('saved')
  emit('close')
}
</script>

<style scoped>
.modal {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.4);
  display: flex;
  align-items: center;
  justify-content: center;
}
.modal-content {
  background: white;
  padding: 20px;
  border-radius: 8px;
  width: 350px;
}
</style>
