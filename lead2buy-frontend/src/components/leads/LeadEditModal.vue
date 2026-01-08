<template>
  <LeadEditForm :lead="lead" />
</template>

<script setup>
import LeadEditForm from './LeadEditForm.vue'

defineProps({
  lead: Object,
})
</script>
