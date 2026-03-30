<template>
  <main class="standalone-page">
    <BaseCard>
      <BaseSectionTitle
        eyebrow="Monitoring"
        title="Configured endpoints"
      />
      <div class="health-grid">
        <div class="health-item">
          <strong>API health</strong>
          <span>GET /health</span>
        </div>
        <div class="health-item">
          <strong>System ping</strong>
          <span>GET /api/v1/system/ping</span>
        </div>
        <div class="health-item">
          <strong>Authentication probe</strong>
          <span>GET /api/v1/auth/me</span>
        </div>
      </div>
    </BaseCard>
  </main>
</template>

<script setup lang="ts">
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
</script>

<style scoped>
.standalone-page {
  max-width: 960px;
  margin: 0 auto;
  padding: 48px 24px;
}

.health-grid {
  display: grid;
  gap: 14px;
  margin-top: 18px;
}

.health-item {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  padding: 16px 18px;
  border-radius: 16px;
  background: #eff5f1;
}

.health-item span {
  color: #54756a;
}

@media (max-width: 720px) {
  .health-item {
    flex-direction: column;
  }
}
</style>
