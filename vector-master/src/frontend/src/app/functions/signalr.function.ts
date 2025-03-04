import { getAccessToken } from '@app/functions/get-access-token.function';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import {
  HttpTransportType,
  HubConnection,
  HubConnectionBuilder,
  IHttpConnectionOptions,
  LogLevel
} from '@aspnet/signalr';
import { environment } from '@environment';
import { Observable, Subscriber } from 'rxjs';
import { fromPromise } from 'rxjs/internal-compatibility';

// @todo needs refactoring

export function fromHubEndpoint<T>(connection: HubConnection, endPointName: string): Observable<T> {
  return new Observable((subscriber: Subscriber<T>): (() => void) => {
    const dataCallback: (data: any) => void = (data): any => subscriber.next(data);
    const closeCallback: (error?: Error) => void = (error?: Error): void => {
      if (!isNullOrUndefined(error)) {
        subscriber.error(error);
        return;
      }

      subscriber.complete();
    };

    connection.on(endPointName, dataCallback);
    connection.onclose(closeCallback);

    return (): void => connection.off(endPointName, dataCallback);
  });
}

export function createHubConnection(url: string): Observable<HubConnection> {
  return new Observable((subscriber: Subscriber<HubConnection>): (() => Promise<void>) => {
    let connection: HubConnection = null;
    if (isNullOrUndefined(connection)) {
      const logLevel: LogLevel = environment.production ? LogLevel.None : LogLevel.Information;

      const options: IHttpConnectionOptions = {
        transport: HttpTransportType.LongPolling,
        logger: logLevel,
        accessTokenFactory: (): string => getAccessToken()
      };

      const builder: HubConnectionBuilder = new HubConnectionBuilder();
      connection = builder.configureLogging(logLevel).withUrl(url, options).build();

      fromPromise(connection.start()).subscribe({
        next: (): void => subscriber.next(connection),
        error: (error): void => subscriber.error(error)
      });
    }

    return (): Promise<void> => connection.stop();
  });
}
