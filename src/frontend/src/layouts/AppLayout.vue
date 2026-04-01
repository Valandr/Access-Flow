<template>
  <div class="layout-shell">
    <aside class="layout-sidebar">
      <div class="brand">
        <span class="brand-mark">AF</span>
        <div>
          <strong>AccessFlow</strong>
          <p>Access governance MVP</p>
        </div>
      </div>

      <nav class="nav">
        <RouterLink
          v-if="showDashboard"
          to="/"
        >
          Dashboard
        </RouterLink>
        <RouterLink to="/requests">
          Requests
        </RouterLink>
        <RouterLink
          v-if="isAdmin"
          to="/admin"
        >
          Admin
        </RouterLink>
      </nav>

      <div class="sidebar-footer">
        <p class="sidebar-label">
          Connected as
        </p>
        <strong>{{ user?.fullName }}</strong>
        <p>{{ user?.role }}</p>
      </div>
    </aside>

    <main class="layout-main">
      <header class="layout-header">
        <div>
          <p class="eyebrow">
            Access operations
          </p>
          <h1>{{ title }}</h1>
          <p
            v-if="subtitle"
            class="subtitle"
          >
            {{ subtitle }}
          </p>
        </div>

        <div class="header-actions">
          <slot name="header-actions" />
          <BaseButton
            variant="secondary"
            @click="$emit('logout')"
          >
            Logout
          </BaseButton>
        </div>
      </header>

      <section class="layout-content">
        <slot />
      </section>
    </main>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import type { UserSummary } from '@/lib/models'

const props = defineProps<{
  title: string
  subtitle?: string
  user: UserSummary | null
}>()

defineEmits<{
  logout: []
}>()

const isAdmin = computed(() => props.user?.role === 'Admin')
const showDashboard = computed(() => props.user?.role !== 'Employee')
</script>

<style scoped>
.layout-shell {
  display: grid;
  grid-template-columns: 280px 1fr;
  min-height: 100vh;
}

.layout-sidebar {
  display: flex;
  flex-direction: column;
  padding: 32px 24px;
  background:
    radial-gradient(circle at top, rgba(248, 215, 111, 0.16), transparent 30%),
    linear-gradient(180deg, #0f2d28 0%, #173c35 100%);
  color: #f5f7f2;
}

.brand {
  display: flex;
  gap: 14px;
  align-items: center;
  margin-bottom: 40px;
}

.brand p,
.sidebar-footer p {
  margin: 4px 0 0;
  color: rgba(245, 247, 242, 0.72);
}

.brand-mark {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 48px;
  height: 48px;
  border-radius: 14px;
  background: linear-gradient(135deg, #f8d76f, #fff2c7);
  color: #17332b;
  font-weight: 800;
}

.nav {
  display: grid;
  gap: 10px;
}

.nav a {
  padding: 10px 14px;
  border-radius: 12px;
  color: rgba(241, 245, 241, 0.86);
}

.nav a.router-link-active {
  background: rgba(255, 255, 255, 0.12);
  color: #ffffff;
}

.sidebar-footer {
  margin-top: auto;
  padding-top: 24px;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.sidebar-label,
.eyebrow {
  margin: 0 0 8px;
  text-transform: uppercase;
  letter-spacing: 0.14em;
  font-size: 0.78rem;
}

.layout-main {
  padding: 32px;
}

.layout-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 24px;
  margin-bottom: 28px;
}

.layout-header h1 {
  margin: 0;
  font-size: clamp(2rem, 4vw, 3rem);
}

.subtitle {
  margin: 10px 0 0;
  max-width: 700px;
  color: #52645c;
}

.header-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  justify-content: flex-end;
}

.layout-content {
  display: grid;
  gap: 24px;
}

@media (max-width: 960px) {
  .layout-shell {
    grid-template-columns: 1fr;
  }

  .layout-main {
    padding: 24px 20px 40px;
  }

  .layout-header {
    flex-direction: column;
  }
}
</style>
