import { DOCUMENT } from '@angular/common';
import { Inject, Injectable, OnDestroy, Renderer2 } from '@angular/core';
import {
  CalendarHeaderCell,
  EventUnlistener,
  PlanningSelectedCell,
  PlanningSelectedDate,
  PlanningServiceTaskModel,
  PlanningTimeFundRowData
} from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { TimeSheetHeaderService } from '@app/services';
import { BehaviorSubject, combineLatest, Observable, Subject } from 'rxjs';
import { filter, map, shareReplay, take, withLatestFrom } from 'rxjs/operators';

import { PlanningTimeFundRowsService } from './planning-time-fund-rows.service';

interface SelectCellsParams {
  row: PlanningTimeFundRowData<PlanningServiceTaskModel>;
  fromIndex: number;
  toIndex: number;
  isDayOff: boolean;
}

/** @deprecated needs refactoring */
@Injectable()
export class PlanningServiceTasksMultiselectionService implements OnDestroy {
  private isSelectionModeActive: boolean = false;
  public isTimeSelectorOpened: boolean = false;

  private mouseDownUnlistener: EventUnlistener;
  private mouseMoveUnlistener: EventUnlistener;
  private clickUnlistener: EventUnlistener;
  private mouseUpUnlistener: EventUnlistener;

  private readonly firstSelectedCell$: BehaviorSubject<PlanningSelectedCell> = new BehaviorSubject(null);
  private readonly lastSelectedCell$: BehaviorSubject<PlanningSelectedCell> = new BehaviorSubject(null);

  private readonly selectedCells$: Observable<PlanningSelectedCell[]> = combineLatest([
    this.firstSelectedCell$,
    this.lastSelectedCell$
  ]).pipe(
    withLatestFrom(this.planningTimeFundRowsService.timeFundRowsMap$, this.timesheetHeaderService.calendarHeaderCells),
    map(
      ([[firstSelectedCell, lastSelectedCell], timeRows, calendarHeaderCells]: [
        [PlanningSelectedCell, PlanningSelectedCell],
        Map<string, PlanningTimeFundRowData>,
        CalendarHeaderCell[]
      ]) => {
        if (isNullOrUndefined(firstSelectedCell)) {
          return [];
        }
        if (isNullOrUndefined(lastSelectedCell)) {
          lastSelectedCell = firstSelectedCell;
        }
        const targetRow: PlanningTimeFundRowData = timeRows.get(firstSelectedCell.rowId);

        let fromIndex: number = firstSelectedCell.columnIndex;
        let toIndex: number = lastSelectedCell.columnIndex;

        if (toIndex < fromIndex) {
          fromIndex = lastSelectedCell.columnIndex;
          toIndex = firstSelectedCell.columnIndex;
        }

        return PlanningServiceTasksMultiselectionService.selectCells(
          {
            row: targetRow,
            isDayOff: firstSelectedCell.isDayOff,
            fromIndex,
            toIndex
          },
          calendarHeaderCells
        );
      }
    ),
    shareReplay(1)
  );

  public readonly selectedDates$: Observable<PlanningSelectedDate[]> = this.selectedCells$
    .pipe(
      withLatestFrom(this.timesheetHeaderService.calendarHeaderCells, this.planningTimeFundRowsService.timeFundRowsMap$)
    )
    .pipe(
      map(
        ([selectedCells, calendarHeaderCells, timeRows]: [
          PlanningSelectedCell[],
          CalendarHeaderCell[],
          Map<string, PlanningTimeFundRowData>
        ]) => {
          if (Object.is(selectedCells.length, 0)) {
            return [];
          }

          const targetRow: PlanningTimeFundRowData<PlanningServiceTaskModel> = timeRows.get(selectedCells[0].rowId);
          return selectedCells.map((selectedCell: PlanningSelectedCell) => ({
            date: calendarHeaderCells[selectedCell.columnIndex].date,
            minutes: targetRow.data.dates[selectedCell.columnIndex].plannedMinutes
          }));
        }
      ),
      shareReplay(1)
    );

  public readonly multiselectorMousePosition$: Subject<[number, number]> = new Subject();
  public readonly onCellsSelected$: Subject<PlanningSelectedCell> = new Subject();

  constructor(
    private readonly renderer: Renderer2,
    @Inject(DOCUMENT) private readonly document: Document,
    private readonly planningTimeFundRowsService: PlanningTimeFundRowsService,
    private readonly timesheetHeaderService: TimeSheetHeaderService
  ) {}

  public ngOnDestroy(): void {
    PlanningServiceTasksMultiselectionService.unlisten(this.mouseDownUnlistener);
    PlanningServiceTasksMultiselectionService.unlisten(this.mouseMoveUnlistener);
    PlanningServiceTasksMultiselectionService.unlisten(this.clickUnlistener);
    PlanningServiceTasksMultiselectionService.unlisten(this.mouseUpUnlistener);
  }

