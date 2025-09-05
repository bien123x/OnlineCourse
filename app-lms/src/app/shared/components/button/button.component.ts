import { Component, input, output } from '@angular/core';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-button',
  templateUrl: 'button.component.html',
  imports: [ButtonModule],
})
export class ButtonComponent {
  label = input<string>('');
  icon = input<string>('');

  btnClick = output<void>();

  onClick() {
    this.btnClick.emit();
  }
}
