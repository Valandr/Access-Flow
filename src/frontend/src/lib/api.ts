import type {
  AccessRequestItem,
  AuditLogItem,
  DashboardPayload,
  LoginResponse,
  PagedResult,
  ResourceItem
} from './models'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? '/api/v1'

type HttpMethod = 'GET' | 'POST' | 'PUT' | 'DELETE'

interface ApiRequestOptions {
  method?: HttpMethod
  token?: string | null
  body?: unknown
}

async function request<T>(path: string, options: ApiRequestOptions = {}): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    method: options.method ?? 'GET',
    headers: {
      'Content-Type': 'application/json',
      ...(options.token ? { Authorization: `Bearer ${options.token}` } : {})
    },
    body: options.body === undefined ? undefined : JSON.stringify(options.body)
  })

  if (!response.ok) {
    let message = 'Request failed.'

    try {
      const payload = (await response.json()) as { detail?: string }
      message = payload.detail ?? message
    } catch {
      message = response.statusText || message
    }

    throw new Error(message)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

export const api = {
  login(email: string, password: string) {
    return request<LoginResponse>('/auth/login', {
      method: 'POST',
      body: { email, password }
    })
  },
  me(token: string) {
    return request<{ authenticated: boolean; userId: string; email: string; fullName: string; role: string }>('/auth/me', {
      token
    })
  },
  dashboard(token: string) {
    return request<DashboardPayload>('/audit/dashboard', { token })
  },
  listRequests(token: string, page: number, pageSize: number, status?: string) {
    const search = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize)
    })

    if (status) {
      search.set('status', status)
    }

    return request<PagedResult<AccessRequestItem>>(`/access-requests?${search.toString()}`, { token })
  },
  getRequest(token: string, id: string) {
    return request<AccessRequestItem>(`/access-requests/${id}`, { token })
  },
  createRequest(token: string, resourceId: string, businessJustification: string) {
    return request<AccessRequestItem>('/access-requests', {
      method: 'POST',
      token,
      body: { resourceId, businessJustification }
    })
  },
  updateDraft(token: string, id: string, businessJustification: string) {
    return request<AccessRequestItem>(`/access-requests/${id}/draft`, {
      method: 'PUT',
      token,
      body: { businessJustification }
    })
  },
  submitRequest(token: string, id: string) {
    return request<AccessRequestItem>(`/access-requests/${id}/submit`, {
      method: 'POST',
      token
    })
  },
  approveRequest(token: string, id: string, comment: string) {
    return request<AccessRequestItem>(`/access-requests/${id}/approve`, {
      method: 'POST',
      token,
      body: { comment }
    })
  },
  rejectRequest(token: string, id: string, comment: string) {
    return request<AccessRequestItem>(`/access-requests/${id}/reject`, {
      method: 'POST',
      token,
      body: { comment }
    })
  },
  cancelRequest(token: string, id: string, comment: string) {
    return request<AccessRequestItem>(`/access-requests/${id}/cancel`, {
      method: 'POST',
      token,
      body: { comment }
    })
  },
  listResources(token: string, page = 1, pageSize = 20) {
    return request<PagedResult<ResourceItem>>(`/resources?page=${page}&pageSize=${pageSize}`, { token })
  },
  createResource(token: string, payload: { code: string; name: string; description: string }) {
    return request<ResourceItem>('/resources', {
      method: 'POST',
      token,
      body: payload
    })
  },
  updateResource(token: string, id: string, payload: { code: string; name: string; description: string; isActive: boolean }) {
    return request<ResourceItem>(`/resources/${id}`, {
      method: 'PUT',
      token,
      body: payload
    })
  },
  deleteResource(token: string, id: string) {
    return request<void>(`/resources/${id}`, {
      method: 'DELETE',
      token
    })
  },
  listAudit(token: string, page = 1, pageSize = 20) {
    return request<PagedResult<AuditLogItem>>(`/audit?page=${page}&pageSize=${pageSize}`, { token })
  }
}
