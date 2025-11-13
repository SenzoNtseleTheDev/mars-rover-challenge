import { Component } from '@angular/core';
import { NgIf, NgFor } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MarsRoverService, ErrorResponse } from '../../services/mars-rover.service';

@Component({
  selector: 'app-mars-rover',
  standalone: true,
  templateUrl: './mars-rover.component.html',
  styleUrls: ['./mars-rover.component.css'],
  imports: [NgIf, NgFor, FormsModule]
})
export class MarsRoverComponent {
  inputMode: 'multiline' | 'form' = 'multiline';
  multilineInput: string = '';
  formPlateau: string = '';
  formPosition: string = '';
  formCommands: string = '';
  
  results: string[] = [];
  error: string | null = null;
  isLoading: boolean = false;

  constructor(private roverService: MarsRoverService) {}

  onSubmit() {
    this.error = null;
    this.results = [];
    this.isLoading = true;

    if (this.inputMode === 'multiline') {
      this.simulateMultiline();
    } else {
      this.simulateForm();
    }
  }

  private simulateMultiline() {
    if (!this.multilineInput.trim()) {
      this.error = 'Please provide input.';
      this.isLoading = false;
      return;
    }

    this.roverService.simulate({ input: this.multilineInput }).subscribe({
      next: (response) => {
        this.results = response.results;
        this.isLoading = false;
      },
      error: (err) => {
        this.handleError(err);
        this.isLoading = false;
      }
    });
  }

  private simulateForm() {
    const plateauParts = this.formPlateau.trim().split(/\s+/);
    if (plateauParts.length !== 2) {
      this.error = 'Invalid plateau format. Expected: X Y (e.g., 5 5)';
      this.isLoading = false;
      return;
    }

    const plateau = {
      x: parseInt(plateauParts[0], 10),
      y: parseInt(plateauParts[1], 10)
    };

    if (isNaN(plateau.x) || isNaN(plateau.y)) {
      this.error = 'Plateau coordinates must be valid numbers.';
      this.isLoading = false;
      return;
    }

    const request = {
      plateau: plateau,
      rovers: [
        {
          position: this.formPosition,
          commands: this.formCommands
        }
      ]
    };

    // Use execute endpoint for form input (typed JSON)
    this.roverService.execute(request).subscribe({
      next: (response) => {
        this.results = response.results;
        this.isLoading = false;
      },
      error: (err) => {
        this.handleError(err);
        this.isLoading = false;
      }
    });
  }

  private handleError(err: any) {
    if (err.error && typeof err.error === 'object') {
      const errorResponse = err.error as ErrorResponse;
      this.error = errorResponse.details || errorResponse.error || 'An error occurred.';
    } else if (err.error && typeof err.error === 'string') {
      this.error = err.error;
    } else if (err.message) {
      this.error = err.message;
    } else {
      this.error = 'Error communicating with backend. Please ensure the backend is running.';
    }
  }

  setInputMode(mode: 'multiline' | 'form') {
    this.inputMode = mode;
    this.error = null;
    this.results = [];
  }

  loadExample() {
    this.multilineInput = `5 5
1 2 N
LMLMLMLMM
3 3 E
MMRMMRMRRM`;
    this.inputMode = 'multiline';
  }
}
