import { Injectable } from '@angular/core';
import { FlippedCardData } from '@app/declarations/interfaces/flipped-card-data.interface';
import { TaskCardInfoModel } from '@app/declarations/models/task-card-info.model';
import { dateClearTime } from '@app/functions';
import { LaborAccountingRequestsService } from '@app/services';
import { BehaviorSubject } from 'rxjs';
import { map, take, withLatestFrom } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class TimesheetCardFlippingService {
  public readonly flippedCardData$: BehaviorSubject<Map<string, FlippedCardData>> = new BehaviorSubject(new Map());

  constructor(private readonly laborAccountingRequestsService: LaborAccountingRequestsService) {}

  public flipCard(userTaskId: string, isFlippedState: boolean): void {
    if (!isFlippedState) {
      this.removeData(userTaskId);
      return;
    }
    const today: Date = dateClearTime(new Date());
    this.setData(userTaskId, today);
  }

  public setData(userTaskId: string, selectedDate: Date): void {
    this.laborAccountingRequestsService
      .getTaskCardInfo(userTaskId, selectedDate)
      .pipe(
        withLatestFrom(this.flippedCardData$),
        map(([taskCardInfo, cardsData]: [TaskCardInfoModel, Map<string, FlippedCardData>]) => {
          const updatedData: FlippedCardData = {
            selectedDate,
            plannedMinutes: taskCardInfo.plannedMinutes,
            actualMinutes: taskCardInfo.actualMinutes
          };
          cardsData.set(userTaskId, updatedData);

          return cardsData;
        })
      )
      .subscribe((cardsData: Map<string, FlippedCardData>) => this.flippedCardData$.next(cardsData));
  }

  public clearData(): void {
    this.flippedCardData$.next(new Map());
  }

  private removeData(userTaskId: string): void {
    this.flippedCardData$
      .pipe(
        take(1),
        map((cardsData: Map<string, FlippedCardData>) => {
          cardsData.delete(userTaskId);
          return cardsData;
        })
      )
      .subscribe((cardsData: Map<string, FlippedCardData>) => this.flippedCardData$.next(cardsData));
  }
}
