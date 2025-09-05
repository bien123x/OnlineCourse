import { Component, input } from '@angular/core';
import { MenuItem } from 'primeng/api';
import { SplitButton } from 'primeng/splitbutton';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-spilt-button',
  templateUrl: 'splitbutton.component.html',
  imports: [SplitButton, ToastModule],
})
export class SplitButtonComponent {
  items = input<MenuItem[]>();
}
