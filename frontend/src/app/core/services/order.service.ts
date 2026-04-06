import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../shared/models/api-response.model';
import { Order, CreateOrderRequest } from '../../shared/models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  createOrder(groupBuyId: string, request: CreateOrderRequest) {
    return this.http.post<ApiResponse<string>>(
      `${this.baseUrl}/groupbuys/${groupBuyId}/orders`, request);
  }

  getOrdersByGroupBuy(groupBuyId: string) {
    return this.http.get<ApiResponse<Order[]>>(
      `${this.baseUrl}/groupbuys/${groupBuyId}/orders`);
  }

  cancelOrder(orderId: string) {
    return this.http.delete<ApiResponse>(`${this.baseUrl}/orders/${orderId}`);
  }

  getMyOrders() {
    return this.http.get<ApiResponse<Order[]>>(`${this.baseUrl}/history/orders`);
  }
}
