import { Component, inject, OnInit, signal } from '@angular/core';
import { RoleService } from '../../core/service/role.service';
import { TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { DialogModule } from 'primeng/dialog';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { IftaLabelModule } from 'primeng/iftalabel';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { Role } from '../../core/model/role';
import { map } from 'rxjs';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-role',
  templateUrl: 'role.component.html',
  imports: [
    TableModule,
    Toolbar,
    ButtonModule,
    InputTextModule,
    IconField,
    InputIcon,
    DialogModule,
    FormsModule,
    ReactiveFormsModule,
    IftaLabelModule,
    ConfirmDialogModule,
    ToastModule,
  ],
  providers: [MessageService, ConfirmationService],
})
export class RoleComponent implements OnInit {
  private roleService = inject(RoleService);
  private fb = inject(FormBuilder);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);

  roles = signal<Role[]>([]);
  role = signal<Role | null>(null);
  headerDialog = signal<string>('');
  visible = signal<boolean>(false);

  roleForm = this.fb.group({
    roleName: [this.role()?.roleName, Validators.required],
  });

  ngOnInit(): void {
    this.roleService.getRoles().subscribe({
      next: (res) => {
        this.roles.set(res);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  newRole() {
    this.headerDialog.set('Add Role');
    this.visible.set(true);
  }

  editRole(role: Role) {
    this.role.set(role);
    this.roleForm.patchValue(role);
    this.headerDialog.set('Edit Role');
    this.visible.set(true);
  }

  deleteRole(role: Role) {
    this.confirmationService.confirm({
      message: `Bạn có chắc muốn xoá quyền ${role.roleName} không?`,
      header: 'Xác nhận xoá',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Xoá',
      rejectLabel: 'Huỷ',
      accept: () => {
        this.roleService.deleteRole(role.roleId).subscribe({
          next: () => {
            this.roles.update((oRoles) => oRoles.filter((r) => r.roleId !== role.roleId));
            this.messageService.add({
              severity: 'success',
              summary: 'Thành công',
              detail: 'Xóa user thành công',
            });
          },
          error: (err) => {
            this.messageService.add({ severity: 'error', summary: 'Lỗi', detail: 'Xóa thất bại' });
            console.error(err);
          },
        });
      },
    });
  }

  onSubmit() {
    const updateRole: Role = {
      ...this.role()!,
      ...this.roleForm.value,
    } as Role;

    if (this.headerDialog() === 'Add Role') {
      this.roleService.addRole(updateRole.roleName).subscribe({
        next: (res) => {
          console.log('Thêm thành công:', res);
          this.visible.set(false);
          this.roleService.getRoles().subscribe((rolesUpdate) => {
            this.roles.set(rolesUpdate);
          });
        },
        error: (err) => {
          console.error('Lỗi Them:', err);
        },
      });
    } else if (this.headerDialog() === 'Edit Role') {
      this.roleService.updateRole(updateRole).subscribe({
        next: (res) => {
          console.log('Cập nhật thành công:', res);
          // this.user.set(res);
          this.visible.set(false);
          this.roles.update((oRoles) =>
            oRoles.map((r) => (r.roleId === updateRole.roleId ? updateRole : r))
          );
        },
        error: (err) => {
          console.error('Lỗi cập nhật:', err);
        },
      });
    }
  }
}
