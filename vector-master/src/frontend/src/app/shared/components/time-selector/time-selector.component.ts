import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  HostListener,
  Input,
  OnDestroy,
  Output,
  ViewEncapsulation
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { createNumberArray, getHoursAndMinutesFromMinutes, isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, combineLatest, Observable, ReplaySubject, Subscription } from 'rxjs';
import { distinctUntilChanged, map, take, withLatestFrom } from 'rxjs/operators';

type SliderType = 'hours' | 'minutes';

const MINUTES_IN_HOUR: number = 60;
const INPUT_KEYS_MAX_LENGTH: number = 4;
const BACKSPACE_KEY: string = 'Backspace';
const ENTER_KEY: string = 'Enter';

interface SliderParams {
  topPx: number;
  wheelDelta: number;
  maxValue: number;
  values: number[];
}

@Component({
  selector: 'app-time-selector',
  templateUrl: './time-selector.component.html',
  styleUrls: ['./time-selector.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: TimeSelectorComponent,
      multi: true
    }
  ]
})
export class TimeSelectorComponent implements ControlValueAccessor, OnDestroy {
  @Output() public readonly saved: EventEmitter<number> = new EventEmitter();
  @Output() public readonly cleared: EventEmitter<void> = new EventEmitter();

  private readonly maxMinutes$: ReplaySubject<number> = new ReplaySubject(1);
  @Input() public set maxMinutes(minutes: number) {
    this.maxMinutes$.next(minutes);
  }

  private readonly inputMinutes$: ReplaySubject<number> = new ReplaySubject(1);

  private keyboardKeys: string = '';

  private readonly slidersParams$: BehaviorSubject<Map<SliderType, SliderParams>> = new BehaviorSubject(
    new Map([
      ['hours', { topPx: 0, wheelDelta: 0, maxValue: 0, values: [0] }],
      ['minutes', { topPx: 0, wheelDelta: 0, maxValue: 0, values: [0] }]
    ])
  );

  public readonly hoursTopPx$: Observable<number> = this.slidersParams$.pipe(
    map((slidersParams: Map<SliderType, SliderParams>) => slidersParams.get('hours').topPx),
    distinctUntilChanged()
  );

  public readonly minutesTopPx$: Observable<number> = this.slidersParams$.pipe(
    map((slidersParams: Map<SliderType, SliderParams>) => slidersParams.get('minutes').topPx),
    distinctUntilChanged()
  );

  public readonly hoursValue$: Observable<number> = this.hoursTopPx$.pipe(
    map((hoursTopPx: number) => TimeSelectorComponent.getValueByTopPx(hoursTopPx)),
    distinctUntilChanged()
  );
  public readonly minutesValue$: Observable<number> = this.minutesTopPx$.pipe(
    map((minutesTopPx: number) => TimeSelectorComponent.getValueByTopPx(minutesTopPx)),
    distinctUntilChanged()
  );

  public readonly hoursValues$: Observable<number[]> = this.slidersParams$.pipe(
    map((slidersParams: Map<SliderType, SliderParams>) => createNumberArray(slidersParams.get('hours').maxValue))
  );

  public readonly minutesValues$: Observable<number[]> = combineLatest([this.hoursValue$, this.slidersParams$]).pipe(
    map(([hoursValue, slidersParams]: [number, Map<SliderType, SliderParams>]) => {
      const maxHoursValue: number = slidersParams.get('hours').maxValue;
      const maxMinutesValue: number = slidersParams.get('minutes').maxValue;
      if (maxHoursValue === hoursValue) {
        return createNumberArray(maxMinutesValue);
      }
      return createNumberArray(TimeSelectorComponent.maxMinutesValue);
    })
  );

  private readonly outputMinutes$: Observable<number> = combineLatest([this.hoursValue$, this.minutesValue$]).pipe(
    map(([hoursValue, minutesValue]: [number, number]) =>
      TimeSelectorComponent.getOutputMinutes(hoursValue, minutesValue)
    ),
    distinctUntilChanged()
  );

  private onChange: (minutes: number) => void;

  private readonly subscription: Subscription = new Subscription();

  private static readonly stepPx: number = 16;
  private static readonly maxMinutesValue: number = 59;

