import { ChangeDetectionStrategy, Component, Input, OnChanges } from '@angular/core';
import { UserDisplayDataInterface } from '@app/declarations';
import { colorFromTextString, isNotNull, isNull, isNullOrUndefined } from '@app/functions';

@Component({
  selector: 'app-user-picture',
  templateUrl: './user-picture.component.html',
  styleUrls: ['./user-picture.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserPictureComponent implements OnChanges {
  @Input() public user: UserDisplayDataInterface;
  @Input() public sizePx: number = 36;
  @Input() public charsToShow: number = 2;

  public backgroundColor: string = `#000000`;
  public abbreviation: string = 'U';

  public ngOnChanges(): void {
    const dataKey: string = isNotNull(this.user) ? `${this.user.id}_background` : 'absract-user_background';
    this.setBackground(dataKey);
    this.setAbbreviation(this.user);
  }

  private setBackground(dataKey: string): void {
    const storedBackgroundColor: string = !isNullOrUndefined(this.getDataFromSessionStorage(dataKey))
      ? this.getDataFromSessionStorage(dataKey)
      : this.storeDataInSessionStorage(dataKey, this.generateBackgroundColor());
    this.backgroundColor = storedBackgroundColor;
  }

  private storeDataInSessionStorage(dataKey: string, data: string): string {
    sessionStorage.setItem(dataKey, data);
    return data;
  }

  private getDataFromSessionStorage(dataKey: string): string {
    return sessionStorage.getItem(dataKey);
  }

  private generateBackgroundColor(): string {
    return colorFromTextString(this.user.id);
  }

  private setAbbreviation(user: UserDisplayDataInterface): void {
    if (isNull(user)) {
      this.abbreviation = 'U';
      return;
    }
    const abbreviatedDisplayName: string = this.abbreviateName(user.displayName);
    const abbreviatedUserName: string = this.abbreviateName(user.userName);
    if (abbreviatedDisplayName.length !== 0) {
      this.abbreviation = abbreviatedDisplayName;
      return;
    }
    if (abbreviatedUserName.length !== 0) {
      this.abbreviation = abbreviatedUserName;
      return;
    }
    this.abbreviation = 'U';
  }

  private abbreviateName(name: string): string {
    if (isNull(name) || name.trim().length === 0) {
      return '';
    }
    const replaceRegexp: RegExp = new RegExp(/[\[\]]/, 'g');
    const sanitizedName: string = name.replace(replaceRegexp, '');
    const splitedBySpace: string = this.splitNameBy(sanitizedName, ' ');
    const splitedByDot: string = this.splitNameBy(sanitizedName, '.');
    return splitedByDot.length > splitedBySpace.length ? splitedByDot : splitedBySpace;
  }

  private splitNameBy(name: string, separator: string): string {
    return name
      .split(separator)
      .map(namePart => namePart.charAt(0))
      .splice(0, this.charsToShow)
      .reduce(
        (previousChar: string, currentChar: string) => `${isNotNull(previousChar) ? previousChar : ''}${currentChar}`
      );
  }
}
