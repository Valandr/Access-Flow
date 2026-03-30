<template>
  <AppLayout
    title="Dashboard"
    subtitle="A compact view of your request workload, resource inventory and recent audit trail."
    :user="session.state.user"
    @logout="logout"
  >
    <div class="stats-grid">
      <BaseCard
        v-for="(count, status) in dashboard?.requestCounts"
        :key="status"
      >
        <p class="card-label">
          {{ status }}
        </p>
        <strong class="card-value">{{ count }}</strong>
      </BaseCard>
      <BaseCard>
        <p class="card-label">
          Active Resources
        </p>
        <strong class="card-value">{{ dashboard?.activeResources ?? 0 }}</strong>
      </BaseCard>
    </div>

    <BaseCard>
      <BaseSectionTitle
        eyebrow="Audit"
        title="Recent activity"
      />
      <table class="data-table">
        <thead>
          <tr>
            <th>Action</th>
            <th>Entity</th>
            <th>Role</th>
            <th>Details</th>
            <th>When</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="entry in dashboard?.recentAuditEntries ?? []"
            :key="entry.id"
          >
            <td>{{ entry.action }}</td>
            <td>{{ entry.entityType }}</td>
            <td>{{ entry.actorRole }}</td>
            <td>{{ entry.details }}</td>
            <td>{{ formatDate(entry.occurredAtUtc) }}</td>
          </tr>
        </tbody>
      </table>
    </BaseCard>
  </AppLayout>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import { api } from '@/lib/api'
import type { DashboardPayload } from '@/lib/models'
import { useSession } from '@/stores/session'

const router = useRouter()
const session = useSession()
const dashboard = ref<DashboardPayload | null>(null)

onMounted(loadDashboard)

async function loadDashboard() {
  if (!session.state.token) {
    return
  }

  dashboard.value = await api.dashboard(session.state.token)
}

function logout() {
  session.logout()
  void router.push('/login')
}

function formatDate(value: string) {
  return new Date(value).toLocaleString()
}
</script>

<style scoped>
.stats-grid {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 16px;
}

.card-label {
  margin: 0;
  color: #61746d;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  font-size: 0.76rem;
}

.card-value {
  display: block;
  margin-top: 12px;
  font-size: 2.2rem;
}

@media (max-width: 960px) {
  .stats-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}
</style>
