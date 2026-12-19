import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'genreFormat',
  standalone: true
})

export class GenreFormatPipe implements PipeTransform {

  transform(genres: string[] | null): string {

    if (!genres || genres.length === 0) {

      return 'No Genres Available';

    }

    return genres.join(' | ');

  }

}
