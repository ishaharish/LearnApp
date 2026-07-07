import { Component, ChangeDetectorRef } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet], // 🎯 Kept clean, removed SidebarComponent
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class AppComponent {
  title = 'learnui';

  constructor(private cdr: ChangeDetectorRef, private router: Router) {
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.cdr.detectChanges();
      });
  }
}