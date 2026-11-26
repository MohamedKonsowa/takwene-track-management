import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Track, TrackDetails } from '../models/track.models';

@Injectable({ providedIn: 'root' })
export class TrackService {
  private readonly http = inject(HttpClient);

  // Relative URL: the Angular dev server proxies /api to the .NET API (see proxy.conf.json).
  private readonly baseUrl = '/api/tracks';

  getTracks(status?: string): Observable<Track[]> {
    let params = new HttpParams();
    if (status) {
      params = params.set('status', status);
    }
    return this.http.get<Track[]>(this.baseUrl, { params });
  }

  getTrack(id: number): Observable<TrackDetails> {
    return this.http.get<TrackDetails>(`${this.baseUrl}/${id}`);
  }
}
