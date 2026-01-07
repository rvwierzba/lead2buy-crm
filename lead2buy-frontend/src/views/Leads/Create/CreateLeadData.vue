<template>
  <form @submit.prevent="next">
    <BaseInput label="Nome" v-model="form.name" required />
    <BaseInput label="Email" v-model="form.email" type="email" />
    <BaseInput label="Telefone" v-model="form.phone" required />
    <BaseInput label="Empresa" v-model="form.company" />
    <BaseButton full variant="primary" type="submit">
      Avançar
    </BaseButton>
  </form>
</template>

<script setup>
import { reactive } from 'vue'
import BaseInput from '@/components/base/BaseInput.vue'
import BaseButton from '@/components/base/BaseButton.vue'

const emit = defineEmits(['next'])

const form = reactive({
  name: '',
  email: '',
  phone: '',
  company: ''
})

function next() {
  emit('next', { ...form })
}
</script>
