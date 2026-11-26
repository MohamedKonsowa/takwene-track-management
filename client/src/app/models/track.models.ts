export type TrackStatus = 'draft' | 'submitted' | 'distributed';
export type DistributionStatus = 'pending' | 'live' | 'rejected';

export interface Track {
  id: number;
  title: string;
  artistId: number;
  artistName: string;
  isrc: string;
  releaseDate: string;
  genre: string;
  status: TrackStatus;
}

export interface TrackDistribution {
  dspId: number;
  dspName: string;
  status: DistributionStatus;
  submittedAt: string;
}

export interface TrackDetails extends Track {
  distributions: TrackDistribution[];
}