  constructor() {
    this.subscription.add(this.handleInputValuesChanged()).add(this.handleHoursValueChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public registerOnChange(fn: (minutes: number) => void): void {
    this.onChange = fn;
  }

  public registerOnTouched(): void {
    // not implemented
  }

  public writeValue(minutes: number): void {
    if (isNullOrUndefined(minutes)) {
      return;
    }
    this.inputMinutes$.next(minutes);
  }

  public save(): void {
    this.outputMinutes$.pipe(take(1)).subscribe((outputMinutes: number) => {
      if (!isNullOrUndefined(this.onChange)) {
        this.onChange(outputMinutes);
      }
      this.saved.emit(outputMinutes);
    });
  }

  public clear(): void {
    this.keyboardKeys = '';
    this.setMinutes(0);
    this.cleared.emit();
  }

  public hoursSliderWheelHandler(event: WheelEvent): void {
    event.preventDefault();

    this.slidersParams$.pipe(take(1)).subscribe((slidersParams: Map<SliderType, SliderParams>) => {
      const sliderParams: SliderParams = slidersParams.get('hours');
      sliderParams.wheelDelta += event.deltaY / 2;

      const stepPx: number = TimeSelectorComponent.stepPx;

      if (sliderParams.wheelDelta < -stepPx) {
        sliderParams.topPx += stepPx;

        if (sliderParams.topPx > 0) {
          sliderParams.topPx = 0;
        }
        sliderParams.wheelDelta = 0;
      }
      if (sliderParams.wheelDelta > stepPx) {
        sliderParams.topPx -= stepPx;

        const sliderMaxValue: number = sliderParams.maxValue;
        const sliderMaxTopPx: number = TimeSelectorComponent.getTopPxByValue(sliderMaxValue);
        if (sliderParams.topPx < sliderMaxTopPx) {
          sliderParams.topPx = sliderMaxTopPx;
        }
        sliderParams.wheelDelta = 0;
      }
      slidersParams.set('hours', sliderParams);
      this.slidersParams$.next(slidersParams);
    });
  }

  public minutesSliderWheelHandler(event: WheelEvent): void {
    event.preventDefault();

    this.slidersParams$
      .pipe(take(1), withLatestFrom(this.minutesValues$))
      .subscribe(([slidersParams, minutesValues]: [Map<SliderType, SliderParams>, number[]]) => {
        const minutesStep: number = 15;

        const sliderParams: SliderParams = slidersParams.get('minutes');
        sliderParams.wheelDelta += (event.deltaY * minutesStep) / 2;

        const stepPx: number = TimeSelectorComponent.stepPx * minutesStep;

        if (sliderParams.wheelDelta < -stepPx) {
          sliderParams.topPx += stepPx;

          const modulo: number = sliderParams.topPx % stepPx;
          const delta: number = modulo !== 0 ? stepPx + modulo : 0;
          sliderParams.topPx -= delta;

          if (sliderParams.topPx > 0) {
            sliderParams.topPx = 0;
          }
          sliderParams.wheelDelta = 0;
        }
        if (sliderParams.wheelDelta > stepPx) {
          sliderParams.topPx -= stepPx;

          const modulo: number = sliderParams.topPx % stepPx;
          const delta: number = modulo !== 0 ? modulo : 0;
          sliderParams.topPx -= delta;

          const sliderMaxValue: number = minutesValues.length - 1;
          const sliderMaxTopPx: number = TimeSelectorComponent.getTopPxByValue(sliderMaxValue);
          if (sliderParams.topPx < sliderMaxTopPx) {
            sliderParams.topPx = sliderMaxTopPx;
          }
          sliderParams.wheelDelta = 0;
        }
        slidersParams.set('minutes', sliderParams);
        this.slidersParams$.next(slidersParams);
      });
  }

  @HostListener('document:keyup', ['$event'])
  public keyUpHandler(event: KeyboardEvent): void {
    const key: string = event.key;

    const isNumber: boolean = !Number.isNaN(Number.parseFloat(key));
    const isEnter: boolean = key === ENTER_KEY;
    const isBackspace: boolean = key === BACKSPACE_KEY;

    if (isEnter) {
      this.save();
    }

    if (!isNumber && !isBackspace) {
      return;
    }

    if (isNumber) {
      this.keyboardKeys = this.keyboardKeys.length < INPUT_KEYS_MAX_LENGTH ? this.keyboardKeys + key : '';
    }
    if (isBackspace) {
      this.keyboardKeys = this.keyboardKeys.length > 0 ? this.keyboardKeys.slice(0, -1) : '';
    }
    const totalMinutes: number = TimeSelectorComponent.getMinutesFromKeyboardKeys(this.keyboardKeys);
    this.setMinutes(totalMinutes);
  }

  private handleInputValuesChanged(): Subscription {
    return combineLatest([this.maxMinutes$, this.inputMinutes$])
      .pipe(withLatestFrom(this.slidersParams$))
      .subscribe(([[maxMinutes, inputMinutes], slidersParams]: [[number, number], Map<SliderType, SliderParams>]) => {
        const minutes: number = maxMinutes + inputMinutes;
        const [inputConvertedHours, inputConvertadMinutes]: [number, number] = getHoursAndMinutesFromMinutes(
          inputMinutes
        );
        const [maxConvertedHours, maxConvertedMinutes]: [number, number] = getHoursAndMinutesFromMinutes(minutes);

        const hoursParams: SliderParams = slidersParams.get('hours');
        slidersParams.set('hours', {
          ...hoursParams,
          topPx: TimeSelectorComponent.getTopPxByValue(inputConvertedHours),
          maxValue: maxConvertedHours
        });

        const minutesParams: SliderParams = slidersParams.get('minutes');
        slidersParams.set('minutes', {
          ...minutesParams,
          topPx: TimeSelectorComponent.getTopPxByValue(inputConvertadMinutes),
          maxValue: maxConvertedMinutes
        });
        this.slidersParams$.next(slidersParams);
      });
  }

  private handleHoursValueChanges(): Subscription {
    return this.hoursValue$
      .pipe(withLatestFrom(this.slidersParams$))
      .subscribe(([hoursValue, slidersParams]: [number, Map<SliderType, SliderParams>]) => {
        const maxHoursValue: number = slidersParams.get('hours').maxValue;
        if (maxHoursValue === hoursValue) {
          slidersParams.set('minutes', {
            ...slidersParams.get('minutes'),
            topPx: 0
          });
          this.slidersParams$.next(slidersParams);
        }
      });
  }

  private setMinutes(minutes: number): void {
    let [convertedHours, convertadMinutes]: [number, number] = getHoursAndMinutesFromMinutes(minutes);

    this.slidersParams$.pipe(take(1)).subscribe((slidersParams: Map<SliderType, SliderParams>) => {
      const hoursParams: SliderParams = slidersParams.get('hours');
      if (convertedHours > hoursParams.maxValue) {
        convertedHours = hoursParams.maxValue;
      }
      slidersParams.set('hours', {
        ...hoursParams,
        topPx: TimeSelectorComponent.getTopPxByValue(convertedHours)
      });

      const minutesParams: SliderParams = slidersParams.get('minutes');
      const maxMinutes: number = convertedHours === hoursParams.maxValue ? minutesParams.maxValue : MINUTES_IN_HOUR - 1;
      if (convertadMinutes > maxMinutes) {
        convertadMinutes = minutesParams.maxValue;
      }
      slidersParams.set('minutes', {
        ...minutesParams,
        topPx: TimeSelectorComponent.getTopPxByValue(convertadMinutes)
      });
      this.slidersParams$.next(slidersParams);
    });
  }

  private static getValueByTopPx(scrollTopPx: number): number {
    return -scrollTopPx / TimeSelectorComponent.stepPx;
  }

  private static getTopPxByValue(value: number): number {
    return -value * TimeSelectorComponent.stepPx;
  }

  private static getOutputMinutes(hoursValue: number, minutesValue: number): number {
    return hoursValue * MINUTES_IN_HOUR + minutesValue;
  }

  private static getMinutesFromKeyboardKeys(keyboardKeys: string): number {
    let keys: string = keyboardKeys.slice();
    const emptyLength: number = INPUT_KEYS_MAX_LENGTH - keys.length;
    if (keys.length < INPUT_KEYS_MAX_LENGTH) {
      for (let i: number = 0; i < emptyLength; i++) {
        keys += '0';
      }
    }

    const hours: number = Number.parseFloat(keys[0] + keys[1]);
    const mintes: number = Number.parseFloat(keys[2] + keys[3]);

    return TimeSelectorComponent.getOutputMinutes(hours, mintes);
  }
}
