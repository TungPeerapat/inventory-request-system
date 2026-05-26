import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { RequestHeader, DashboardStats } from '../types';
import api from '../services/api';

export const useRequestsStore = defineStore('requests', () => {
  const requests = ref<RequestHeader[]>([]);
  const currentRequest = ref<RequestHeader | null>(null);
  const dashboardStats = ref<DashboardStats | null>(null);
  const isLoading = ref(false);
  const error = ref<string | null>(null);

  async function fetchRequests(status?: string, requesterId?: number) {
    isLoading.value = true;
    error.value = null;
    try {
      let url = '/requests';
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (requesterId) params.append('requesterId', requesterId.toString());
      
      const paramStr = params.toString();
      if (paramStr) url += `?${paramStr}`;

      const response = await api.get<RequestHeader[]>(url);
      requests.value = response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถดึงข้อมูลรายการเบิกได้';
    } finally {
      isLoading.value = false;
    }
  }

  async function fetchRequestById(id: number) {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await api.get<RequestHeader>(`/requests/${id}`);
      currentRequest.value = response.data;
      return response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถดึงรายละเอียดใบเบิกได้';
      return null;
    } finally {
      isLoading.value = false;
    }
  }

  async function createRequest(payload: { requesterId: number; remarks?: string; items: { inventoryItemId: number; quantity: number }[] }) {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await api.post<RequestHeader>('/requests', payload);
      requests.value.unshift(response.data);
      return response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'เกิดข้อผิดพลาดในการสร้างใบเบิก';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  async function approveRequest(requestId: number, approverId: number, remarks?: string) {
    isLoading.value = true;
    error.value = null;
    try {
      await api.post(`/requests/${requestId}/approve`, { userId: approverId, remarks });
      await fetchRequests();
      await fetchDashboardStats();
    } catch (err: any) {
      error.value = err.response?.data?.message || 'การอนุมัติล้มเหลว';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  async function rejectRequest(requestId: number, approverId: number, remarks: string) {
    isLoading.value = true;
    error.value = null;
    try {
      await api.post(`/requests/${requestId}/reject`, { userId: approverId, remarks });
      await fetchRequests();
      await fetchDashboardStats();
    } catch (err: any) {
      error.value = err.response?.data?.message || 'การปฏิเสธใบเบิกล้มเหลว';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  async function dispatchRequest(requestId: number, storekeeperId: number, details?: any[]) {
    isLoading.value = true;
    error.value = null;
    try {
      await api.post(`/requests/${requestId}/dispatch`, {
        storekeeperId,
        details
      });
      await fetchRequests();
      await fetchDashboardStats();
    } catch (err: any) {
      error.value = err.response?.data?.message || 'การจ่ายสินค้าล้มเหลว';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  async function fetchDashboardStats() {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await api.get<DashboardStats>('/requests/dashboard');
      dashboardStats.value = response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถโหลดสถิติแดชบอร์ดได้';
    } finally {
      isLoading.value = false;
    }
  }

  return {
    requests,
    currentRequest,
    dashboardStats,
    isLoading,
    error,
    fetchRequests,
    fetchRequestById,
    createRequest,
    approveRequest,
    rejectRequest,
    dispatchRequest,
    fetchDashboardStats,
  };
});
