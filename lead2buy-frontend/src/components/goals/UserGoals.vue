<template>
  <div class="goals-box">
    <h3>Meta Individual — {{ period }}</h3>

    <div v-if="loading">Carregando...</div>

    <div v-else>
      <div class="goal-item">
        <strong>Leads:</strong> {{ goal?.leads ?? 0 }}
      </div>
      <div class="goal-item">
        <strong>Oportunidades:</strong> {{ goal?.opportunities ?? 0 }}
      </div>
      <div class="goal-item">
        <strong>Convertidos:</strong> {{ goal?.converted ?? 0 }}
      </div>
      <div class="goal-item">
        <strong>Receita:</strong> R$ {{ goal?.revenue ?? 0 }}
      </div>
      <div class="goal-item">
        <strong>Taxa Conversão:</strong> {{ goal?.conversionRate ?? 0 }}%
      </div>

      <button
        v-if="isAdmin"
        class="btn-edit"
        @click="openEditor"
      >
        Editar Meta
      </button>
    </div>

    <GoalEditor
      v-if="showEditor"
      :initialGoal="goal"
      :userId="userId"
      :period="period"
      @close="showEditor = false"
      @saved="reload"
    />
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useGoalsStore } from '@/stores/goalsStore'
import { useUserStore } from '@/stores/userStore'
import GoalEditor from './GoalEditor.vue'
import { computed } from 'vue'


const props = defineProps({
  period: String
})

const goalsStore = useGoalsStore()
const userStore = useUserStore()

const userId = userStore.user.id
const isAdmin = userStore.user.role === 'Admin'

const showEditor = ref(false)

const goal = computed(() => goalsStore.userGoal)
const loading = computed(() => goalsStore.loading)

function openEditor() {
  showEditor.value = true
}

async function reload() {
  await goalsStore.fetchUserGoal(userId, props.period)
}

onMounted(() => {
  reload()
})
</script>

<style scoped>
.goals-box {
  padding: 20px;
  border-radius: 8px;
  background: #fff;
}
.goal-item {
  margin-bottom: 8px;
}
.btn-edit {
  margin-top: 12px;
}
</style>
