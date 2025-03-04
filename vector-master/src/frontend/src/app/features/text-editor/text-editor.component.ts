import { ChangeDetectionStrategy, Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { DESCRIPTION_MAX_LENGTH } from '@app/constants/description-max-length.const';
import { isNullOrUndefined } from '@app/functions';
import { Subscription } from 'rxjs';
import { distinctUntilChanged, filter } from 'rxjs/operators';

@Component({
  selector: 'app-text-editor',
  templateUrl: './text-editor.component.html',
  styleUrls: ['./text-editor.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => TextEditorComponent),
      multi: true
    }
  ]
})
export class TextEditorComponent implements ControlValueAccessor {
  public readonly control: FormControl = new FormControl(null);
  public onChange: (value: string) => void;
  public onTouched: () => void;

  @Input()
  public maxLength: number = DESCRIPTION_MAX_LENGTH;

  @Input()
  public height: number;

  @Input()
  public placeholder: string;

  @Input()
  public theme: 'snow' | 'bubble' = 'snow';
  public readonly editorToolbar: {} = {
    toolbar: [
      ['bold', 'italic', 'underline'],
      [{ list: 'ordered' }, { list: 'bullet' }],
      [{ size: ['small', false, 'large', 'huge'] }],
      [{ color: [] }, { background: [] }]
    ]
  };

  private readonly subscription: Subscription = new Subscription();

  constructor() {
    this.subscription.add(this.handleControlValueChanges());
  }
  public deleteExceedingText(event: any): void {
    if (event.editor.getLength() > this.maxLength) {
      event.editor.deleteText(this.maxLength, event.editor.getLength());
    }
  }

  public writeValue(value: string): void {
    this.control.setValue(value);
  }
  public registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  public registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  private handleControlValueChanges(): Subscription {
    return this.control.valueChanges
      .pipe(
        distinctUntilChanged(),
        filter(() => !isNullOrUndefined(this.onChange))
      )
      .subscribe((value: string) => this.onChange(value));
  }
}
