import { SafeUrl } from '@angular/platform-browser';

export namespace CounterpartiesActions {
  export class GetAll {
    public static readonly type: string = '[Counterparties] Get All';
  }

  export class GetImage {
    public static readonly type: string = '[Counterparties] Get Image';
    constructor(public counterparityId: string) {}
  }

  export class UpdateImageInStore {
    public static readonly type: string = '[Counterparties] Update Image In Store';
    constructor(public counterparityId: string, public imageUrl: SafeUrl) {}
  }

  export class PutImage {
    public static readonly type: string = '[Counterparties] Put Image';
    constructor(public counterparityId: string, public file: File) {}
  }

  export class DeleteImage {
    public static readonly type: string = '[Counterparties] Delete Image';
    constructor(public counterparityId: string) {}
  }
}
