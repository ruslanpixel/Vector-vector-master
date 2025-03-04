import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { DocumentRelationType } from '@app/declarations/enums/document-relation-type.enum';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-document-relation-type',
  templateUrl: './document-relation-type.component.html',
  styleUrls: ['./document-relation-type.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TranslatePipe, FormatTranslationKeyPipe]
})
export class DocumentRelationTypeComponent {
  @Input() public type: DocumentRelationType;
}
