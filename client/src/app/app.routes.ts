import { Routes } from '@angular/router';
import { TrackDetail } from './pages/track-detail/track-detail';
import { TrackList } from './pages/track-list/track-list';

export const routes: Routes = [
  { path: '', redirectTo: 'tracks', pathMatch: 'full' },
  { path: 'tracks', component: TrackList },
  { path: 'tracks/:id', component: TrackDetail },
  { path: '**', redirectTo: 'tracks' }
];
