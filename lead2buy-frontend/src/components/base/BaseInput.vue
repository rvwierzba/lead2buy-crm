<template>
  <div class="base-input-wrapper">
    <label v-if="label" class="base-input-label">{{ label }}</label>

    <input
      v-bind="$attrs"
      :type="type"
      class="base-input"
      :placeholder="placeholder"
      v-model="model"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  modelValue: [String, Number],
  label: String,
  placeholder: String,
  type: {
    type: String,
    default: 'text',
  },
})

const emit = defineEmits(['update:modelValue'])

const model = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val),
})
</script>

<style scoped>
.base-input-wrapper {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.base-input-label {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}

.base-input {
  padding: 0.5rem 0.7rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
}
</style>
