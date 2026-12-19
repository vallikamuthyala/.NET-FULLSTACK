export interface Show {

  id: number;

  name: string;

  language: string | null;

  genres: string[];

  rating: {
    average: number | null;
  };

  runtime: number | null;

  status: string | null;

  image: {
    medium: string;
    original: string;
  } | null;

  summary: string | null;

  premiered: string | null;

  officialSite: string | null;

}
