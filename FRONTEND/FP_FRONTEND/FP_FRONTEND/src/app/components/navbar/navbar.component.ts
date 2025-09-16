import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import {Router , RouterLink} from '@angular/router';


@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent {

  Role : string | null = this.authService.getUserRole();

  constructor(public authService: AuthService,public router : Router) {}

  logout(): void {
    this.authService.logout();
  }

}
