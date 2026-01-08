<template>
  <select v-model="selected" @change="onChange" class="theme-toggle-select">
    <option value="system">Sistema</option>
    <option value="light">Claro</option>
    <option value="dark">Escuro</option>
  </select>
</template>

<script setup>
import { computed } from 'vue'
import { useThemeStore } from '@/stores/themeStore'

const themeStore = useThemeStore()

const selected = computed({
  get: () => themeStore.theme,
  set: (val) => themeStore.setTheme(val),
})

function onChange() {
  themeStore.setTheme(selected.value)
}
</script>

<style scoped>
.theme-toggle-select {
  padding: 0.25rem 0.5rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background-color: var(--ui-bg);
  color: var(--text-color);
  font-size: 0.9rem;
}
</style>
