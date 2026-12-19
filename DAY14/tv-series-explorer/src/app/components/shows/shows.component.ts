import { Component, OnInit, inject } from '@angular/core';

import { FormsModule } from '@angular/forms';

import { Show } from '../../models/show';

import { ShowService } from '../../services/show.service';

import { ShowCardComponent } from '../show-card/show-card.component';

@Component({

  selector: 'app-shows',

  standalone: true,

  imports: [

    FormsModule,

    ShowCardComponent

  ],

  templateUrl: './shows.component.html',

  styleUrl: './shows.component.css'

})

export class ShowsComponent implements OnInit {

  private showService = inject(ShowService);

  shows: Show[] = [];

  filteredShows: Show[] = [];

  searchText = '';

  selectedLanguage = '';

  selectedGenre = '';

  selectedRating = '';

  selectedStatus = '';

  loading = false;

  errorMessage = '';

  ngOnInit(): void {

    this.loadShows();

  }

  // Fetch all shows

  loadShows(): void {

    this.loading = true;

    this.errorMessage = '';

    this.showService.getAllShows().subscribe({

      next: (data) => {

        this.shows = data;

        this.filteredShows = data;

        this.loading = false;

      },

      error: () => {

        this.errorMessage = 'Unable to load TV shows. Please try again.';

        this.loading = false;

      }

    });

  }

  // Search shows

  searchShows(): void {

    const searchValue = this.searchText.trim();

    if (!searchValue) {

      this.applyFilters();

      return;

    }

    this.loading = true;

    this.errorMessage = '';

    this.showService.searchShows(searchValue).subscribe({

      next: (data) => {

        this.shows = data.map(item => item.show);

        this.loading = false;

        this.applyFilters();

      },

      error: () => {

        this.errorMessage = 'Unable to search shows. Please try again.';

        this.loading = false;

        this.filteredShows = [];

      }

    });

  }

  // Apply filters

  applyFilters(): void {

    this.filteredShows = this.shows.filter(show => {

      const languageMatch =

        !this.selectedLanguage ||

        show.language === this.selectedLanguage;

      const genreMatch =

        !this.selectedGenre ||

        show.genres.includes(this.selectedGenre);

      const ratingMatch =

        !this.selectedRating ||

        (show.rating?.average ?? 0) >= Number(this.selectedRating);

      const statusMatch =

        !this.selectedStatus ||

        show.status === this.selectedStatus;

      return (

        languageMatch &&

        genreMatch &&

        ratingMatch &&

        statusMatch

      );

    });

  }

  // Clear filters

  resetFilters(): void {

    this.searchText = '';

    this.selectedLanguage = '';

    this.selectedGenre = '';

    this.selectedRating = '';

    this.selectedStatus = '';

    this.loadShows();

  }

}
