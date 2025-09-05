export interface Permission {
  name: string;
  label: string;
  checked: boolean;
  children?: Permission[];
}
