import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-identity',
  templateUrl: 'identity.component.html',
  styleUrl: 'identity.component.cs',
  imports: [RouterOutlet, RouterLink],
})
export class IdentityComponent {}
