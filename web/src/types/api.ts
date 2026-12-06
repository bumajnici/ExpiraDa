export interface UserProfile {
  id: string
  displayName: string
  email: string
  createdAtUtc: string
}

export interface AuthResponse {
  accessToken: string
  expiresAtUtc: string
  user: UserProfile
  emailVerificationRequired: boolean
}

export type ExpirationStatus = 'Fresh' | 'ExpiringSoon' | 'Expired'
export type ItemSortOrder = 'CriticalFirst' | 'ExpirationDate' | 'Name'
export type ListSortOrder = 'Alphabetical' | 'CriticalFirst' | 'ExpirationDate'

export interface ContainerSummary {
  id: string
  name: string
  defaultSortOrder: ItemSortOrder
  totalItemsCount: number
  freshCount: number
  expiringSoonCount: number
  expiredCount: number
  worstStatus: ExpirationStatus
}

export interface ItemDto {
  id: string
  containerId: string
  name: string
  category: string
  expirationDate: string | null
  openedAt: string | null
  periodAfterOpeningDays: number | null
  effectiveExpirationDate: string | null
  daysRemaining: number | null
  status: ExpirationStatus
}

export interface ContainerDetail {
  id: string
  name: string
  defaultSortOrder: ItemSortOrder
  items: ItemDto[]
}

export interface NotificationSettings {
  id: string
  userId: string
  webPushEnabled: boolean
  emailEnabled: boolean
  firstWarningDaysBefore: number
  repeatExpiredIntervalDays: number
}

export type NotificationType = 'ItemAddedWithPao' | 'ExpiringSoon' | 'Expired' | 'Test'

export interface NotificationLog {
  id: string
  type: NotificationType
  title: string
  message: string
  relatedItemId: string | null
  relatedContainerId: string | null
  createdAtUtc: string
  isRead: boolean
}

export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  code?: string
  errors?: Record<string, string[]>
}
