<template>
  <main class="login-shell">
    <section class="hero">
      <p class="eyebrow">
        AccessFlow
      </p>
      <h1>Requests, approvals and audit without the ceremony.</h1>
      <p>
        Sign in with a provisioned account to explore request workflows, approvals and audit operations.
      </p>
      <p>
        For local seeded development only:
        <strong>employee@accessflow.local / Employee123!</strong>,
        <strong>manager@accessflow.local / Manager123!</strong>,
        <strong>admin@accessflow.local / Admin123!</strong>.
      </p>
    </section>

    <BaseCard>
      <BaseSectionTitle
        eyebrow="Login"
        title="Sign in"
      />

      <form
        class="form"
        @submit.prevent="submit"
      >
        <label>
          Email
          <input
            v-model="email"
            type="email"
            required
          >
        </label>

        <label>
          Password
          <input
            v-model="password"
            type="password"
            required
          >
        </label>

        <p
          v-if="error"
          class="error"
        >
          {{ error }}
        </p>

        <BaseButton
          type="submit"
          :disabled="loading"
        >
          {{ loading ? 'Signing in...' : 'Login' }}
        </BaseButton>
      </form>
    </BaseCard>
  </main>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseSectionTitle from '@/components/ui/BaseSectionTitle.vue'
import { useSession } from '@/stores/session'

const router = useRouter()
const route = useRoute()
const session = useSession()
const { login } = session

const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function submit() {
  error.value = ''
  loading.value = true

  try {
    await login(email.value, password.value)
    const redirect = String(route.query.redirect ?? (sessionRedirectPath()))
    await router.push(redirect)
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Unable to login.'
  } finally {
    loading.value = false
  }
}

function sessionRedirectPath() {
  return session.state.user?.role === 'Employee' ? '/requests' : '/'
}
</script>

<style scoped>
.login-shell {
  display: grid;
  grid-template-columns: minmax(0, 1.2fr) minmax(320px, 420px);
  gap: 32px;
  padding: 48px;
  min-height: 100vh;
  align-items: center;
}

.hero h1 {
  margin: 0 0 16px;
  max-width: 760px;
  font-size: clamp(2.8rem, 8vw, 5rem);
  line-height: 0.95;
}

.hero p {
  max-width: 700px;
  color: #445850;
  font-size: 1.05rem;
}

.eyebrow {
  margin: 0 0 14px;
  text-transform: uppercase;
  letter-spacing: 0.18em;
  font-size: 0.82rem;
  color: #9a6700;
}

.form {
  display: grid;
  gap: 16px;
  margin-top: 20px;
}

.form label {
  display: grid;
  gap: 8px;
  color: #314841;
}

.form input {
  width: 100%;
  padding: 12px 14px;
  border: 1px solid rgba(23, 51, 43, 0.14);
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.92);
}

.error {
  margin: 0;
  color: #a12820;
}

@media (max-width: 900px) {
  .login-shell {
    grid-template-columns: 1fr;
    padding: 24px;
  }
}
</style>
