import {
  Component,
  Input,
  Output,
  EventEmitter
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie';

import { MovieHighlightDirective } from '../../directives/movie-highlight';

import { TrendingMovieDirective } from '../../directives/trending-movie';

import { DiscountPricePipe } from '../../pipes/discount-price-pipe';

@Component({

  selector: 'app-movie-card',

  standalone: true,

  imports: [
    CommonModule,
    MovieHighlightDirective,
    TrendingMovieDirective,
    DiscountPricePipe
  ],

  templateUrl: './movie-card.html',

  styleUrl: './movie-card.css'

})

export class MovieCard {

  @Input() movie!: Movie;

  @Output() book = new EventEmitter<Movie>();

  @Output() view = new EventEmitter<Movie>();

  get ratingColor(): string {

    if (this.movie.rating >= 8) {

      return 'green';

    }

    else if (this.movie.rating >= 5) {

      return 'orange';

    }

    else {

      return 'red';

    }

  }

  get priceColor(): string {

    return this.movie.discountPercentage > 0
      ? 'green'
      : 'black';

  }

  bookTicket(): void {

    this.book.emit(this.movie);

  }

  viewDetails(): void {

    this.view.emit(this.movie);

  }

}