<template>
  <div class="filters">
    <div>
      <label>Período</label>
      <input type="month" v-model="localPeriod" @change="emitFilters" />
    </div>

    <div>
      <label>Usuário</label>
      <select v-model="localUser" @change="emitFilters">
        <option value="">Todos</option>
        <option v-for="u in users" :key="u.id" :value="u.id">
          {{ u.name }}
        </option>
      </select>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'

const props = defineProps({
  period: String,
  users: Array,
})

const emit = defineEmits(['update:filters'])

const localPeriod = ref(props.period)
const localUser = ref('')

function emitFilters() {
  emit('update:filters', {
    period: localPeriod.value,
    userId: localUser.value || null,
  })
}
</script>

<style scoped>
.filters {
  display: flex;
  gap: 1rem;
  margin-bottom: 1rem;
}
.filters label {
  display: block;
  font-size: 0.85rem;
  margin-bottom: 0.25rem;
}
</style>
