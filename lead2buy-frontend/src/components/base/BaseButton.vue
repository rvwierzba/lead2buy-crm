<template>
  <button
    :class="[
      'base-btn',
      `base-btn--${variant}`,
      { 'base-btn--full': full }
    ]"
    v-bind="$attrs"
  >
    <slot />
  </button>
</template>

<script setup>
defineProps({
  variant: {
    type: String,
    default: 'primary', // primary, secondary, danger, outline
  },
  full: {
    type: Boolean,
    default: false,
  }
})
</script>

<style scoped>
.base-btn {
  padding: 0.55rem 1rem;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 500;
  border: none;
  transition: 0.2s;
}

/* VARIANTES */
.base-btn--primary {
  background-color: var(--primary-color);
  color: #fff;
}

.base-btn--secondary {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  color: var(--text-color);
}

.base-btn--danger {
  background-color: #c0392b;
  color: #fff;
}

.base-btn--outline {
  background-color: transparent;
  border: 1px solid var(--ui-border);
  color: var(--text-color);
}

.base-btn--full {
  width: 100%;
}
</style>
