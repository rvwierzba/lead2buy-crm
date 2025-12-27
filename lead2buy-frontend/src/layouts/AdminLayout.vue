<template>
  <div class="layout">

    <!-- NAVBAR FIXA -->
    <Navbar class="navbar" />

    <div class="layout-body">

      <!-- SIDEBAR -->
      <aside class="sidebar" :class="{ collapsed: isCollapsed }">
        <div class="sidebar-logo">
          <AppLogo />
        </div>

        <Sidebar />

        <!-- BOTÃO DE COLAPSAR -->
        <button class="collapse-btn" @click="toggleSidebar">
          <span v-if="!isCollapsed">⟨</span>
          <span v-else>⟩</span>
        </button>
      </aside>

      <!-- CONTEÚDO -->
      <main class="layout-content">
        <router-view />
      </main>

    </div>

    <!-- FOOTER -->
    <FooterComponent class="footer" />

  </div>
</template>

<script setup>
import { ref } from 'vue'
import Navbar from '@/components/layout/Navbar.vue'
import Sidebar from '@/components/layout/Sidebar.vue'
import AppLogo from '@/components/base/AppLogo.vue'
import FooterComponent from '@/components/layout/FooterComponent.vue'

const isCollapsed = ref(false)

function toggleSidebar() {
  isCollapsed.value = !isCollapsed.value
}
</script>

<style scoped>
/* ========================= */
/* LAYOUT GERAL */
/* ========================= */
.layout {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background: var(--ui-bg);
}

/* ========================= */
/* NAVBAR */
/* ========================= */
.navbar {
  position: sticky;
  top: 0;
  z-index: 50;
  background: var(--ui-bg);
  border-bottom: 1px solid var(--ui-border);
}

/* ========================= */
/* BODY */
/* ========================= */
.layout-body {
  display: flex;
  flex: 1;
  overflow: hidden;
}

/* ========================= */
/* SIDEBAR */
/* ========================= */
.sidebar {
  width: 220px;
  background-color: var(--ui-bg);
  border-right: 1px solid var(--ui-border);
  padding: 1rem 0.75rem;
  display: flex;
  flex-direction: column;
  position: relative;
  transition: width 0.25s ease;
}

.sidebar.collapsed {
  width: 70px;
}

.sidebar-logo {
  display: flex;
  justify-content: center;
  margin-bottom: 1rem;
  transition: opacity 0.25s ease;
}

.sidebar.collapsed .sidebar-logo {
  opacity: 0;
  pointer-events: none;
}

/* BOTÃO DE COLAPSAR */
.collapse-btn {
  margin-top: auto;
  margin-bottom: 0.5rem;
  padding: 0.35rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
  background: var(--ui-bg);
  cursor: pointer;
  font-size: 0.9rem;
  transition: 0.2s ease;
}

.collapse-btn:hover {
  background: rgba(0, 0, 0, 0.05);
}

html.dark .collapse-btn:hover {
  background: rgba(255, 255, 255, 0.08);
}

/* ========================= */
/* CONTEÚDO */
/* ========================= */
.layout-content {
  flex: 1;
  padding: 1.25rem;
  overflow-y: auto;
  height: calc(100vh - 60px);
}

/* ========================= */
/* FOOTER */
/* ========================= */
.footer {
  border-top: 1px solid var(--ui-border);
  background: var(--ui-bg);
}
</style>
