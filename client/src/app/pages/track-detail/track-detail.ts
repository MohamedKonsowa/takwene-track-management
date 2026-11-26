import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TrackDetails } from '../../models/track.models';
import { TrackService } from '../../services/track.service';

@Component({
  selector: 'app-track-detail',
  imports: [RouterLink, DatePipe],
  templateUrl: './track-detail.html'
})
export class TrackDetail {
  private readonly trackService = inject(TrackService);
  private readonly route = inject(ActivatedRoute);

  readonly track = signal<TrackDetails | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.trackService.getTrack(id).subscribe({
      next: track => {
        this.track.set(track);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(err.status === 404 ? 'Track not found.' : 'Could not load the track. Is the API running?');
        this.loading.set(false);
      }
    });
  }
}
