export interface Role {
  roleId: number;
  roleName: string;
  userCount?: number;
  permissions?: string[];
}
