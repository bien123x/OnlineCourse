import { Component, inject, OnInit, signal } from '@angular/core';
import { ConfirmationService, MessageService } from 'primeng/api';
import { TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { User } from '../../core/model/user';
import { DialogModule } from 'primeng/dialog';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { IftaLabelModule } from 'primeng/iftalabel';
import { DatePicker } from 'primeng/datepicker';
import { map } from 'rxjs';
import { DatePipe } from '@angular/common';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { UserSevice } from '../../core/service/user.service';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-user',
  templateUrl: 'user.component.html',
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
    DatePicker,
    DatePipe,
    ConfirmDialogModule,
    ToastModule,
  ],
  providers: [MessageService, ConfirmationService],
})
export class UserComponent implements OnInit {
  private userService = inject(UserSevice);
  private fb = inject(FormBuilder);
  private confirmationService = inject(ConfirmationService);
  private messageService = inject(MessageService);

  user = signal<User | null>(null);
  userForm = this.fb.group({
    userName: [this.user()?.userName, Validators.required],
    email: [this.user()?.email, Validators.email],
    fullName: [this.user()?.fullName, Validators.required],
    dateOfBirth: [this.user()?.dateOfBirth, Validators.required],
  });

  users = signal<User[]>([]);
  visible = signal<boolean>(false);
  headerDialog = signal<string>('');
  maxDate: Date = new Date();

  ngOnInit(): void {
    this.userService
      .getUsers()
      .pipe(
        map((users) =>
          users.map((u) => ({
            ...u,
            dateOfBirth: new Date(u.dateOfBirth),
          }))
        )
      )
      .subscribe((res) => {
        this.users.set(res);
        console.log(res);
      });
    this.maxDate = new Date();
  }
  newUser() {
    this.headerDialog.set('Add User');
    this.userForm.reset();
    this.visible.set(true);
  }

  editUser(user: User) {
    this.user.set(user);
    this.userForm.patchValue(user);
    this.headerDialog.set('Edit User');
    this.visible.set(true);
  }

  deleteUser(user: User) {
    this.confirmationService.confirm({
      message: `Bạn có chắc muốn xóa user "${user.userName}"?`,
      header: 'Xác nhận xóa',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Xóa',
      rejectLabel: 'Hủy',
      accept: () => {
        this.userService.deleteUser(user.userId).subscribe({
          next: () => {
            this.users.update((oUsers) => oUsers.filter((u) => u.userId !== user.userId));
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
    const updatedUser: User = {
      ...this.user()!, // giữ lại userId hoặc field khác
      ...this.userForm.value, // ghi đè bằng dữ liệu form
    } as User;
    if (this.headerDialog() === 'Edit User') {
      this.userService.updateUser(updatedUser).subscribe({
        next: (res) => {
          console.log('Cập nhật thành công:', res);
          // this.user.set(res);
          this.visible.set(false);
          this.users.update((oUsers) =>
            oUsers.map((u) => (u.userId === updatedUser.userId ? updatedUser : u))
          );
        },
        error: (err) => {
          console.error('Lỗi cập nhật:', err);
        },
      });
    } else if (this.headerDialog() === 'Add User') {
      this.userService.addUser(updatedUser).subscribe({
        next: (res) => {
          console.log('Thêm thành công:', res);
          this.visible.set(false);
          this.users.update((oUsers) => [...oUsers, res]);
        },
        error: (err) => {
          console.error('Lỗi cập nhật:', err);
        },
      });
    }
  }
}
