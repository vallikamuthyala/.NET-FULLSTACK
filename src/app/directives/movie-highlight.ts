import {
  Directive,
  ElementRef,
  HostListener
} from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})

export class MovieHighlightDirective {

  constructor(private element: ElementRef) {

  }

  @HostListener('mouseenter')
  onMouseEnter() {

    this.element.nativeElement.style.backgroundColor = '#e3f2fd';

  }

  @HostListener('mouseleave')
  onMouseLeave() {

    this.element.nativeElement.style.backgroundColor = 'white';

  }

}