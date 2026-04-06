import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse, PagedResult } from '../../shared/models/api-response.model';
import { GroupBuy, CreateGroupBuyRequest, GroupBuyQueryParams } from '../../shared/models/group-buy.model';

@Injectable({ providedIn: 'root' })
export class GroupBuyService {
  private baseUrl = `${environment.apiUrl}/groupbuys`;

  constructor(private http: HttpClient) {}

  getAll(query: GroupBuyQueryParams = {}) {
    let params = new HttpParams()
      .set('page', query.page ?? 1)
      .set('pageSize', query.pageSize ?? 10);
    if (query.keyword) params = params.set('keyword', query.keyword);
    if (query.status !== undefined) params = params.set('status', query.status);
    return this.http.get<ApiResponse<PagedResult<GroupBuy>>>(this.baseUrl, { params });
  }

  getById(id: string) {
    return this.http.get<ApiResponse<GroupBuy>>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateGroupBuyRequest) {
    return this.http.post<ApiResponse<string>>(this.baseUrl, request);
  }

  update(id: string, request: Partial<CreateGroupBuyRequest>) {
    return this.http.put<ApiResponse>(`${this.baseUrl}/${id}`, request);
  }

  updateStatus(id: string, status: number) {
    return this.http.patch<ApiResponse>(`${this.baseUrl}/${id}/status`, { status });
  }
}
