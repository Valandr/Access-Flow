<template>
  <AppLayout
    title="Create request"
    subtitle="Start in draft, then submit when the business justification is ready."
    :user="session.state.user"
    @logout="logout"
  >
    <BaseCard>
      <BaseSectionTitle
        eyebrow="Draft"
        title="New access request"
      />

      <form
        class="form"
        @submit.prevent="submit"
      >
        <p
          v-if="resourcesLoading"
          class="state-panel"
        >
          Loading active resources...
        </p>

        <p
          v-else-if="!resources.length"
          class="state-panel"
        >
          No active resources are available right now. Contact an administrator before creating a request.
        </p>

        <label>
          Resource
          <select
            v-model="resourceId"
            required
            :disabled="resourcesLoading || !resources.length"
          >
            <option
              disabled
              value=""
            >
              Select a resource
            </option>
            <option
              v-for="resource in resources"
              :key="resource.id"
              :value="resource.id"
            >
              {{ resource.code }} - {{ resource.name }}
            </option>
          </select>
        </label>

        <label>
          Business justification
          <textarea
            v-model="businessJustification"
            rows="6"
            required
          />
        </label>

        <p
          v-if="error"
          class="error"
        >
          {{ error }}
        </p>

        <BaseButton
          type="submit"
          :disabled="loading || resourcesLoading || !resources.length"
        >
          {{ loading ? 'Creating...' : 'Create draft' }}
        </BaseButton>
      </form>
    </BaseCard>
  </AppLayout>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import { api } from '@/lib/api'
import type { ResourceItem } from '@/lib/models'
import { useSession } from '@/stores/session'

const router = useRouter()
const session = useSession()

const resources = ref<ResourceItem[]>([])
const resourceId = ref('')
const businessJustification = ref('')
const error = ref('')
const loading = ref(false)
const resourcesLoading = ref(false)

onMounted(loadResources)

async function loadResources() {
  if (!session.state.token) {
    return
  }

  resourcesLoading.value = true
  error.value = ''

  try {
    resources.value = await loadActiveResources(session.state.token)
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Unable to load resources.'
  } finally {
    resourcesLoading.value = false
  }
}

async function submit() {
  if (!session.state.token) {
    return
  }

  loading.value = true
  error.value = ''

  try {
    const draft = await api.createRequest(session.state.token, resourceId.value, businessJustification.value)
    await router.push(`/requests/${draft.id}`)
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Unable to create request.'
  } finally {
    loading.value = false
  }
}

function logout() {
  session.logout()
  void router.push('/login')
}

async function loadActiveResources(token: string) {
  const pageSize = 100
  let page = 1
  let totalPages = 1
  const items: ResourceItem[] = []

  while (page <= totalPages) {
    const response = await api.listResources(token, page, pageSize)
    items.push(...response.items.filter((item) => item.isActive))
    totalPages = Math.max(response.totalPages, 1)
    page += 1
  }

  return items
}
</script>

<style scoped>
.form {
  display: grid;
  gap: 16px;
  margin-top: 20px;
}

.form label {
  display: grid;
  gap: 8px;
}

.error {
  margin: 0;
  color: #a12820;
}
</style>
