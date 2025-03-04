import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
  HttpResponse
} from '@angular/common/http';
import { Injectable } from '@angular/core';
import { HttpMethod } from '@app/declarations';
import { HttpResponseStatusCode } from '@app/declarations/enums/http-response-status-code.enum';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { AlertService, LayoutErrorsService } from '@app/services';
import { Observable, throwError } from 'rxjs';
import { catchError, filter } from 'rxjs/operators';

@Injectable()
export class ForbiddenInterceptor implements HttpInterceptor {
  constructor(
    private readonly layoutErrorsService: LayoutErrorsService,
    private readonly drawersService: DrawersService,
    private readonly modalsService: ModalsService,
    private readonly alertService: AlertService
  ) {}

  public intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      filter((response: HttpEvent<any>) => response instanceof HttpResponse),
      catchError((errorResponse: HttpErrorResponse) => {
        const isReadForbidden: boolean =
          errorResponse.status === HttpResponseStatusCode.Forbidden && request.method === HttpMethod.Get;
        if (!isReadForbidden) {
          return throwError(errorResponse);
        }

        const isLayoutError: boolean =
          !this.drawersService.openedDrawersExists && !this.modalsService.openedModalsExists;

        if (isLayoutError) {
          this.layoutErrorsService.setForbiddenError();
          return throwError(errorResponse);
        }

        this.alertService.error('Недостаточно прав для просмотра');
        return throwError(errorResponse);
      })
    );
  }
}
