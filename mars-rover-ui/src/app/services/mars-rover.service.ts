import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface RoverInput {
  position: string;
  commands: string;
}

export interface Plateau {
  x: number;
  y: number;
}

export interface RoverRequest {
  plateau: Plateau;
  rovers: RoverInput[];
}

export interface SimulateRequest {
  input?: string;
  plateau?: Plateau;
  rovers?: RoverInput[];
}

export interface RoverResult {
  results: string[];
}

export interface ErrorResponse {
  error: string;
  details?: string;
}

@Injectable({
  providedIn: 'root'
})
export class MarsRoverService {
  private apiUrl = 'https://localhost:7193/api/rovers';

  constructor(private http: HttpClient) {}

  simulate(request: SimulateRequest): Observable<RoverResult> {
    return this.http.post<RoverResult>(`${this.apiUrl}/simulate`, request);
  }

  execute(request: RoverRequest): Observable<RoverResult> {
    return this.http.post<RoverResult>(`${this.apiUrl}/execute`, request);
  }
}
