export interface Permission {
  key: string;
  lable: string;
}

export interface PermissionGroup {
  groupName: string;
  permissions: Permission[];
}

export const PERMISSION_GROUP: PermissionGroup[] = [
  {
    groupName: 'UserManagement',
    permissions: [
      { key: 'UsersView', lable: 'View' },
      { key: 'UsersCreate', lable: 'Create' },
      { key: 'UsersEdit', lable: 'Edit' },
      { key: 'UsersDelete', lable: 'Delete' },
    ],
  },
  {
    groupName: 'RoleManagement',
    permissions: [
      { key: 'RolesView', lable: 'View' },
      { key: 'RolesCreate', lable: 'Create' },
      { key: 'RolesEdit', lable: 'Edit' },
      { key: 'RolesDelete', lable: 'Delete' },
    ],
  },
  {
    groupName: 'CourseManagement',
    permissions: [
      { key: 'CoursesView', lable: 'View' },
      { key: 'CoursesCreate', lable: 'Create' },
      { key: 'CoursesEdit', lable: 'Edit' },
      { key: 'CoursesDelete', lable: 'Delete' },
    ],
  },
  {
    groupName: 'LessonManagement',
    permissions: [
      { key: 'LessonsView', lable: 'View' },
      { key: 'LessonsCreate', lable: 'Create' },
      { key: 'LessonsEdit', lable: 'Edit' },
      { key: 'LessonsDelete', lable: 'Delete' },
    ],
  },
  {
    groupName: 'EnrollmentManagement',
    permissions: [
      { key: 'EnrollmentsView', lable: 'View' },
      { key: 'EnrollmentsManage', lable: 'Manage' },
    ],
  },
  {
    groupName: 'PaymentManagement',
    permissions: [
      { key: 'PaymentsView', lable: 'View' },
      { key: 'PaymentsManage', lable: 'Manage' },
    ],
  },
  {
    groupName: 'Logs',
    permissions: [{ key: 'LogsView', lable: 'View' }],
  },
  {
    groupName: 'SystemManagement',
    permissions: [
      { key: 'SystemView', lable: 'View' },
      { key: 'SystemManage', lable: 'Manage' },
    ],
  },
];

// export const PERMISSIONS = {
//   UserManagement: {
//     View: 'UsersView',
//     Create: 'UsersCreate',
//     Edit: 'UsersEdit',
//     Delete: 'UsersDelete',
//   },

//   RoleManagement: {
//     View: 'RolesView',
//     Create: 'RolesCreate',
//     Edit: 'RolesEdit',
//     Delete: 'RolesDelete',
//   },

//   CourseManagement: {
//     View: 'CoursesView',
//     Create: 'CoursesCreate',
//     Edit: 'CoursesEdit',
//     Delete: 'CoursesDelete',
//   },

//   LessonManagement: {
//     View: 'LessonsView',
//     Create: 'LessonsCreate',
//     Edit: 'LessonsEdit',
//     Delete: 'LessonsDelete',
//   },

//   EnrollmentManagement: {
//     View: 'EnrollmentsView',
//     Manage: 'EnrollmentsManage',
//   },

//   PaymentManagement: {
//     View: 'PaymentsView',
//     Manage: 'PaymentsManage',
//   },

//   Logs: {
//     View: 'LogsView',
//   },

//   SystemManagement: {
//     View: 'SystemView',
//     Manage: 'SystemManage',
//   },
// };
