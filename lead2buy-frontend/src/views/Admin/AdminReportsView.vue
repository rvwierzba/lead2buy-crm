<template>
  <div>
    <h2>Relatórios (Admin)</h2>

    <div class="tabs">
      <RouterLink
        :to="{ name: 'admin-reports-users' }"
        class="tab"
        active-class="tab-active"
      >
        Usuários
      </RouterLink>
      <RouterLink
        :to="{ name: 'admin-reports-system' }"
        class="tab"
        active-class="tab-active"
      >
        Sistema
      </RouterLink>
      <RouterLink
        :to="{ name: 'admin-reports-performance' }"
        class="tab"
        active-class="tab-active"
      >
        Performance
      </RouterLink>
    </div>

    <div class="card">
      <router-view />
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.tabs {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 0.75rem;
}
.tab {
  padding: 0.4rem 0.8rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  text-decoration: none;
  color: var(--text-color);
  font-size: 0.9rem;
}
.tab-active {
  background-color: var(--primary-color);
  color: #fff;
  border-color: var(--primary-color);
}
</style>
