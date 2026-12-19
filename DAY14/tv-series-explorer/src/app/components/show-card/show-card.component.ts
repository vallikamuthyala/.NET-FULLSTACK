import { Component, Input } from '@angular/core';

import { RouterLink } from '@angular/router';

import { Show } from '../../models/show';

import { RatingStatusPipe } from '../../pipes/rating-status.pipe';

import { RuntimeFormatPipe } from '../../pipes/runtime-format.pipe';

import { GenreFormatPipe } from '../../pipes/genre-format.pipe';

import { ShowStatusPipe } from '../../pipes/show-status.pipe';

@Component({

  selector: 'app-show-card',

  standalone: true,

  imports: [

    RouterLink,

    RatingStatusPipe,

    RuntimeFormatPipe,

    GenreFormatPipe,

    ShowStatusPipe

  ],

  templateUrl: './show-card.component.html',

  styleUrl: './show-card.component.css'

})

export class ShowCardComponent {

  @Input() show!: Show;

}
