import {
  Directive,
  ElementRef,
  Input,
  OnChanges
} from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})

export class TrendingMovieDirective implements OnChanges {

  @Input() appTrendingMovie: number = 0;

  constructor(private element: ElementRef) {

  }

  ngOnChanges() {

    if (this.appTrendingMovie >= 8.5) {

      this.element.nativeElement.style.border =
        '3px solid #ffc107';

      this.element.nativeElement.style.boxShadow =
        '0 0 12px rgba(255,193,7,0.5)';

    }

  }

}
