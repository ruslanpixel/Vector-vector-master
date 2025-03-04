export interface DrawerConfig<dataT> {
  float: 'left' | 'right';
  data: dataT;
  hasBackdrop: boolean;
  closeOnBackdropClick: boolean;
}
