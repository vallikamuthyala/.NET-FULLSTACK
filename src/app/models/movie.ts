export interface Movie {

  movieId: number;

  movieName: string;

  moviePoster: string;

  language: string;

  genre: string;

  description: string;

  releaseDate: Date;

  duration: number;

  ticketPrice: number;

  discountPercentage: number;

  rating: number;

  availableSeats: number;

  totalSeats: number;

  status: 'Now Showing' | 'Coming Soon' | 'Housefull';

  showTimings: string[];

}