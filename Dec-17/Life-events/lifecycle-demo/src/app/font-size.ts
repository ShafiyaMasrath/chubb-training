import { Directive, signal, input, ElementRef, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appFontSize]',
})
export class FontSize {
  constructor(private el: ElementRef, private renderer: Renderer2) {
    this.renderer.setStyle(
      this.el.nativeElement,
      'font-size',
      '35px'
    );
  }
}
