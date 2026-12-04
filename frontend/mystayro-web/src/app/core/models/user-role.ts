export type UserRole = 'admin' | 'owner' | 'tenant' | 'vtp' | 'society';

export const ROLE_LABELS: Record<UserRole, string> = {
  admin: 'MyStayRo Admin',
  owner: 'Flat Owner',
  tenant: 'Tenant',
  vtp: 'VTP / Builder',
  society: 'Society',
};

export const SELF_REGISTER_ROLES: UserRole[] = ['owner', 'tenant'];
export const INVITE_ONLY_ROLES: UserRole[] = ['admin', 'vtp', 'society'];