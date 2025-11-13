import { Component } from '@angular/core';
import { MarsRoverComponent } from './components/mars-rover/mars-rover.component';

@Component({
  selector: 'app-root',
  imports: [MarsRoverComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'mars-rover-ui';
}
