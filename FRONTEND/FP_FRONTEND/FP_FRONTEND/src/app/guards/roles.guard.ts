import { Injectable } from "@angular/core";
import { CanActivate, Router } from "@angular/router";
import { AuthService } from "../services/auth.service";

@Injectable({
    providedIn: 'root'
})
export class RoleGuard implements CanActivate {
    constructor(private authService: AuthService, private router: Router) {}
    canActivate(route: any): boolean {
        const expectedRoles = route.data.roles;
        const userRole = this.authService.getUserRole();
        if (!this.authService.isAuthenticated() || (expectedRoles && !expectedRoles.includes(userRole))) {
            this.router.navigate(['/login']);
            return false;
        }   
        return true;
    }
}