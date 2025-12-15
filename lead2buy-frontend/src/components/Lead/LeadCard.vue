<template>
  <div class="lead-card" :data-id="lead.id">
    <p class="card-name">{{ lead.name }}</p>

    <p class="card-phone">
      📞 {{ lead.phone || "—" }}
    </p>

    <p v-if="lead.whatsapp" class="card-whatsapp">
      💬 WhatsApp: {{ lead.whatsapp }}
    </p>

    <p v-if="lead.email" class="card-email">
      ✉️ {{ lead.email }}
    </p>

    <p v-if="lead.source" class="card-source">
      🔗 Origem: {{ lead.source }}
    </p>

    <p v-if="lead.interest" class="card-interest">
      ⭐ Interesse: {{ lead.interest }}
    </p>
  </div>
</template>

<script setup>
defineProps({
  lead: {
    type: Object,
    required: true
  }
});
</script>

<style scoped>
.lead-card {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  padding: 1rem;
  border-radius: 8px;
  margin-bottom: 0.5rem;
  cursor: grab;
  transition: all 0.2s ease;
}

.lead-card:hover {
  box-shadow: 0 4px 8px rgba(0,0,0,0.1);
  transform: translateY(-2px);
}

.card-name {
  font-weight: bold;
  margin: 0 0 0.25rem 0;
  color: var(--text-color);
}

.card-phone,
.card-whatsapp,
.card-email,
.card-source,
.card-interest {
  font-size: 12px;
  color: var(--text-color-muted);
  margin: 2px 0;
}
</style>
