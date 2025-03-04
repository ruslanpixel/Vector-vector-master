import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { MODAL_DATA_TOKEN } from '@app/constants';
import { ServiceTaskModel } from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { sortByProperty, stringFilterPredicate } from '@app/functions';
import { ServiceTasksState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-service-task-selector-modal',
  templateUrl: './service-task-selector-modal.component.html',
  styleUrls: ['./service-task-selector-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ServiceTaskSelectorModalComponent {
  private readonly searchValue$: BehaviorSubject<string> = new BehaviorSubject('');

  private readonly serviceTasks$: Observable<ServiceTaskModel[]> = this.store.select(ServiceTasksState).pipe(
    map((serviceTasks: ServiceTaskModel[]) => sortByProperty(serviceTasks, ['shortName'])),
    shareReplay(1)
  );

  public readonly filteredServiceTasks$: Observable<ServiceTaskModel[]> = combineLatest([
    this.serviceTasks$,
    this.searchValue$
  ]).pipe(
    map(([serviceTasks, searchValue]: [ServiceTaskModel[], string]) =>
      serviceTasks.filter((serviceTask: ServiceTaskModel) => {
        const isAvailable: boolean = !this.selectedServiceTaskIds.includes(serviceTask.id);
        const satisfiesTheFilter: boolean =
          stringFilterPredicate(searchValue, serviceTask.shortName) ||
          stringFilterPredicate(searchValue, serviceTask.name);
        return isAvailable && satisfiesTheFilter;
      })
    )
  );

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly selectedServiceTaskIds: string[],
    private readonly modalRef: ModalRef<string>,
    private readonly store: Store
  ) {}

  public setSearchValue(searchValue: string): void {
    this.searchValue$.next(searchValue);
  }

  public select(serviceTaskId: string): void {
    if (this.selectedServiceTaskIds.includes(serviceTaskId)) {
      return;
    }
    this.modalRef.close(serviceTaskId);
  }

  public close(): void {
    this.modalRef.close();
  }
}
