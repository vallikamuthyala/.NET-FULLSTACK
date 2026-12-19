import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})

export class ShortDescriptionPipe implements PipeTransform {

  transform(
    description: string | null,
    limit: number = 100
  ): string {

    if (!description) {

      return 'Description not available';

    }

    // Remove HTML tags

    const plainText = description.replace(/<[^>]*>/g, '');

    // Shorten description

    if (plainText.length > limit) {

      return plainText.substring(0, limit) + '...';

    }

    return plainText;

  }

}
