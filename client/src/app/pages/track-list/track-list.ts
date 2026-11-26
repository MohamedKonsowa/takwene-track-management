import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Track, TrackStatus } from '../../models/track.models';
import { TrackService } from '../../services/track.service';

@Component({
  selector: 'app-track-list',
  imports: [RouterLink],
  templateUrl: './track-list.html'
})
export class TrackList {
  private readonly trackService = inject(TrackService);

  readonly statuses: TrackStatus[] = ['draft', 'submitted', 'distributed'];
  readonly selectedStatus = signal('');
  readonly tracks = signal<Track[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');

  constructor() {
    this.loadTracks();
  }

  onStatusChange(status: string): void {
    this.selectedStatus.set(status);
    this.loadTracks();
  }

  private loadTracks(): void {
    this.loading.set(true);
    this.error.set('');

    this.trackService.getTracks(this.selectedStatus()).subscribe({
      next: tracks => {
        this.tracks.set(tracks);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load tracks. Is the API running?');
        this.loading.set(false);
      }
    });
  }
}
