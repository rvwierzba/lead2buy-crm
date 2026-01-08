<template>
  <TaskEditForm :task="task" />
</template>

<script setup>
import TaskEditForm from './TaskEditForm.vue'

defineProps({
  task: Object,
})
</script>
