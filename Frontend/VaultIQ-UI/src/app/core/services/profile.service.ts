import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface SaveProfileRequest {
  fullName: string;
  primaryGoal: string;
  budgetMax: number;
  timeCommitment: number;
  interests: string[];
  skills: { name: string, proficiency: string }[];
}

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  private apiUrl = 'http://localhost:5119/api/profile';

  constructor(private http: HttpClient) {}

  saveProfile(profileData: SaveProfileRequest): Observable<any> {
    return this.http.post(this.apiUrl, profileData, { withCredentials: true });
  }
}
