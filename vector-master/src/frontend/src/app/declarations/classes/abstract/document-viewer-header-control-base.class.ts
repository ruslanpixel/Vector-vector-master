import { BodyController } from '@app/declarations/interfaces/body-controller.interface';
import { DocumentViewerService } from '@app/features/document-viewer/services/document-viewer.service';

export abstract class DocumentViewerHeaderControlBase {
  constructor(protected documentViewerService: DocumentViewerService) {
    const controllers: BodyController[] = this.setControllers();
    this.documentViewerService.bodyControllers.push(...controllers);
  }

  protected abstract setControllers(): BodyController[];
}
