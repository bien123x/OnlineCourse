import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Role } from '../model/role';

@Injectable({
  providedIn: 'root',
})
export class RoleService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5076/Role';

  getRoles(): Observable<Role[]> {
    return this.http.get<Role[]>(this.apiUrl);
  }

  addRole(role: string): Observable<any> {
    return this.http.post<any>(this.apiUrl, JSON.stringify(role), {
      headers: { 'Content-Type': 'application/json' },
    });
  }

  deleteRole(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  updateRole(role: Role): Observable<Role> {
    return this.http.put<Role>(`${this.apiUrl}/${role.roleId}`, JSON.stringify(role.roleName), {
      headers: { 'Content-Type': 'application/json' },
    });
  }
}
