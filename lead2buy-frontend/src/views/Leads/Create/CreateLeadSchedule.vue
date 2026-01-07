<template>
  <div>
    <p class="text-center mb-4">Deseja agendar uma ação para este lead?</p>
    <!-- Placeholder for a calendar component -->
    <div class="calendar-placeholder">
        Calendário aqui
    </div>
    <div class="actions">
        <BaseButton full variant="secondary" @click="skip">
            Pular
        </BaseButton>
        <BaseButton full variant="primary" @click="next">
            Agendar e avançar
        </BaseButton>
    </div>
  </div>
</template>

<script setup>
import BaseButton from '@/components/base/BaseButton.vue'
const emit = defineEmits(['next', 'skip'])

function next() {
  // aqui iria a lógica para pegar a data do calendário
  emit('next', { appointmentDate: new Date() })
}

function skip() {
  emit('skip')
}
</script>

<style scoped>
.calendar-placeholder {
    height: 200px;
    display: flex;
    align-items: center;
    justify-content: center;
    border: 2px dashed #ccc;
    border-radius: 8px;
    margin-bottom: 1rem;
}
.actions {
    display: flex;
    gap: 1rem;
}
</style>
