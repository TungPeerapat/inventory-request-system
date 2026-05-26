import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import type { User } from '../types';
import api from '../services/api';

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(null);

  // โหลดผู้ใช้ที่เคยล็อกอินค้างไว้จาก localStorage
  const savedUser = localStorage.getItem('inventory_user');
  if (savedUser) {
    try {
      user.value = JSON.parse(savedUser);
    } catch {
      localStorage.removeItem('inventory_user');
    }
  }

  const isAuthenticated = computed(() => user.value !== null);
  const userRole = computed(() => user.value?.role || null);
  const fullName = computed(() => user.value?.fullName || '');
  const department = computed(() => user.value?.department || '');

  async function login(username: string) {
    // สำหรับการเดโม รหัสผ่านตั้งต้นใช้ "password123" เสมอ
    const response = await api.post('/users/login', {
      username,
      password: 'password123',
    });
    
    user.value = response.data;
    localStorage.setItem('inventory_user', JSON.stringify(response.data));
    return response.data;
  }

  function logout() {
    user.value = null;
    localStorage.removeItem('inventory_user');
  }

  // สลับ Role
  async function switchRoleDemo(role: 'Employee' | 'Manager' | 'Storekeeper') {
    let username = 'employee';
    if (role === 'Manager') username = 'manager';
    else if (role === 'Storekeeper') username = 'storekeeper';

    return await login(username);
  }

  return {
    user,
    isAuthenticated,
    userRole,
    fullName,
    department,
    login,
    logout,
    switchRoleDemo,
  };
});
