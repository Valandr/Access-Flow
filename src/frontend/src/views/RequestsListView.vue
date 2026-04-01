<template>
  <AppLayout
    title="Access requests"
    subtitle="Employees see their own requests. Managers review submitted items. Admins see the full backlog."
    :user="session.state.user"
    @logout="logout"
  >
    <template #header-actions>
      <RouterLink to="/requests/new">
        <BaseButton>Create request</BaseButton>
      </RouterLink>
    </template>

    <BaseCard>
      <div class="toolbar">
        <label>
          Status
          <select v-model="statusFilter">
            <option value="">
              All
            </option>
            <option
              v-for="status in statuses"
              :key="status"
              :value="status"
            >
              {{ status }}
            </option>
          </select>
        </label>

        <BaseButton
          variant="secondary"
          :disabled="loading"
          @click="loadRequests"
        >
          {{ loading ? 'Refreshing...' : 'Refresh' }}
        </BaseButton>
      </div>

      <p
        v-if="error"
        class="error"
      >
        {{ error }}
      </p>

      <p
        v-else-if="loading"
        class="state-panel"
      >
        Loading requests...
      </p>

      <p
        v-else-if="!requests.items.length"
        class="state-panel"
      >
        No requests match the current filter.
      </p>

      <table
        v-else
        class="data-table"
      >
        <thead>
          <tr>
            <th>Request</th>
            <th>Employee</th>
            <th>Resource</th>
            <th>Status</th>
            <th>Updated</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="request in requests.items"
            :key="request.id"
            class="clickable-row"
            @click="goToDetail(request.id)"
          >
            <td>{{ request.requestNumber }}</td>
            <td>{{ request.employeeFullName }}</td>
            <td>{{ request.resourceName }}</td>
            <td><BaseStatusBadge :status="request.status" /></td>
            <td>{{ formatDate(request.updatedAtUtc) }}</td>
          </tr>
        </tbody>
      </table>

      <div class="pagination">
        <span>Page {{ requests.page }} / {{ requests.totalPages || 1 }}</span>
        <div class="pagination-actions">
          <BaseButton
            variant="secondary"
            :disabled="requests.page <= 1"
            @click="changePage(requests.page - 1)"
          >
            Previous
          </BaseButton>
          <BaseButton
            variant="secondary"
            :disabled="requests.page >= requests.totalPages"
            @click="changePage(requests.page + 1)"
          >
            Next
          </BaseButton>
        </div>
      </div>
    </BaseCard>
  </AppLayout>
</template>

<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterLink, useRouter } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseStatusBadge from '@/components/ui/BaseStatusBadge.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import { api } from '@/lib/api'
import type { AccessRequestItem, PagedResult } from '@/lib/models'
import { useSession } from '@/stores/session'

const router = useRouter()
const session = useSession()
const statuses = ['Draft', 'Submitted', 'Approved', 'Rejected', 'Cancelled']
const statusFilter = ref('')
const loading = ref(false)
const error = ref('')
const requests = ref<PagedResult<AccessRequestItem>>({
  items: [],
  page: 1,
  pageSize: 10,
  totalCount: 0,
  totalPages: 0
})

onMounted(loadRequests)
watch(statusFilter, () => {
  void loadRequests(1)
})

async function loadRequests(page = requests.value.page) {
  if (!session.state.token) {
    return
  }

  loading.value = true
  error.value = ''

  try {
    requests.value = await api.listRequests(session.state.token, page, 10, statusFilter.value || undefined)
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Unable to load requests.'
  } finally {
    loading.value = false
  }
}

function changePage(page: number) {
  void loadRequests(page)
}

function goToDetail(id: string) {
  void router.push(`/requests/${id}`)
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
.toolbar {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 18px;
}

.toolbar label {
  display: grid;
  gap: 8px;
}

.toolbar select {
  min-width: 180px;
}

.pagination {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 18px;
}

.pagination-actions {
  display: flex;
  gap: 10px;
}

.error {
  margin: 0 0 16px;
  color: #a12820;
}
</style>