  public isCellSelected(rowId: string, columnIndex: number): Observable<boolean> {
    return this.selectedCells$.pipe(
      map((selectedCells: PlanningSelectedCell[]) => {
        return PlanningServiceTasksMultiselectionService.isCellSelected(selectedCells, rowId, columnIndex);
      })
    );
  }

  public selectCell(selectedCell: PlanningSelectedCell): void {
    this.firstSelectedCell$.pipe(take(1)).subscribe((firstSelectedCell: PlanningSelectedCell) => {
      if (isNullOrUndefined(firstSelectedCell)) {
        this.firstSelectedCell$.next(selectedCell);
        return;
      }
      if (selectedCell.rowId !== selectedCell.rowId || selectedCell.isDayOff !== firstSelectedCell.isDayOff) {
        return;
      }
      this.lastSelectedCell$.next(selectedCell);
    });
  }

  public clearSelection(): void {
    this.firstSelectedCell$.next(null);
    this.lastSelectedCell$.next(null);
  }

  public listenContainer(container: HTMLElement, topBlindSpotPx: number = 0): void {
    this.mouseDownUnlistener = this.renderer.listen(container, 'mousedown', (event: MouseEvent) => {
      const containerMousePositionY: number = event.pageY - container.getBoundingClientRect().top;
      if (containerMousePositionY > topBlindSpotPx) {
        this.listenMouseDown(event);
      }
    });
  }

  private listenMouseDown(event: MouseEvent): void {
    if (this.isTimeSelectorOpened) {
      return;
    }

    this.isSelectionModeActive = true;
    this.multiselectorMousePosition$.next([event.clientX, event.clientY]);

    this.mouseMoveUnlistener = this.renderer.listen(this.document, 'mousemove', (moveEvent: MouseEvent) =>
      this.listenMouseMove(moveEvent)
    );

    this.clickUnlistener = this.renderer.listen(this.document, 'click', (clickEvent: MouseEvent) =>
      this.listenClick(clickEvent)
    );
    this.mouseUpUnlistener = this.renderer.listen(this.document, 'mouseup', (clickEvent: MouseEvent) =>
      this.listenClick(clickEvent)
    );
  }

  private listenMouseMove(event: MouseEvent): void {
    if (Object.is(event.buttons, 0)) {
      this.completeMultiselection();
      return;
    }
    event.preventDefault();
    event.stopPropagation();
    this.multiselectorMousePosition$.next([event.clientX, event.clientY]);
  }

  private listenClick(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.completeMultiselection();
  }

  private completeMultiselection(): void {
    PlanningServiceTasksMultiselectionService.unlisten(this.mouseMoveUnlistener);
    PlanningServiceTasksMultiselectionService.unlisten(this.clickUnlistener);
    PlanningServiceTasksMultiselectionService.unlisten(this.mouseUpUnlistener);
    this.lastSelectedCell$
      .pipe(take(1), withLatestFrom(this.firstSelectedCell$, this.selectedCells$))
      .pipe(
        filter(
          ([_, __, selectedCells]: [PlanningSelectedCell, PlanningSelectedCell, PlanningSelectedCell[]]) =>
            this.isSelectionModeActive && selectedCells.length > 0
        )
      )
      .subscribe(
        ([lastSelectedCell, firstSelectedCell]: [
          PlanningSelectedCell,
          PlanningSelectedCell,
          PlanningSelectedCell[]
        ]) => {
          if (isNullOrUndefined(lastSelectedCell)) {
            lastSelectedCell = firstSelectedCell;
          }
          this.isSelectionModeActive = false;
          this.onCellsSelected$.next(lastSelectedCell);
        }
      );
  }

  private static isCellSelected(selectedCells: PlanningSelectedCell[], rowId: string, columnIndex: number): boolean {
    return selectedCells.some(
      (selectedCell: PlanningSelectedCell) => selectedCell.rowId === rowId && selectedCell.columnIndex === columnIndex
    );
  }

  private static unlisten(unlistener: EventUnlistener): void {
    if (!isNullOrUndefined(unlistener)) {
      unlistener();
    }
  }

  private static selectCells(
    params: SelectCellsParams,
    calendarHeaderCells: CalendarHeaderCell[]
  ): PlanningSelectedCell[] {
    return calendarHeaderCells.reduce(
      (selected: PlanningSelectedCell[], calendarHeaderCell: CalendarHeaderCell, index: number) => {
        const isDayOff: boolean = calendarHeaderCell.isDayOff;
        if (isDayOff === params.isDayOff && index >= params.fromIndex && index <= params.toIndex) {
          selected.push({
            rowId: params.row.id,
            columnIndex: index,
            isDayOff
          });
        }
        return selected;
      },
      []
    );
  }
}
