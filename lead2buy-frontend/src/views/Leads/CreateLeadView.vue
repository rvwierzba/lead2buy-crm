<template>
  <DefaultLayout>
    <div class="create-lead-view">
    <h1>Novo Lead</h1>
    <div class="steps-container">
      <div class="step" :class="{ active: step === 1 }">
        <span>1</span>
        <p>Dados</p>
      </div>
      <div class="step" :class="{ active: step === 2 }">
        <span>2</span>
        <p>Classificação</p>
      </div>
    </div>

    <div class="step-content">
      <CreateLeadData v-if="step === 1" @next="nextStep" />
      <CreateLeadClassification v-if="step === 2" @finish="finish" />
    </div>
  </div>
  </DefaultLayout>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import { useLeadStore } from '@/stores/leadStore'
import { notifySuccess, notifyError } from '@/utils/toast'
import CreateLeadData from './Create/CreateLeadData.vue'
import CreateLeadClassification from './Create/CreateLeadClassification.vue'

const step = ref(1)
const leadData = ref({})
const router = useRouter()
const leadStore = useLeadStore()

function nextStep(data) {
  leadData.value = { ...leadData.value, ...data }
  step.value++
}

async function finish(data) {
  leadData.value = { ...leadData.value, ...data }

  try {
    const newLead = await leadStore.createLead(leadData.value)
    notifySuccess('Lead criado com sucesso! Agende uma ação para ele.')
    router.push({ name: 'calendar', query: { leadId: newLead.id } })
  } catch (error) {
    notifyError('Erro ao criar lead.')
  }
}
</script>

<style scoped>
.create-lead-view {
  padding: 1.5rem;
}

h1 {
  font-size: 1.5rem;
  font-weight: 600;
  margin-bottom: 1.5rem;
}

.steps-container {
  display: flex;
  justify-content: space-around;
  margin-bottom: 2rem;
  border-bottom: 1px solid #e2e8f0;
}

.step {
  display: flex;
  align-items: center;
  padding-bottom: 1rem;
  color: #a0aec0;
  border-bottom: 2px solid transparent;
}

.step.active {
  color: var(--primary-color);
  border-bottom-color: var(--primary-color);
}

.step span {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 2rem;
  height: 2rem;
  border-radius: 50%;
  border: 1px solid #e2e8f0;
  margin-right: 0.5rem;
}

.step.active span {
  border-color: var(--primary-color);
  background-color: var(--primary-color);
  color: white;
}
</style>
