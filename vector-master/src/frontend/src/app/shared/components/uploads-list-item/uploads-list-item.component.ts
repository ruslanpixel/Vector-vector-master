import { Component, EventEmitter, Input, Output } from '@angular/core';
import { UploadingStateEnum } from '@app/declarations';
import { AttachedFile } from '@app/declarations/classes/common/attached-file.class';

@Component({
  selector: 'app-uploads-list-item',
  templateUrl: './uploads-list-item.component.html',
  styleUrls: ['./uploads-list-item.component.scss']
})
export class UploadsListItemComponent {
  public uploadState: any = UploadingStateEnum;

  @Output()
  public removed: EventEmitter<void> = new EventEmitter();

  @Input()
  public item: AttachedFile;
}
