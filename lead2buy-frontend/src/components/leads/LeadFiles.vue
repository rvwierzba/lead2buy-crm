<template>
  <div class="card">
    <h3>Arquivos</h3>

    <!-- ✅ Upload -->
    <div class="upload-area" v-can="'vendedor'">
      <input type="file" @change="onFileSelect" />
    </div>

    <!-- ✅ Lista -->
    <ul class="file-list">
      <li v-for="file in files" :key="file.id" class="file-item">
        <div class="info">
          <strong>{{ file.name }}</strong>
          <span class="muted">{{ formatDate(file.createdAt) }}</span>
        </div>

        <div class="actions">
          <a :href="file.url" target="_blank" class="btn-small-outline">Abrir</a>

          <button
            class="btn-small-outline"
            v-can="'gestor'"
            @click="remove(file.id)"
          >
            Excluir
          </button>
        </div>
      </li>

      <li v-if="files.length === 0" class="empty">
        Nenhum arquivo enviado.
      </li>
    </ul>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useFileStore } from '@/stores/fileStore'
import { useRoute } from 'vue-router'

const route = useRoute()
const fileStore = useFileStore()
const files = fileStore.files

onMounted(() => {
  fileStore.fetchFiles(route.params.id)
})

function onFileSelect(e) {
  const file = e.target.files[0]
  if (!file) return
  fileStore.uploadFile(route.params.id, file)
}

function remove(id) {
  if (!confirm('Excluir arquivo?')) return
  fileStore.deleteFile(id)
}

function formatDate(date) {
  return new Date(date).toLocaleString('pt-BR')
}
</script>

<style scoped>
.upload-area {
  margin-bottom: 1rem;
}

.file-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.file-item {
  display: flex;
  justify-content: space-between;
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.muted {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

.actions {
  display: flex;
  gap: 0.5rem;
}

.empty {
  padding: 0.5rem;
  color: var(--text-color-muted);
}
</style>
