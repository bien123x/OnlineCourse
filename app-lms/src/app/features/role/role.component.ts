import { Component, inject, OnChanges, OnInit, signal, SimpleChanges } from '@angular/core';
import { RoleService } from '../../core/service/role.service';
import { TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { DialogModule } from 'primeng/dialog';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { IftaLabelModule } from 'primeng/iftalabel';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { Role } from '../../core/model/role';
import { map } from 'rxjs';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { RolePermissionService } from '../../core/service/role-permission.service';
import { PERMISSION_GROUP } from '../../core/constant/permission';
import { FieldsetModule } from 'primeng/fieldset';
import { Checkbox } from 'primeng/checkbox';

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
    FieldsetModule,
    Checkbox,
  ],
  providers: [MessageService, ConfirmationService],
})
export class RoleComponent implements OnInit, OnChanges {
  private roleService = inject(RoleService);
  private fb = inject(FormBuilder);
  private fbpermission = inject(FormBuilder);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);
  private rolePermissionService = inject(RolePermissionService);

  roles = signal<Role[]>([]);
  role = signal<Role | undefined>(undefined);
  headerDialog = signal<string>('');
  visible = signal<boolean>(false);
  visiblePermission = signal<boolean>(false);

  allRolePermissions = signal<Role[]>([]);

  roleForm = this.fb.group({
    roleName: [this.role()?.roleName, Validators.required],
  });

  permissionGroups = PERMISSION_GROUP;
  formPermission!: FormGroup;

  ngOnInit(): void {
    this.roleService.getRoles().subscribe({
      next: (res) => {
        this.roles.set(res);
      },
      error: (err) => {
        console.log(err);
      },
    });

    this.rolePermissionService.getAllRolePermissions().subscribe((res) => {
      this.allRolePermissions.set(res);
    });

    this.buildForm();
  }

  buildForm() {
    const groupControls: any = {};
    this.permissionGroups.forEach((pg) => {
      pg.permissions.forEach((p) => {
        groupControls[p.key] = [false];
      });
    });

    this.formPermission = this.fbpermission.group(groupControls);
  }

  newRole() {
    this.headerDialog.set('Add Role');
    this.roleForm.reset();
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

  editRolePermission(role: Role) {
    const t = this.allRolePermissions().find(
      (rolePermissions) => rolePermissions.roleName === role.roleName
    );
    this.role.set(t);

    this.setPermissions(this.role()!.permissions!); // <-- patch giá trị vào form
    console.log(this.role());
    this.visiblePermission.set(true);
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

  submitPermissionForm() {
    const selectedPermissions = Object.keys(this.formPermission.value).filter(
      (key) => this.formPermission.value[key]
    );

    const updatedRole = {
      roleId: this.role()?.roleId,
      permissions: selectedPermissions,
    };

    console.log('Cập nhật role:', updatedRole);

    this.rolePermissionService
      .updateRolePermissions({
        roleId: updatedRole.roleId!,
        permissions: selectedPermissions,
      })
      .subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Thành công',
            detail: 'Cập nhật phân quyền thành công',
          });
          this.visiblePermission.set(false);

          // reload lại danh sách
          this.rolePermissionService.getAllRolePermissions().subscribe((res) => {
            this.allRolePermissions.set(res);
          });
        },
        error: (err) => {
          console.error(err);
          this.messageService.add({
            severity: 'error',
            summary: 'Lỗi',
            detail: 'Cập nhật phân quyền thất bại',
          });
        },
      });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['role'] && this.role()) {
      this.setPermissions(this.role()?.permissions || []);
    }
  }

  setPermissions(permissions: string[]) {
    // reset tất cả trước
    Object.keys(this.formPermission.controls).forEach((key) => {
      this.formPermission.get(key)?.setValue(false, { emitEvent: false });
    });

    // set lại theo role.permissions
    permissions.forEach((p) => {
      if (this.formPermission.get(p)) {
        this.formPermission.get(p)?.setValue(true, { emitEvent: false });
      }
    });
  }

  selectAll(groupName: string, isChecked: boolean) {
    const group = this.permissionGroups.find((pg) => pg.groupName === groupName);
    if (group) {
      group.permissions.forEach((p) => {
        this.formPermission.get(p.key)?.setValue(isChecked);
      });
    }
  }
}
