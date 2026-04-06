export interface GroupBuy {
  id: string;
  creatorId: string;
  creatorName?: string;
  title?: string;
  productName?: string;
  description?: string;
  price: number;
  maxQty: number;
  currentQty: number;
  startAt?: string;
  endAt?: string;
  status: string;
  createdAt: string;
}

export interface CreateGroupBuyRequest {
  title: string;
  productName: string;
  description?: string;
  price: number;
  maxQty: number;
  startAt?: string;
  endAt?: string;
}

export interface GroupBuyQueryParams {
  page?: number;
  pageSize?: number;
  keyword?: string;
  status?: number;
}
