import { reactive } from 'vue'

import { api } from '@/lib/api'
import type { UserSummary } from '@/lib/models'

const tokenKey = 'accessflow.token'
const userKey = 'accessflow.user'

interface SessionState {
  token: string | null
  user: UserSummary | null
  ready: boolean
}

const state = reactive<SessionState>({
  token: localStorage.getItem(tokenKey),
  user: readStoredUser(),
  ready: false
})

function readStoredUser(): UserSummary | null {
  const raw = localStorage.getItem(userKey)

  if (!raw) {
    return null
  }

  try {
    return JSON.parse(raw) as UserSummary
  } catch {
    localStorage.removeItem(userKey)
    return null
  }
}

export function useSession() {
  async function initialize() {
    if (!state.token || !state.user) {
      state.ready = true
      return
    }

    try {
      const profile = await api.me(state.token)
      state.user = {
        id: profile.userId,
        email: profile.email,
        fullName: profile.fullName,
        role: profile.role as UserSummary['role']
      }
      persist()
    } catch {
      logout()
    } finally {
      state.ready = true
    }
  }

  async function login(email: string, password: string) {
    const response = await api.login(email, password)
    state.token = response.accessToken
    state.user = response.user
    state.ready = true
    persist()
  }

  function logout() {
    state.token = null
    state.user = null
    state.ready = true
    localStorage.removeItem(tokenKey)
    localStorage.removeItem(userKey)
  }

  function persist() {
    if (state.token && state.user) {
      localStorage.setItem(tokenKey, state.token)
      localStorage.setItem(userKey, JSON.stringify(state.user))
    }
  }

  return {
    state,
    initialize,
    login,
    logout
  }
}
