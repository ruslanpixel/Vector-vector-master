import { Component, EventEmitter, HostListener, Input, Output } from '@angular/core';

@Component({
  selector: 'app-drop-area',
  templateUrl: './drop-area.component.html',
  styleUrls: ['./drop-area.component.scss']
})
export class DropAreaComponent {
  @Input()
  public matIcon: string = 'cloud_upload';

  @Input()
  public text: string = 'Кликните или перенесите документы';

  @Input()
  public multiple: boolean = true;

  @Input()
  public accept: string = '';

  @Output()
  public dropped: EventEmitter<FileList> = new EventEmitter();

  @HostListener('drop', ['$event']) public onDrop($event: DragEvent): void {
    $event.preventDefault();
    this.dropped.emit($event.dataTransfer.files);
  }

  @HostListener('dragover', ['$event']) public onDragOver($event: DragEvent): void {
    $event.preventDefault();
  }

  @HostListener('dragleave', ['$event']) public onDragLeave($event: DragEvent): void {
    $event.preventDefault();
  }
}
