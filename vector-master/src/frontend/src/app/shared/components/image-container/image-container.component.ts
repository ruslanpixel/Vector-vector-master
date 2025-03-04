import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { SafeUrl } from '@angular/platform-browser';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-image-container',
  templateUrl: './image-container.component.html',
  styleUrls: ['./image-container.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImageContainerComponent {
  @Input() public imageUrl: SafeUrl;
  @Input() public hasImage: boolean;
  @Input() public editorPermissions: string[] = [];

  @Output() public editImage: EventEmitter<void> = new EventEmitter();
  @Output() public deleteImage: EventEmitter<void> = new EventEmitter();

  public readonly canEdit$: BehaviorSubject<boolean> = new BehaviorSubject(false);
}
