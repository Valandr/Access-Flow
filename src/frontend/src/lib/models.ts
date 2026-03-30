export type UserRole = 'Employee' | 'Manager' | 'Admin'

export type AccessRequestStatus = 'Draft' | 'Submitted' | 'Approved' | 'Rejected' | 'Cancelled'

export interface UserSummary {
  id: string
  email: string
  fullName: string
  role: UserRole
}

export interface LoginResponse {
  accessToken: string
  user: UserSummary
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface ResourceItem {
  id: string
  code: string
  name: string
  description: string
  isActive: boolean
  createdAtUtc: string
  updatedAtUtc: string
}

export interface AccessRequestHistoryItem {
  id: string
  action: string
  performedByUserId: string
  performedByRole: UserRole
  occurredAtUtc: string
  fromStatus: AccessRequestStatus
  toStatus: AccessRequestStatus
  comment: string | null
}

export interface AccessRequestItem {
  id: string
  requestNumber: string
  employeeId: string
  employeeEmail: string
  employeeFullName: string
  resourceId: string
  resourceCode: string
  resourceName: string
  businessJustification: string
  status: AccessRequestStatus
  createdAtUtc: string
  updatedAtUtc: string
  submittedAtUtc: string | null
  reviewedAtUtc: string | null
  reviewComment: string | null
  history: AccessRequestHistoryItem[]
}

export interface AuditLogItem {
  id: string
  action: string
  entityType: string
  entityId: string
  actorUserId: string
  actorRole: UserRole
  occurredAtUtc: string
  details: string
}

export interface DashboardPayload {
  requestCounts: Record<AccessRequestStatus, number>
  activeResources: number
  recentAuditEntries: AuditLogItem[]
}
