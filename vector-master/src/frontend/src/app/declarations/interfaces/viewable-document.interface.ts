import { Observable } from 'rxjs';

import { FileExtension } from '../enums';
import { Size } from './size.interface';

export interface ViewableDocument {
  extention: FileExtension;
  content: Blob;
  scale: number;
  defaultScale: number;
  optimalScale: number;
  pageNumber: number;
  pageCount: number;
  documentViewSize: Size;
  defaultSize: Size;
  currentSize: Size;
  render(canvas: HTMLCanvasElement): Observable<ViewableDocument>;
  resize(canvas: HTMLCanvasElement): Observable<void>;
}
