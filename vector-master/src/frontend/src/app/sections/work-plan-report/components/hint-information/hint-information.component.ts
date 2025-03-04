import { Component } from '@angular/core';

@Component({
  selector: 'app-hint-information',
  templateUrl: './hint-information.component.html',
  styleUrls: ['./hint-information.component.scss']
})
export class HintInformationComponent {
  public hintOverlayVisible: boolean = false;

  public openHintDialog(): void {
    this.hintOverlayVisible = true;
  }

  public onOverlayDetach(): void {
    this.hintOverlayVisible = false;
  }
}
