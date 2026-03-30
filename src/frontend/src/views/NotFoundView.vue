<template>
  <main class="standalone-page">
    <BaseCard>
      <BaseSectionTitle
        eyebrow="Routing"
        title="Unknown route"
      />
      <p class="copy">
        The requested page does not exist in this MVP.
      </p>
      <RouterLink
        class="back-link"
        to="/"
      >
        Return to dashboard
      </RouterLink>
    </BaseCard>
  </main>
</template>

<script setup lang="ts">
import { RouterLink } from 'vue-router'

import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
</script>

<style scoped>
.standalone-page {
  max-width: 960px;
  margin: 0 auto;
  padding: 48px 24px;
}

.copy {
  color: #54756a;
}

.back-link {
  display: inline-flex;
  margin-top: 18px;
  color: #17332b;
  font-weight: 600;
}
</style>
