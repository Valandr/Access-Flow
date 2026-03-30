<template>
  <span
    class="badge"
    :data-status="status"
  >
    {{ status }}
  </span>
</template>

<script setup lang="ts">
defineProps<{
  status: string
}>()
</script>

<style scoped>
.badge {
  display: inline-flex;
  align-items: center;
  padding: 6px 10px;
  border-radius: 999px;
  font-size: 0.82rem;
  font-weight: 700;
  letter-spacing: 0.02em;
}

.badge[data-status='Draft'] {
  background: #eef2ff;
  color: #3342a5;
}

.badge[data-status='Submitted'] {
  background: #fff4d8;
  color: #9a6700;
}

.badge[data-status='Approved'] {
  background: #dff7e7;
  color: #0e6b35;
}

.badge[data-status='Rejected'] {
  background: #ffe2df;
  color: #a12820;
}

.badge[data-status='Cancelled'] {
  background: #eceef2;
  color: #525c6b;
}
</style>
