<template>
  <AppLayout
    title="Admin panel"
    subtitle="Manage the resource catalog and inspect the audit trail."
    :user="session.state.user"
    @logout="logout"
  >
    <BaseCard>
      <BaseSectionTitle
        eyebrow="Resources"
        title="Catalog administration"
      />

      <form
        class="resource-form"
        @submit.prevent="saveResource"
      >
        <input
          v-model="form.code"
          placeholder="Code"
          required
        >
        <input
          v-model="form.name"
          placeholder="Name"
          required
        >
        <input
          v-model="form.description"
          placeholder="Description"
          required
        >
        <label class="toggle">
          <input
            v-model="form.isActive"
            type="checkbox"
          >
          Active
        </label>
        <BaseButton type="submit">
          {{ form.id ? 'Update' : 'Create' }}
        </BaseButton>
      </form>

      <table class="data-table">
        <thead>
          <tr>
            <th>Code</th>
            <th>Name</th>
            <th>Description</th>
            <th>Status</th>
            <th />
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="resource in resources"
            :key="resource.id"
          >
            <td>{{ resource.code }}</td>
            <td>{{ resource.name }}</td>
            <td>{{ resource.description }}</td>
            <td>{{ resource.isActive ? 'Active' : 'Inactive' }}</td>
            <td class="row-actions">
              <BaseButton
                variant="secondary"
                @click="editResource(resource)"
              >
                Edit
              </BaseButton>
              <BaseButton
                variant="danger"
                @click="deleteResource(resource.id)"
              >
                Delete
              </BaseButton>
            </td>
          </tr>
        </tbody>
      </table>
    </BaseCard>

    <BaseCard>
      <BaseSectionTitle
        eyebrow="Audit"
        title="Audit log"
      />
      <table class="data-table">
        <thead>
          <tr>
            <th>When</th>
            <th>Action</th>
            <th>Entity</th>
            <th>Role</th>
            <th>Details</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="entry in audit"
            :key="entry.id"
          >
            <td>{{ formatDate(entry.occurredAtUtc) }}</td>
            <td>{{ entry.action }}</td>
            <td>{{ entry.entityType }}</td>
            <td>{{ entry.actorRole }}</td>
            <td>{{ entry.details }}</td>
          </tr>
        </tbody>
      </table>
    </BaseCard>
  </AppLayout>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import { api } from '@/lib/api'
import type { AuditLogItem, ResourceItem } from '@/lib/models'
import { useSession } from '@/stores/session'

const router = useRouter()
const session = useSession()

const resources = ref<ResourceItem[]>([])
const audit = ref<AuditLogItem[]>([])
const form = reactive({
  id: '',
  code: '',
  name: '',
  description: '',
  isActive: true
})

onMounted(async () => {
  await Promise.all([loadResources(), loadAudit()])
})

async function loadResources() {
  if (!session.state.token) {
    return
  }

  resources.value = (await api.listResources(session.state.token, 1, 50)).items
}

async function loadAudit() {
  if (!session.state.token) {
    return
  }

  audit.value = (await api.listAudit(session.state.token, 1, 50)).items
}

async function saveResource() {
  if (!session.state.token) {
    return
  }

  if (form.id) {
    await api.updateResource(session.state.token, form.id, {
      code: form.code,
      name: form.name,
      description: form.description,
      isActive: form.isActive
    })
  } else {
    await api.createResource(session.state.token, {
      code: form.code,
      name: form.name,
      description: form.description
    })
  }

  resetForm()
  await Promise.all([loadResources(), loadAudit()])
}

function editResource(resource: ResourceItem) {
  form.id = resource.id
  form.code = resource.code
  form.name = resource.name
  form.description = resource.description
  form.isActive = resource.isActive
}

async function deleteResource(id: string) {
  if (!session.state.token) {
    return
  }

  await api.deleteResource(session.state.token, id)
  await Promise.all([loadResources(), loadAudit()])
}

function resetForm() {
  form.id = ''
  form.code = ''
  form.name = ''
  form.description = ''
  form.isActive = true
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
.resource-form {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 12px;
  margin-top: 20px;
  margin-bottom: 20px;
}

.toggle {
  display: flex;
  align-items: center;
  gap: 8px;
}

.row-actions {
  display: flex;
  gap: 8px;
}

@media (max-width: 960px) {
  .resource-form {
    grid-template-columns: 1fr;
  }

  .row-actions {
    flex-direction: column;
  }
}
</style>
