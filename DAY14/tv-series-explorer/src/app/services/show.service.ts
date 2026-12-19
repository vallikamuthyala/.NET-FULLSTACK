import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { Show } from '../models/show';

import { Episode } from '../models/episode';

@Injectable({
  providedIn: 'root'
})

export class ShowService {

  private http = inject(HttpClient);

  private baseUrl = 'https://api.tvmaze.com';

  // Get all shows

  getAllShows(): Observable<Show[]> {

    return this.http.get<Show[]>(
      `${this.baseUrl}/shows?page=0`
    );

  }

  // Get show by ID

  getShowById(id: number): Observable<Show> {

    return this.http.get<Show>(
      `${this.baseUrl}/shows/${id}`
    );

  }

  // Search shows

  searchShows(name: string): Observable<any[]> {

    return this.http.get<any[]>(
      `${this.baseUrl}/search/shows?q=${encodeURIComponent(name)}`
    );

  }

  // Get episodes

  getEpisodesByShowId(id: number): Observable<Episode[]> {

    return this.http.get<Episode[]>(
      `${this.baseUrl}/shows/${id}/episodes`
    );

  }

}
