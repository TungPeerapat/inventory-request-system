import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';
import { useAuthStore } from '../stores/auth';

import LoginView from '../views/LoginView.vue';
import DashboardView from '../views/DashboardView.vue';
import RequestFormView from '../views/RequestFormView.vue';
import RequestListView from '../views/RequestListView.vue';
import ApprovalsView from '../views/ApprovalsView.vue';
import InventoryView from '../views/InventoryView.vue';

const routes: Array<RouteRecordRaw> = [
  {
    path: '/login',
    name: 'Login',
    component: LoginView,
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    name: 'Dashboard',
    component: DashboardView,
    meta: { requiresAuth: true }
  },
  {
    path: '/request/new',
    name: 'NewRequest',
    component: RequestFormView,
    meta: { requiresAuth: true, roles: ['Employee'] }
  },
  {
    path: '/requests',
    name: 'Requests',
    component: RequestListView,
    meta: { requiresAuth: true }
  },
  {
    path: '/approvals',
    name: 'Approvals',
    component: ApprovalsView,
    meta: { requiresAuth: true, roles: ['Manager', 'Storekeeper'] }
  },
  {
    path: '/inventory',
    name: 'Inventory',
    component: InventoryView,
    meta: { requiresAuth: true, roles: ['Storekeeper', 'Manager'] }
  },
  // ป้อนกลับไปหน้าหลักเมื่อระบุ url ไม่ถูกต้อง
  {
    path: '/:pathMatch(.*)*',
    redirect: '/'
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

// Navigation Guard สำหรับตรวจสอบสิทธิ์การเข้าถึงหน้าเว็บ (Authentication & Roles)
router.beforeEach((to, _from, next) => {
  const authStore = useAuthStore();
  
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next('/login');
  } else if (to.meta.roles && !(to.meta.roles as string[]).includes(authStore.userRole as string)) {
    // ไม่มีสิทธิ์เข้าหน้านี้ ให้เด้งกลับไปหน้าหลัก
    next('/');
  } else {
    next();
  }
});

export default router;
