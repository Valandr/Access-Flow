<template>
  <div class="section-title">
    <p>{{ eyebrow }}</p>
    <h2>{{ title }}</h2>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  eyebrow: string
  title: string
}>()
</script>

<style scoped>
.section-title p {
  margin: 0 0 6px;
  color: #54756a;
  text-transform: uppercase;
  letter-spacing: 0.12em;
  font-size: 0.78rem;
}

.section-title h2 {
  margin: 0;
  font-size: 1.35rem;
}
</style>
