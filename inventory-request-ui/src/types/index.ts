export type Role = 'Employee' | 'Manager' | 'Storekeeper';

export type RequestStatus = 'PendingApproval' | 'Approved' | 'Rejected' | 'Dispatched';

export type ItemCategory = 'PPE' | 'Stationery' | 'ITEquipment' | 'ProductionConsumables';

export interface User {
  id: number;
  username: string;
  fullName: string;
  email: string;
  role: Role;
  department: string;
}

export interface InventoryItem {
  id: number;
  name: string;
  description: string;
  category: ItemCategory;
  stockQuantity: number;
  reorderLevel: number;
  unit: string;
  unitPrice: number;
}

export interface RequestDetail {
  id: number;
  inventoryItemId: number;
  itemName: string;
  itemCategory: string;
  unit: string;
  requestedQuantity: number;
  approvedQuantity: number;
  unitPrice: number;
}

export interface RequestHeader {
  id: number;
  requestNumber: string;
  requesterId: number;
  requesterName: string;
  requesterDepartment: string;
  requestDate: string;
  approverId: number | null;
  approverName: string | null;
  actionDate: string | null;
  status: RequestStatus;
  remarks: string | null;
  details: RequestDetail[];
}

export interface DashboardStats {
  pendingCount: number;
  approvedCount: number;
  rejectedCount: number;
  dispatchedCount: number;
  lowStockItemsCount: number;
  categoryDistribution: Record<string, number>;
}
