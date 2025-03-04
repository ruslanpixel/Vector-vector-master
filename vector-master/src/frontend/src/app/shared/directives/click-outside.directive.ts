import { AfterViewInit, Directive, ElementRef, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { timer } from 'rxjs';

@Directive({
  selector: '[appClickOutside]'
})
export class ClickOutsideDirective implements AfterViewInit {
  private initialized: boolean = false;

  @Input()
  public delayClickOutsideInit: boolean = false;

  @Output()
  public clickOutside: EventEmitter<MouseEvent> = new EventEmitter<MouseEvent>();

  constructor(private readonly elementRef: ElementRef) {}

  public ngAfterViewInit(): void {
    this.initialized = !this.delayClickOutsideInit;
    if (this.delayClickOutsideInit) {
      timer(1000).subscribe(() => {
        this.initialized = true;
      });
    }
  }

  @HostListener('document:mousedown', ['$event'])
  public onClick(event: MouseEvent): void {
    if (!this.initialized) {
      return;
    }

    const element: any = this.elementRef.nativeElement;
    const clickedInside: boolean = element.contains(event.target) || ClickOutsideDirective.overlaps(event, element);
    if (!clickedInside) {
      this.clickOutside.emit(event);
    }
  }

  private static overlaps(event: MouseEvent, element: HTMLElement): boolean {
    const x: number = event.clientX;
    const y: number = event.clientY;
    const minX: number = element.offsetLeft;
    const maxX: number = element.offsetLeft + element.offsetWidth;
    const minY: number = element.offsetTop;
    const maxY: number = element.offsetTop + element.offsetHeight;
    return x < maxX && x > minX && y < maxY && y > minY;
  }
}
