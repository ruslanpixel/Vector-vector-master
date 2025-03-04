import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { ProjectModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { UserAsyncPipe } from '@app/shared/pipes';
import { Observable } from 'rxjs';

import { ProjectsFilterService } from '../../services/projects-filter.service';

@Component({
  selector: 'app-project-card',
  templateUrl: './project-card.component.html',
  styleUrls: ['./project-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [UserAsyncPipe, AsyncPipe]
})
export class ProjectCardComponent implements OnInit {
  public readonly searchValue$: Observable<string> = this.projectsFilterService.searchValue$;

  @Input() public project: Partial<ProjectModel>;

  @Output() public edit: EventEmitter<void> = new EventEmitter();
  @Output() public editImage: EventEmitter<void> = new EventEmitter();
  @Output() public deleteImage: EventEmitter<void> = new EventEmitter();

  public createdBy: string;
  public customer: string;

  constructor(
    private readonly projectsFilterService: ProjectsFilterService,
    private readonly userAsyncPipe: UserAsyncPipe
  ) {}

  /** @todo refactor ternary */
  public ngOnInit(): void {
    if (!isNullOrUndefined(this.project)) {
      this.createdBy = this.userAsyncPipe.transform(this.project.createdById);
      this.customer = !isNullOrUndefined(this.project.customer)
        ? !isNullOrUndefined(this.project.customer.fullName)
          ? this.project.customer.fullName
          : this.project.customer.description
        : 'отсутствует';
    }
  }
}
