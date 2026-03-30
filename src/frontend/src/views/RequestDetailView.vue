<template>
  <AppLayout
    :title="request ? request.requestNumber : 'Request detail'"
    subtitle="Review current state, business justification and the full action history."
    :user="session.state.user"
    @logout="logout"
  >
    <BaseCard v-if="request">
      <div class="detail-head">
        <div>
          <p class="meta">
            {{ request.employeeFullName }} • {{ request.resourceCode }} - {{ request.resourceName }}
          </p>
          <BaseStatusBadge :status="request.status" />
        </div>
      </div>

      <label
        v-if="canEditDraft"
        class="form-label"
      >
        Business justification
        <textarea
          v-model="draftJustification"
          rows="6"
        />
      </label>
      <div v-else>
        <h3>Business justification</h3>
        <p>{{ request.businessJustification }}</p>
      </div>

      <label class="form-label">
        Comment
        <textarea
          v-model="comment"
          rows="3"
          placeholder="Optional for approve or cancel, required for reject."
        />
      </label>

      <div class="actions">
        <BaseButton
          v-if="canEditDraft"
          variant="secondary"
          @click="updateDraft"
        >
          Save draft
        </BaseButton>
        <BaseButton
          v-if="canSubmit"
          @click="submitRequest"
        >
          Submit
        </BaseButton>
        <BaseButton
          v-if="canApprove"
          @click="approveRequest"
        >
          Approve
        </BaseButton>
        <BaseButton
          v-if="canReject"
          variant="danger"
          @click="rejectRequest"
        >
          Reject
        </BaseButton>
        <BaseButton
          v-if="canCancel"
          variant="secondary"
          @click="cancelRequest"
        >
          Cancel
        </BaseButton>
      </div>

      <p
        v-if="error"
        class="error"
      >
        {{ error }}
      </p>
    </BaseCard>

    <BaseCard v-if="request">
      <BaseSectionTitle
        eyebrow="History"
        title="Status transitions"
      />
      <ol class="timeline">
        <li
          v-for="entry in request.history"
          :key="entry.id"
        >
          <strong>{{ entry.action }}</strong>
          <span>{{ entry.performedByRole }}</span>
          <span>{{ formatDate(entry.occurredAtUtc) }}</span>
          <p v-if="entry.comment">
            {{ entry.comment }}
          </p>
        </li>
      </ol>
    </BaseCard>
  </AppLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
import BaseStatusBadge from '@/components/ui/BaseStatusBadge.vue'
import AppLayout from '@/layouts/AppLayout.vue'
import { api } from '@/lib/api'
import type { AccessRequestItem } from '@/lib/models'
import { useSession } from '@/stores/session'

const route = useRoute()
const router = useRouter()
const session = useSession()

const request = ref<AccessRequestItem | null>(null)
const draftJustification = ref('')
const comment = ref('')
const error = ref('')

const canEditDraft = computed(() => request.value?.status === 'Draft' && session.state.user?.id === request.value.employeeId)
const canSubmit = computed(() => canEditDraft.value)
const canApprove = computed(() => request.value?.status === 'Submitted' && ['Manager', 'Admin'].includes(session.state.user?.role ?? ''))
const canReject = computed(() => canApprove.value)
const canCancel = computed(() =>
  request.value !== null &&
  ['Draft', 'Submitted'].includes(request.value.status) &&
  session.state.user?.id === request.value.employeeId
)

onMounted(loadRequest)

async function loadRequest() {
  if (!session.state.token) {
    return
  }

  request.value = await api.getRequest(session.state.token, String(route.params.id))
  draftJustification.value = request.value.businessJustification
  comment.value = request.value.reviewComment ?? ''
}

async function updateDraft() {
  await mutate(() => api.updateDraft(session.state.token!, request.value!.id, draftJustification.value))
}

async function submitRequest() {
  await mutate(() => api.submitRequest(session.state.token!, request.value!.id))
}

async function approveRequest() {
  await mutate(() => api.approveRequest(session.state.token!, request.value!.id, comment.value))
}

async function rejectRequest() {
  await mutate(() => api.rejectRequest(session.state.token!, request.value!.id, comment.value))
}

async function cancelRequest() {
  await mutate(() => api.cancelRequest(session.state.token!, request.value!.id, comment.value))
}

async function mutate(action: () => Promise<AccessRequestItem>) {
  error.value = ''

  try {
    request.value = await action()
    draftJustification.value = request.value.businessJustification
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Action failed.'
  }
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
.detail-head {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 20px;
}

.meta {
  margin: 0 0 10px;
  color: #52645c;
}

.form-label {
  display: grid;
  gap: 8px;
  margin: 18px 0 0;
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  margin-top: 18px;
}

.timeline {
  display: grid;
  gap: 14px;
  padding-left: 18px;
  margin: 20px 0 0;
}

.timeline li {
  display: grid;
  gap: 4px;
}

.timeline p,
.error {
  margin: 0;
  color: #52645c;
}

.error {
  color: #a12820;
  margin-top: 12px;
}
</style>
