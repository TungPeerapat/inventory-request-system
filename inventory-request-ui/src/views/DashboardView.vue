<script setup lang="ts">
import { onMounted } from 'vue';
import { useRequestsStore } from '../stores/requests';
import { useInventoryStore } from '../stores/inventory';
import { useAuthStore } from '../stores/auth';
import StatusBadge from '../components/StatusBadge.vue';

const requestsStore = useRequestsStore();
const inventoryStore = useInventoryStore();
const authStore = useAuthStore();

onMounted(async () => {
  await requestsStore.fetchDashboardStats();
  await requestsStore.fetchRequests();
  await inventoryStore.fetchLowStock();
});

// คำนวณเปอร์เซ็นต์สำหรับแถบ Category Distribution
const getCategoryPercentage = (val: number) => {
  if (!requestsStore.dashboardStats?.categoryDistribution) return 0;
  const vals = Object.values(requestsStore.dashboardStats.categoryDistribution);
  const max = Math.max(...vals, 1);
  return (val / max) * 100;
};

const formatCategoryName = (cat: string) => {
  switch (cat) {
    case 'PPE': return 'อุปกรณ์ป้องกันภัย (PPE)';
    case 'Stationery': return 'เครื่องเขียน & ออฟฟิศ';
    case 'ITEquipment': return 'อุปกรณ์ไอที';
    case 'ProductionConsumables': return 'อุปกรณ์สิ้นเปลืองไลน์ผลิต';
    default: return cat;
  }
};
</script>

