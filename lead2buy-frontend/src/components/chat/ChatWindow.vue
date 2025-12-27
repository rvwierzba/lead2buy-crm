<template>
  <div class="chat-window">
    <div class="messages" ref="msgList">
      <ChatMessage
        v-for="m in messages"
        :key="m.id"
        :message="m"
      />
    </div>

    <div class="input-area">
      <input
        v-model="text"
        type="text"
        placeholder="Digite uma mensagem..."
        @keyup.enter="send"
      />
      <button @click="send">Enviar</button>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, nextTick } from 'vue'
import { useChatStore } from '@/stores/chatStore'
import ChatMessage from './ChatMessage.vue'

const chat = useChatStore()
const messages = chat.messages

const text = ref('')
const msgList = ref(null)

function send() {
  if (!text.value.trim()) return
  chat.sendMessage(text.value)
  text.value = ''
}

watch(messages, async () => {
  await nextTick()
  msgList.value.scrollTop = msgList.value.scrollHeight
})
</script>

<style scoped>
.chat-window {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: var(--ui-bg);
}

.messages {
  flex: 1;
  overflow-y: auto;
  padding: 1rem;
}

.input-area {
  display: flex;
  padding: 0.5rem;
  border-top: 1px solid var(--ui-border);
}

input {
  flex: 1;
  padding: 0.5rem;
  border-radius: 6px;
  border: 1px solid var(--ui-border);
}

button {
  margin-left: 0.5rem;
  padding: 0.5rem 1rem;
  background: var(--primary-color);
  color: #fff;
  border: none;
  border-radius: 6px;
  cursor: pointer;
}
</style>
