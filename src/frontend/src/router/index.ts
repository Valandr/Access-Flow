import { createRouter, createWebHistory } from 'vue-router'

import AdminPanelView from '@/views/AdminPanelView.vue'
import DashboardView from '@/views/DashboardView.vue'
import HealthView from '@/views/HealthView.vue'
import LoginView from '@/views/LoginView.vue'
import NotFoundView from '@/views/NotFoundView.vue'
import RequestCreateView from '@/views/RequestCreateView.vue'
import RequestDetailView from '@/views/RequestDetailView.vue'
import RequestsListView from '@/views/RequestsListView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: LoginView,
      meta: { public: true }
    },
    {
      path: '/',
      name: 'dashboard',
      component: DashboardView,
      meta: { roles: ['Manager', 'Admin'] }
    },
    {
      path: '/requests',
      name: 'requests',
      component: RequestsListView
    },
    {
      path: '/requests/new',
      name: 'request-create',
      component: RequestCreateView
    },
    {
      path: '/requests/:id',
      name: 'request-detail',
      component: RequestDetailView
    },
    {
      path: '/admin',
      name: 'admin',
      component: AdminPanelView,
      meta: { roles: ['Admin'] }
    },
    {
      path: '/health',
      name: 'health',
      component: HealthView,
      meta: { public: true }
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'not-found',
      component: NotFoundView,
      meta: { public: true }
    }
  ]
})

function readStoredRole(): string | null {
  const rawUser = localStorage.getItem('accessflow.user')

  if (!rawUser) {
    return null
  }

  try {
    const user = JSON.parse(rawUser) as { role?: string }
    return user.role ?? null
  } catch {
    localStorage.removeItem('accessflow.user')
    localStorage.removeItem('accessflow.token')
    return null
  }
}

router.beforeEach((to) => {
  const token = localStorage.getItem('accessflow.token')
  const role = readStoredRole()
  const allowedRoles = Array.isArray(to.meta.roles) ? (to.meta.roles as string[]) : []

  if (!to.meta.public && !token) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }

  if (allowedRoles.length > 0 && !allowedRoles.includes(role ?? '')) {
    return { name: role === 'Employee' ? 'requests' : 'dashboard' }
  }

  if (to.name === 'login' && token) {
    return { name: role === 'Employee' ? 'requests' : 'dashboard' }
  }

  return true
})

export default router
