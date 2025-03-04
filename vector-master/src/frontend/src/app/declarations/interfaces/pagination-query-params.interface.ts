import { CrudOrderByType, QueryParameterInterface } from '@app/declarations';

export interface PaginationQueryParamsInterface extends QueryParameterInterface {
  page?: number;
  perPage?: number;
  orderBy?: CrudOrderByType;
  sortBy?: string;
}

export interface ExpensesPaginationQueryParamsInterface
  extends PaginationQueryParamsInterface,
    QueryParameterInterface {
  stageId?: string;
}
export interface IncomesPaginationQueryParamsInterface extends PaginationQueryParamsInterface, QueryParameterInterface {
  stageId?: string;
}
