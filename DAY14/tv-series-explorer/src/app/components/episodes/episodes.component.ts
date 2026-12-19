import { Component, OnInit, inject } from '@angular/core';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { DatePipe } from '@angular/common';

import { Episode } from '../../models/episode';

import { ShowService } from '../../services/show.service';

import { RuntimeFormatPipe } from '../../pipes/runtime-format.pipe';

import { ShortDescriptionPipe } from '../../pipes/short-description.pipe';
import { FormsModule } from '@angular/forms';

@Component({

  selector: 'app-episodes',

  standalone: true,

imports: [
  FormsModule,
  RouterLink,
  DatePipe,
  RuntimeFormatPipe,
  ShortDescriptionPipe
],

  templateUrl: './episodes.component.html',

  styleUrl: './episodes.component.css'

})

export class EpisodesComponent implements OnInit {

  private route = inject(ActivatedRoute);

  private showService = inject(ShowService);

  episodes: Episode[] = [];

  filteredEpisodes: Episode[] = [];

  selectedSeason = '';

  seasons: number[] = [];

  showId = 0;

  loading = false;

  errorMessage = '';

  ngOnInit(): void {

    this.showId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    this.loadEpisodes();

  }

  loadEpisodes(): void {

    this.loading = true;

    this.showService.getEpisodesByShowId(this.showId).subscribe({

      next: (data) => {

        this.episodes = data;

        this.filteredEpisodes = data;

        this.seasons = [...new Set(
          data.map(episode => episode.season)
        )].sort((a, b) => a - b);

        this.loading = false;

      },

      error: () => {

        this.errorMessage = 'Unable to load episodes.';

        this.loading = false;

      }

    });

  }

  filterBySeason(): void {

    if (!this.selectedSeason) {

      this.filteredEpisodes = this.episodes;

      return;

    }

    this.filteredEpisodes = this.episodes.filter(

      episode => episode.season === Number(this.selectedSeason)

    );

  }

}
