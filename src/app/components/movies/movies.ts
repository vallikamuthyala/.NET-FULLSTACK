import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { FormsModule } from '@angular/forms';

import { Movie } from '../../models/movie';

import { MovieCard } from '../movie-card/movie-card';

@Component({

  selector: 'app-movies',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule,
    MovieCard
  ],

  templateUrl: './movies.html',

  styleUrl: './movies.css'

})

export class Movies {

  selectedLanguage: string = 'All';

  selectedStatus: string = 'All';

  selectedMovie: Movie | null = null;

  languages: string[] = [
    'Telugu',
    'Hindi',
    'English',
    'Tamil'
  ];

  movies: Movie[] = [

    {
      movieId: 1,
      movieName: 'Pushpa 2',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Pushpa+2',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'Pushpa Raj returns in an intense action drama filled with suspense, powerful characters and exciting moments.',
      releaseDate: new Date('2024-12-05'),
      duration: 200,
      ticketPrice: 250,
      discountPercentage: 10,
      rating: 8.7,
      availableSeats: 45,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM', '9:30 PM']
    },

    {
      movieId: 2,
      movieName: 'Kalki 2898 AD',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Kalki+2898+AD',
      language: 'Telugu',
      genre: 'Sci-Fi Action',
      description: 'A futuristic science fiction adventure inspired by Indian mythology and featuring a mysterious world.',
      releaseDate: new Date('2024-06-27'),
      duration: 181,
      ticketPrice: 300,
      discountPercentage: 15,
      rating: 8.5,
      availableSeats: 30,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['9:00 AM', '1:00 PM', '5:00 PM', '9:00 PM']
    },

    {
      movieId: 3,
      movieName: 'Devara',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Devara',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'An action-packed story about courage, power and a mysterious coastal village.',
      releaseDate: new Date('2024-09-27'),
      duration: 178,
      ticketPrice: 220,
      discountPercentage: 5,
      rating: 7.8,
      availableSeats: 0,
      totalSeats: 100,
      status: 'Housefull',
      showTimings: ['10:00 AM', '3:00 PM', '7:00 PM']
    },

    {
      movieId: 4,
      movieName: 'Salaar',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Salaar',
      language: 'Telugu',
      genre: 'Action',
      description: 'A powerful friendship and an extraordinary battle for control of a kingdom.',
      releaseDate: new Date('2023-12-22'),
      duration: 175,
      ticketPrice: 280,
      discountPercentage: 20,
      rating: 8.2,
      availableSeats: 60,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['11:00 AM', '2:30 PM', '6:30 PM']
    },

    {
      movieId: 5,
      movieName: 'Animal',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Animal',
      language: 'Hindi',
      genre: 'Crime Drama',
      description: 'A complicated relationship between a father and son leads to an intense story of revenge.',
      releaseDate: new Date('2023-12-01'),
      duration: 201,
      ticketPrice: 200,
      discountPercentage: 10,
      rating: 7.0,
      availableSeats: 25,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:30 AM', '2:30 PM', '7:30 PM']
    },

    {
      movieId: 6,
      movieName: 'Avengers',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Avengers',
      language: 'English',
      genre: 'Superhero Action',
      description: 'Earths greatest heroes unite to protect the world from powerful enemies.',
      releaseDate: new Date('2027-02-15'),
      duration: 180,
      ticketPrice: 350,
      discountPercentage: 0,
      rating: 9.0,
      availableSeats: 100,
      totalSeats: 100,
      status: 'Coming Soon',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM']
    },

    {
      movieId: 7,
      movieName: 'Leo',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=Leo',
      language: 'Tamil',
      genre: 'Action Thriller',
      description: 'A quiet cafe owner faces a mysterious past that changes his entire life.',
      releaseDate: new Date('2023-10-19'),
      duration: 164,
      ticketPrice: 180,
      discountPercentage: 25,
      rating: 7.5,
      availableSeats: 12,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['9:00 AM', '1:00 PM', '5:00 PM']
    },

    {
      movieId: 8,
      movieName: 'OG',
      moviePoster: 'https://placehold.co/400x550/292929/white?text=OG',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'A mysterious gangster returns to the city and creates a powerful story of action and suspense.',
      releaseDate: new Date('2027-03-20'),
      duration: 160,
      ticketPrice: 300,
      discountPercentage: 10,
      rating: 8.9,
      availableSeats: 100,
      totalSeats: 100,
      status: 'Coming Soon',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM']
    }

  ];

  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;

    });

  }

  bookTicket(movie: Movie): void {

    if (
      movie.status === 'Now Showing' &&
      movie.availableSeats > 0
    ) {

      movie.availableSeats--;

      if (movie.availableSeats === 0) {

        movie.status = 'Housefull';

      }

      alert(
        'Ticket booked successfully for ' +
        movie.movieName
      );

    }

  }

  viewMovie(movie: Movie): void {

    this.selectedMovie = movie;

  }

}