<template>
  <div class="dashboard-container">
    <div class="dashboard-header">
      <div>
        <h1>แดชบอร์ดสรุปงานคลังพัสดุ</h1>
        <p class="subtitle">ภาพรวมความเคลื่อนไหวการเบิกและพัสดุคงคลังโรงงาน SCGP</p>
      </div>
      <div class="user-greeting">
        <span>ยินดีต้อนรับ, <strong>{{ authStore.fullName }}</strong> ({{ authStore.department }})</span>
      </div>
    </div>

    <!-- Stats Grid -->
    <div class="stats-grid" v-if="requestsStore.dashboardStats">
      <div class="stat-card pending">
        <div class="stat-icon">🕒</div>
        <div class="stat-info">
          <h3>รอหัวหน้าอนุมัติ</h3>
          <p class="stat-value">{{ requestsStore.dashboardStats.pendingCount }}</p>
        </div>
      </div>

      <div class="stat-card approved">
        <div class="stat-icon">📦</div>
        <div class="stat-info">
          <h3>อนุมัติแล้ว (รอเบิกจ่าย)</h3>
          <p class="stat-value">{{ requestsStore.dashboardStats.approvedCount }}</p>
        </div>
      </div>

      <div class="stat-card dispatched">
        <div class="stat-icon">✅</div>
        <div class="stat-info">
          <h3>จ่ายของเรียบร้อย</h3>
          <p class="stat-value">{{ requestsStore.dashboardStats.dispatchedCount }}</p>
        </div>
      </div>

      <div class="stat-card low-stock-alert">
        <div class="stat-icon">⚠️</div>
        <div class="stat-info">
          <h3>สินค้าต่ำกว่าเกณฑ์</h3>
          <p class="stat-value">{{ requestsStore.dashboardStats.lowStockItemsCount }}</p>
        </div>
        <span class="pulse-badge" v-if="requestsStore.dashboardStats.lowStockItemsCount > 0">ควรเติมสต็อก</span>
      </div>
    </div>

    <div class="dashboard-body">
      <!-- Left side: Recent Requests and Low Stock Details -->
      <div class="main-content">
        <!-- Recent Requests Section -->
        <div class="card">
          <div class="card-header">
            <h2>รายการเบิกล่าสุด</h2>
            <router-link to="/requests" class="link-btn">ดูทั้งหมด</router-link>
          </div>
          <div class="card-body">
            <div class="table-responsive" v-if="requestsStore.requests.length > 0">
              <table class="table">
                <thead>
                  <tr>
                    <th>เลขใบเบิก</th>
                    <th>ผู้เบิก</th>
                    <th>วันที่เบิก</th>
                    <th>จำนวนรายการ</th>
                    <th>สถานะ</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="req in requestsStore.requests.slice(0, 5)" :key="req.id">
                    <td>
                      <router-link :to="`/requests?id=${req.id}`" class="req-number">
                        {{ req.requestNumber }}
                      </router-link>
                    </td>
                    <td>
                      <div class="name-dept">
                        <span>{{ req.requesterName }}</span>
                        <small>{{ req.requesterDepartment }}</small>
                      </div>
                    </td>
                    <td>{{ new Date(req.requestDate).toLocaleDateString('th-TH') }}</td>
                    <td>{{ req.details.length }} รายการ</td>
                    <td>
                      <StatusBadge :status="req.status" />
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
            <div class="empty-state" v-else>
              <p>ไม่มีข้อมูลการเบิกพัสดุในขณะนี้</p>
            </div>
          </div>
        </div>

        <!-- Low Stock Items list -->
        <div class="card mt-4" v-if="inventoryStore.lowStockItems.length > 0">
          <div class="card-header">
            <h2 class="text-danger">รายการสินค้าที่ต้องเติมด่วน (ต่ำกว่าเกณฑ์)</h2>
            <router-link v-if="authStore.userRole === 'Storekeeper'" to="/inventory" class="link-btn text-danger">จัดการสต็อก</router-link>
          </div>
          <div class="card-body">
            <div class="low-stock-grid">
              <div class="low-stock-item" v-for="item in inventoryStore.lowStockItems" :key="item.id">
                <div class="low-stock-meta">
                  <span class="item-name">{{ item.name }}</span>
                  <span class="item-cat">{{ formatCategoryName(item.category) }}</span>
                </div>
                <div class="low-stock-status">
                  <span class="stock-badge">คงเหลือ: {{ item.stockQuantity }} {{ item.unit }}</span>
                  <span class="reorder-badge">เกณฑ์แจ้งเตือน: {{ item.reorderLevel }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Right side: Stats Distribution and Quick Actions -->
      <div class="sidebar">
        <!-- Category Distribution Chart (Pure CSS HTML visual bars) -->
        <div class="card">
          <div class="card-header">
            <h2>สถิติความถี่การเบิก (แยกตามหมวดหมู่)</h2>
          </div>
          <div class="card-body">
            <div class="chart-container" v-if="requestsStore.dashboardStats && Object.keys(requestsStore.dashboardStats.categoryDistribution).length > 0">
              <div 
                class="chart-bar-item" 
                v-for="(val, key) in requestsStore.dashboardStats.categoryDistribution" 
                :key="key"
              >
                <div class="chart-bar-label">
                  <span>{{ formatCategoryName(key) }}</span>
                  <strong>{{ val }} ชิ้น</strong>
                </div>
                <div class="chart-bar-bg">
                  <div 
                    class="chart-bar-fill" 
                    :style="{ width: getCategoryPercentage(val) + '%' }"
                  ></div>
                </div>
              </div>
            </div>
            <div class="empty-state" v-else>
              <p>ไม่มีสถิติหมวดหมู่สินค้าในขณะนี้</p>
            </div>
          </div>
        </div>

        <!-- Quick actions depending on Role -->
        <div class="card mt-4">
          <div class="card-header">
            <h2>เมนูดำเนินการด่วน</h2>
          </div>
          <div class="card-body quick-actions-list">
            <router-link 
              v-if="authStore.userRole === 'Employee'" 
              to="/request/new" 
              class="btn-action primary"
            >
              📝 สร้างใบเบิกอุปกรณ์ใหม่
            </router-link>
            
            <router-link 
              v-if="authStore.userRole === 'Manager' || authStore.userRole === 'Storekeeper'" 
              to="/approvals" 
              class="btn-action warning"
            >
              📥 ตรวจสอบคิวอนุมัติ / จ่ายของ
            </router-link>
            
            <router-link 
              v-if="authStore.userRole === 'Storekeeper'" 
              to="/inventory" 
              class="btn-action success"
            >
              🛠️ ตรวจสอบสต็อก & เพิ่มพัสดุ
            </router-link>

            <router-link 
              to="/requests" 
              class="btn-action secondary"
            >
              🔍 ตรวจสอบประวัติใบเบิกทั้งหมด
            </router-link>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.dashboard-container {
  max-width: 1280px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
  flex-wrap: wrap;
  gap: 1rem;
}

.dashboard-header h1 {
  font-size: 1.75rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.subtitle {
  color: #64748b;
  margin-top: 0.25rem;
}

.user-greeting {
  background-color: #ffffff;
  border: 1px solid #e2e8f0;
  padding: 0.6rem 1.2rem;
  border-radius: 8px;
  font-size: 0.9rem;
  box-shadow: 0 1px 3px rgba(0,0,0,0.02);
}

/* Stats Cards */
.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.stat-card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  padding: 1.5rem;
  display: flex;
  align-items: center;
  gap: 1.25rem;
  position: relative;
  box-shadow: 0 4px 12px -2px rgba(0, 0, 0, 0.03);
}

.stat-icon {
  font-size: 2.25rem;
  background-color: #f8fafc;
  width: 3.5rem;
  height: 3.5rem;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.stat-info h3 {
  font-size: 0.85rem;
  font-weight: 700;
  color: #64748b;
  text-transform: uppercase;
  margin: 0 0 0.25rem 0;
  letter-spacing: 0.5px;
}

.stat-value {
  font-size: 1.85rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.stat-card.pending { border-left: 5px solid #eab308; }
.stat-card.pending .stat-icon { background-color: #fef9c3; }

.stat-card.approved { border-left: 5px solid #3b82f6; }
.stat-card.approved .stat-icon { background-color: #dbeafe; }

.stat-card.dispatched { border-left: 5px solid #10b981; }
.stat-card.dispatched .stat-icon { background-color: #d1fae5; }

.stat-card.low-stock-alert { 
  border-left: 5px solid #ef4444; 
  border-color: #ef4444;
}
.stat-card.low-stock-alert .stat-icon { background-color: #fee2e2; }
.stat-card.low-stock-alert .stat-value { color: #ef4444; }

.pulse-badge {
  position: absolute;
  top: 0.75rem;
  right: 0.75rem;
  background-color: #ef4444;
  color: white;
  font-size: 0.7rem;
  font-weight: 700;
  padding: 0.2rem 0.5rem;
  border-radius: 4px;
  animation: pulse 1.5s infinite;
}

@keyframes pulse {
  0% { transform: scale(1); opacity: 1; }
  50% { transform: scale(1.05); opacity: 0.8; }
  100% { transform: scale(1); opacity: 1; }
}

/* Dashboard Layout */
.dashboard-body {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 1.5rem;
  align-items: start;
}

@media (max-width: 992px) {
  .dashboard-body {
    grid-template-columns: 1fr;
  }
}

.card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  box-shadow: 0 4px 12px -2px rgba(0, 0, 0, 0.03);
  overflow: hidden;
}

.card-header {
  padding: 1.25rem 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h2 {
  font-size: 1.1rem;
  font-weight: 700;
  color: #1e293b;
  margin: 0;
}

.text-danger {
  color: #ef4444 !important;
}

.card-body {
  padding: 1.5rem;
}

.link-btn {
  font-size: 0.85rem;
  font-weight: 600;
  color: #0f5132;
  text-decoration: none;
  transition: opacity 0.2s;
}

.link-btn:hover {
  text-decoration: underline;
}

/* Table Style */
.table-responsive {
  width: 100%;
  overflow-x: auto;
}

.table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

.table th {
  padding: 0.75rem 1rem;
  border-bottom: 2px solid #f1f5f9;
  font-weight: 700;
  color: #475569;
  font-size: 0.85rem;
}

.table td {
  padding: 1rem;
  border-bottom: 1px solid #f1f5f9;
  font-size: 0.9rem;
  vertical-align: middle;
}

.table tr:hover td {
  background-color: #f8fafc;
}

.req-number {
  color: #2563eb;
  font-weight: 700;
  text-decoration: none;
}

.req-number:hover {
  text-decoration: underline;
}

.name-dept {
  display: flex;
  flex-direction: column;
}

.name-dept small {
  color: #64748b;
  font-size: 0.75rem;
}

.empty-state {
  text-align: center;
  padding: 2rem;
  color: #94a3b8;
}

/* Low stock grid */
.low-stock-grid {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.low-stock-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background-color: #fee2e2;
  border: 1px solid #fecaca;
  padding: 0.75rem 1rem;
  border-radius: 8px;
}

.low-stock-meta {
  display: flex;
  flex-direction: column;
}

.item-name {
  font-weight: 700;
  color: #991b1b;
  font-size: 0.9rem;
}

.item-cat {
  font-size: 0.75rem;
  color: #b91c1c;
  opacity: 0.85;
}

.low-stock-status {
  display: flex;
  gap: 0.5rem;
  align-items: center;
  flex-wrap: wrap;
}

.stock-badge {
  background-color: #b91c1c;
  color: white;
  font-size: 0.8rem;
  font-weight: 700;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
}

.reorder-badge {
  border: 1px dashed #b91c1c;
  color: #b91c1c;
  font-size: 0.8rem;
  font-weight: 600;
  padding: 0.2rem 0.4rem;
  border-radius: 4px;
}

/* CSS Chart Bars */
.chart-container {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.chart-bar-item {
  display: flex;
  flex-direction: column;
  gap: 0.35rem;
}

.chart-bar-label {
  display: flex;
  justify-content: space-between;
  font-size: 0.85rem;
  font-weight: 600;
  color: #475569;
}

.chart-bar-bg {
  background-color: #f1f5f9;
  height: 0.75rem;
  border-radius: 9999px;
  overflow: hidden;
}

.chart-bar-fill {
  background: linear-gradient(90deg, #10b981 0%, #059669 100%);
  height: 100%;
  border-radius: 9999px;
  transition: width 0.8s cubic-bezier(0.4, 0, 0.2, 1);
}

.chart-bar-item:nth-child(2n) .chart-bar-fill {
  background: linear-gradient(90deg, #3b82f6 0%, #2563eb 100%);
}

.chart-bar-item:nth-child(3n) .chart-bar-fill {
  background: linear-gradient(90deg, #eab308 0%, #ca8a04 100%);
}

.chart-bar-item:nth-child(4n) .chart-bar-fill {
  background: linear-gradient(90deg, #8b5cf6 0%, #7c3aed 100%);
}

/* Quick Actions Sidebar */
.quick-actions-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.btn-action {
  display: block;
  text-align: center;
  padding: 0.75rem 1rem;
  border-radius: 8px;
  text-decoration: none;
  font-weight: 700;
  font-size: 0.9rem;
  transition: all 0.2s;
  box-shadow: 0 1px 2px rgba(0,0,0,0.05);
}

.btn-action.primary { background-color: #0f5132; color: white; }
.btn-action.primary:hover { background-color: #146c43; transform: translateY(-1px); }

.btn-action.warning { background-color: #fff3cd; color: #856404; border: 1px solid #ffeeba; }
.btn-action.warning:hover { background-color: #ffe8a1; transform: translateY(-1px); }

.btn-action.success { background-color: #d1fae5; color: #065f46; border: 1px solid #a7f3d0; }
.btn-action.success:hover { background-color: #bbf7d0; transform: translateY(-1px); }

.btn-action.secondary { background-color: #f1f5f9; color: #475569; border: 1px solid #e2e8f0; }
.btn-action.secondary:hover { background-color: #e2e8f0; transform: translateY(-1px); }

.mt-4 {
  margin-top: 1.5rem;
}
</style>
