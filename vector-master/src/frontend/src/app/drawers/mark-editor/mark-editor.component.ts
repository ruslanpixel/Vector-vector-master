import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  Inject,
  OnDestroy,
  ViewEncapsulation
} from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { DESCRIPTION_MAX_LENGTH, DRAWER_DATA_TOKEN } from '@app/constants';
import { TITLE_MAX_LENGTH } from '@app/constants/title-max-length.const';
import { MarkEditorDrawerData, MarkEditorForm, MarkModel, TeamShortModel } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { distinctUntilSerializedChanged, filterNotNil, isNullOrUndefined, stringFilterPredicate } from '@app/functions';
import { trimmedStringLengthValidator } from '@app/functions/validators';
import { MarkEditorActions, MarkEditorState, TeamsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-mark-editor',
  templateUrl: './mark-editor.component.html',
  styleUrls: ['./mark-editor.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MarkEditorComponent implements OnDestroy {
  private readonly mark$: Observable<MarkModel> = this.store
    .select(MarkEditorState)
    .pipe(filterNotNil(), shareReplay(1));
  private readonly teams$: Observable<TeamShortModel[]> = this.store.select(TeamsState);
  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');

  public filteredTeams$: Observable<TeamShortModel[]> = combineLatest([this.teams$, this.filterValue$]).pipe(
    map(([teams, filterValue]: [TeamShortModel[], string]) =>
      teams.filter((team: TeamShortModel) => stringFilterPredicate(filterValue, team.name))
    )
  );

  public get isCreateMode(): boolean {
    return isNullOrUndefined(this.data.markId);
  }

  public get selectedTeamsCount(): number {
    return this.form.get('teamIds').value.length;
  }

  public form: FormGroup = new FormGroup({
    title: new FormControl('', [Validators.required, trimmedStringLengthValidator(1, TITLE_MAX_LENGTH)]),
    description: new FormControl('', [Validators.required, trimmedStringLengthValidator(1, DESCRIPTION_MAX_LENGTH)]),
    teamIds: new FormControl([])
  });

  private readonly subscription: Subscription = new Subscription();

  constructor(
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    @Inject(DRAWER_DATA_TOKEN) private readonly data: MarkEditorDrawerData,
    private readonly store: Store,
    private readonly changeDetectorRef: ChangeDetectorRef
  ) {
    this.subscription.add(this.handleMarkEditorStateChanges());
    this.setInitialState();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public close(): void {
    this.drawerRef.close();
  }

  public save(): void {
    if (this.form.invalid) {
      return;
    }
    this.store.dispatch(new MarkEditorActions.Save(this.form.value));
    this.close();
  }

  public isTeamSelected(teamId: string): void {
    return this.form.get('teamIds').value.includes(teamId);
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  private setInitialState(): void {
    if (isNullOrUndefined(this.data.markId)) {
      this.store.dispatch(new MarkEditorActions.SetNewMark(this.data.folderId));
      return;
    }
    this.store.dispatch(new MarkEditorActions.GetMark(this.data.markId));
  }

  private handleMarkEditorStateChanges(): Subscription {
    return this.mark$.pipe(distinctUntilSerializedChanged()).subscribe((mark: MarkModel) => {
      const form: MarkEditorForm = {
        title: mark.title,
        description: mark.description,
        teamIds: mark.teamIds
      };
      this.form.setValue(form);
      this.changeDetectorRef.markForCheck();
    });
  }
}
