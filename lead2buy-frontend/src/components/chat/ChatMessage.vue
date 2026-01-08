<template>
  <div :class="['msg', isMine ? 'mine' : 'theirs']">
    <div class="bubble">
      <p>{{ message.text }}</p>
      <span class="meta">{{ formatDate(message.createdAt) }}</span>
    </div>
  </div>
</template>

<script setup>
import { useAuthStore } from '@/stores/authStore'

const props = defineProps({
  message: Object,
})

const auth = useAuthStore()
const isMine = props.message.userId === auth.user?.id

function formatDate(date) {
  return new Date(date).toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })
}
</script>

<style scoped>
.msg {
  display: flex;
  margin-bottom: 0.5rem;
}

.mine {
  justify-content: flex-end;
}

.theirs {
  justify-content: flex-start;
}

.bubble {
  max-width: 70%;
  padding: 0.6rem 0.8rem;
  border-radius: 10px;
  background: var(--ui-hover);
}

.mine .bubble {
  background: var(--primary-color);
  color: #fff;
}

.meta {
  display: block;
  font-size: 0.7rem;
  opacity: 0.7;
  margin-top: 0.2rem;
}
</style>
