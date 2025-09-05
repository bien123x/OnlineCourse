import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Role } from '../model/role';

@Injectable({
  providedIn: 'root',
})
export class RolePermissionService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5076/RolePermissions';

  getAllRolePermissions(): Observable<Role[]> {
    return this.http.get<Role[]>(`${this.apiUrl}/getAllRolePermissions`);
  }

  updateRolePermissions(role: { roleId: number; permissions: string[] }): Observable<any> {
    return this.http.put(`${this.apiUrl}/${role.roleId}/permissions`, {
      permissions: role.permissions,
    });
  }
}
