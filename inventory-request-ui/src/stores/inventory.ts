import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { InventoryItem } from '../types';
import api from '../services/api';

export const useInventoryStore = defineStore('inventory', () => {
  const items = ref<InventoryItem[]>([]);
  const lowStockItems = ref<InventoryItem[]>([]);
  const isLoading = ref(false);
  const error = ref<string | null>(null);

  async function fetchItems(category?: string) {
    isLoading.value = true;
    error.value = null;
    try {
      const url = category ? `/inventory?category=${category}` : '/inventory';
      const response = await api.get<InventoryItem[]>(url);
      items.value = response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถดึงข้อมูลรายการสินค้าได้';
    } finally {
      isLoading.value = false;
    }
  }

  async function fetchLowStock() {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await api.get<InventoryItem[]>('/inventory/low-stock');
      lowStockItems.value = response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถดึงข้อมูลสินค้าใกล้หมดได้';
    } finally {
      isLoading.value = false;
    }
  }

  async function restock(itemId: number, quantity: number) {
    isLoading.value = true;
    error.value = null;
    try {
      await api.post(`/inventory/${itemId}/restock`, { quantity });
      // อัปเดตรายการหลังจากเติมสต็อกสำเร็จ
      await fetchItems();
      await fetchLowStock();
    } catch (err: any) {
      error.value = err.response?.data?.message || 'เกิดข้อผิดพลาดในการเติมสต็อก';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  async function createItem(item: Omit<InventoryItem, 'id'>) {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await api.post<InventoryItem>('/inventory', item);
      items.value.push(response.data);
      return response.data;
    } catch (err: any) {
      error.value = err.response?.data?.message || 'ไม่สามารถเพิ่มสินค้าใหม่ได้';
      throw err;
    } finally {
      isLoading.value = false;
    }
  }

  return {
    items,
    lowStockItems,
    isLoading,
    error,
    fetchItems,
    fetchLowStock,
    restock,
    createItem,
  };
});
