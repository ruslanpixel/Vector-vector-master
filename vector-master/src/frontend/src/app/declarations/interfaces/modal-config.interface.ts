export interface ModalConfig<dataT> {
  data: dataT;
  hasBackdrop: boolean;
  closeOnBackdropClick: boolean;
  isBackdropTransparent?: boolean;
  position?: [number, number];
  viewportMarginPx?: number;
}
