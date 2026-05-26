<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '../stores/auth';
import type { Role } from '../types';

const authStore = useAuthStore();
const router = useRouter();
const isSwitching = ref(false);

const handleLogout = () => {
  authStore.logout();
  router.push('/login');
};

const handleRoleSwitch = async (event: Event) => {
  const select = event.target as HTMLSelectElement;
  const targetRole = select.value as Role;
  
  isSwitching.value = true;
  try {
    await authStore.switchRoleDemo(targetRole);
    // รีเฟรชหน้าปัจจุบันเพื่ออัปเดตข้อมูลตามสิทธิ์ใหม่
    router.push('/').then(() => {
      window.location.reload();
    });
  } catch (err) {
    console.error('Failed to switch role', err);
  } finally {
    isSwitching.value = false;
  }
};
</script>

<template>
  <nav class="navbar" v-if="authStore.isAuthenticated">
    <div class="nav-container">
      <!-- Brand Logo -->
      <router-link to="/" class="nav-brand">
        <div class="brand-logo">SCGP</div>
        <span class="brand-text">Inventory Request</span>
      </router-link>

      <!-- Navigation Links -->
      <div class="nav-links">
        <router-link to="/" class="nav-item">แดชบอร์ด</router-link>
        
        <router-link 
          v-if="authStore.userRole === 'Employee'" 
          to="/request/new" 
          class="nav-item"
        >
          เบิกอุปกรณ์
        </router-link>
        
        <router-link to="/requests" class="nav-item">ประวัติการเบิก</router-link>
        
        <router-link 
          v-if="authStore.userRole === 'Manager' || authStore.userRole === 'Storekeeper'" 
          to="/approvals" 
          class="nav-item"
        >
          รายการอนุมัติ/จ่ายของ
        </router-link>
        
        <router-link 
          v-if="authStore.userRole === 'Storekeeper'" 
          to="/inventory" 
          class="nav-item"
        >
          จัดการคลังพัสดุ
        </router-link>
      </div>

      <!-- User Actions & Demo Switcher -->
      <div class="nav-actions">
        <!-- Demo switcher to wow interviewers -->
        <div class="demo-switcher">
          <label for="demo-role" class="demo-label">Demo Role:</label>
          <select 
            id="demo-role" 
            :value="authStore.userRole" 
            @change="handleRoleSwitch" 
            :disabled="isSwitching"
            class="demo-select"
          >
            <option value="Employee">พนักงานเบิกของ</option>
            <option value="Manager">หัวหน้างาน (ผู้อนุมัติ)</option>
            <option value="Storekeeper">เจ้าหน้าที่สโตร์</option>
          </select>
        </div>

        <!-- User Info -->
        <div class="user-info">
          <span class="user-name">{{ authStore.fullName }}</span>
          <span class="user-role">{{ authStore.userRole === 'Storekeeper' ? 'Storekeeper' : authStore.userRole }}</span>
        </div>

        <button @click="handleLogout" class="btn-logout" title="ออกจากระบบ">
          <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path><polyline points="16 17 21 12 16 7"></polyline><line x1="21" y1="12" x2="9" y2="12"></line></svg>
        </button>
      </div>
    </div>
  </nav>
</template>

<style scoped>
.navbar {
  background-color: #ffffff;
  border-bottom: 1px solid #eef2f6;
  box-shadow: 0 4px 20px -2px rgba(0, 0, 0, 0.05);
  position: sticky;
  top: 0;
  z-index: 100;
  padding: 0.5rem 0;
}

.nav-container {
  max-width: 1280px;
  margin: 0 auto;
  padding: 0 1.5rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  height: 4.5rem;
}

.nav-brand {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  text-decoration: none;
}

.brand-logo {
  background: linear-gradient(135deg, #0f5132 0%, #198754 100%);
  color: white;
  font-weight: 800;
  padding: 0.4rem 0.8rem;
  border-radius: 8px;
  font-size: 1.1rem;
  letter-spacing: 0.5px;
}

.brand-text {
  font-weight: 700;
  color: #1e293b;
  font-size: 1.15rem;
}

.nav-links {
  display: flex;
  gap: 1rem;
}

.nav-item {
  color: #64748b;
  text-decoration: none;
  font-weight: 600;
  font-size: 0.95rem;
  padding: 0.5rem 1rem;
  border-radius: 8px;
  transition: all 0.2s ease;
}

.nav-item:hover {
  color: #0f5132;
  background-color: #f0fdf4;
}

.router-link-active.nav-item {
  color: #0f5132;
  background-color: #e6f4ea;
}

.nav-actions {
  display: flex;
  align-items: center;
  gap: 1.25rem;
}

.demo-switcher {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  background-color: #fff9db;
  border: 1px solid #ffe066;
  padding: 0.35rem 0.75rem;
  border-radius: 8px;
}

.demo-label {
  font-size: 0.75rem;
  font-weight: 700;
  color: #856404;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.demo-select {
  background: white;
  border: 1px solid #ffd43b;
  border-radius: 4px;
  padding: 0.15rem 0.35rem;
  font-size: 0.85rem;
  font-weight: 600;
  color: #3f3f3f;
  outline: none;
  cursor: pointer;
}

.user-info {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  border-right: 1px solid #e2e8f0;
  padding-right: 1rem;
}

.user-name {
  font-weight: 600;
  color: #1e293b;
  font-size: 0.9rem;
}

.user-role {
  font-size: 0.75rem;
  font-weight: 700;
  color: #10b981;
  background-color: #ecfdf5;
  padding: 0.1rem 0.4rem;
  border-radius: 4px;
  margin-top: 0.15rem;
}

.btn-logout {
  background: none;
  border: none;
  color: #94a3b8;
  cursor: pointer;
  padding: 0.5rem;
  border-radius: 8px;
  transition: all 0.2s;
  display: flex;
  align-items: center;
}

.btn-logout:hover {
  color: #ef4444;
  background-color: #fef2f2;
}
</style>
