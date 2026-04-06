export interface Order {
  id: string;
  groupBuyId: string;
  groupBuyTitle?: string;
  userId: string;
  userName?: string;
  qty: number;
  priceSnapshot: number;
  productSnapshot?: string;
  note?: string;
  status: string;
  createdAt: string;
}

export interface CreateOrderRequest {
  qty: number;
  note?: string;
}
