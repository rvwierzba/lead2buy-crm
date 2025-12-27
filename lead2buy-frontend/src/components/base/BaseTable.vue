<template>
  <table class="base-table">
    <thead>
      <tr>
        <slot name="head" />
      </tr>
    </thead>

    <tbody>
      <slot name="body" />
    </tbody>
  </table>
</template>

<style scoped>
.base-table {
  width: 100%;
  border-collapse: collapse;
}

.base-table th,
.base-table td {
  padding: 0.75rem;
  border-bottom: 1px solid var(--ui-border);
  text-align: left;
}
</style>
