<script setup lang="ts">
import { ref, onMounted, computed, watch } from 'vue';
import { useRoute } from 'vue-router';
import { useRequestsStore } from '../stores/requests';
import { useAuthStore } from '../stores/auth';
import type { RequestHeader } from '../types';
import StatusBadge from '../components/StatusBadge.vue';

const requestsStore = useRequestsStore();
const authStore = useAuthStore();
const route = useRoute();

const activeFilter = ref<string>('ALL'); // ALL, PendingApproval, Approved, Rejected, Dispatched
const searchNumber = ref('');
const selectedRequest = ref<RequestHeader | null>(null);
const showModal = ref(false);

const loadRequests = async () => {
  // พนักงานธรรมดาดึงเฉพาะของตัวเอง หัวหน้างาน/สโตร์ดึงทั้งหมด
  const reqId = authStore.userRole === 'Employee' ? authStore.user?.id : undefined;
  
  let statusParam: string | undefined = undefined;
  if (activeFilter.value !== 'ALL') {
    statusParam = activeFilter.value;
  }
  
  await requestsStore.fetchRequests(statusParam, reqId);
};

onMounted(async () => {
  await loadRequests();
  
  // ตรวจสอบ query string (เช็คเผื่อมีกดมาจาก dashboard เพื่อดูแบบระบุไอดีเจาะจง)
  if (route.query.id) {
    const reqId = Number(route.query.id);
    handleViewDetails(reqId);
  }
});

// ตรวจจับการเปลี่ยนแปลงฟิลเตอร์สถานะ
watch(activeFilter, async () => {
  await loadRequests();
});

// ฟิลเตอร์ Client-side สำหรับค้นหาเลขใบเบิก
const filteredRequests = computed(() => {
  if (!searchNumber.value) return requestsStore.requests;
  return requestsStore.requests.filter(r => 
    r.requestNumber.toLowerCase().includes(searchNumber.value.toLowerCase()) ||
    r.requesterName.toLowerCase().includes(searchNumber.value.toLowerCase())
  );
});

// ดูรายละเอียดใบเบิก
const handleViewDetails = async (id: number) => {
  const req = await requestsStore.fetchRequestById(id);
  if (req) {
    selectedRequest.value = req;
    showModal.value = true;
  }
};

const getCategoryName = (cat: string) => {
  switch (cat) {
    case 'PPE': return 'อุปกรณ์ป้องกันภัย (PPE)';
    case 'Stationery': return 'เครื่องเขียน & ออฟฟิศ';
    case 'ITEquipment': return 'อุปกรณ์ไอที';
    case 'ProductionConsumables': return 'อุปกรณ์สิ้นเปลืองไลน์ผลิต';
    default: return cat;
  }
};



// คำนวณราคารวมของรายละเอียด
const getRequestTotalAmount = (req: RequestHeader) => {
  return req.details.reduce((sum, item) => sum + (item.unitPrice * item.requestedQuantity), 0);
};
</script>

<template>
  <div class="list-container">
    <div class="list-header">
      <div>
        <h1>ประวัติรายการเบิกพัสดุ</h1>
        <p class="subtitle">
          {{ authStore.userRole === 'Employee' ? 'รายการเบิกส่วนบุคคลของคุณ' : 'รายการเบิกพัสดุอุปกรณ์ทั้งหมดของโรงงาน' }}
        </p>
      </div>
    </div>

    <!-- แผงกรองข้อมูลและค้นหา -->
    <div class="filters-panel card">
      <div class="filters-left">
        <button 
          @click="activeFilter = 'ALL'" 
          :class="['filter-tab', { active: activeFilter === 'ALL' }]"
        >
          ทั้งหมด
        </button>
        <button 
          @click="activeFilter = 'PendingApproval'" 
          :class="['filter-tab', { active: activeFilter === 'PendingApproval' }]"
        >
          ⏳ รออนุมัติ
        </button>
        <button 
          @click="activeFilter = 'Approved'" 
          :class="['filter-tab', { active: activeFilter === 'Approved' }]"
        >
          📦 อนุมัติแล้ว (รอจ่าย)
        </button>
        <button 
          @click="activeFilter = 'Dispatched'" 
          :class="['filter-tab', { active: activeFilter === 'Dispatched' }]"
        >
          ✅ จ่ายของแล้ว
        </button>
        <button 
          @click="activeFilter = 'Rejected'" 
          :class="['filter-tab', { active: activeFilter === 'Rejected' }]"
        >
          ❌ ปฏิเสธ
        </button>
      </div>

      <div class="filters-right">
        <input 
          type="text" 
          v-model="searchNumber" 
          placeholder="ค้นหาเลขใบเบิก / ชื่อผู้เบิก..." 
          class="search-control"
        />
      </div>
    </div>

    <!-- ตารางรายการใบเบิก -->
    <div class="table-card card mt-4">
      <div class="card-body p-0">
        <div class="table-responsive" v-if="filteredRequests.length > 0">
          <table class="table">
            <thead>
              <tr>
                <th>เลขใบเบิก</th>
                <th>ผู้เบิกพัสดุ</th>
                <th>วันที่ยื่นคำขอ</th>
                <th class="text-right">รายการพัสดุ</th>
                <th class="text-right">ราคารวมโดยประมาณ</th>
                <th>สถานะ</th>
                <th class="text-center">การดำเนินการ</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="req in filteredRequests" :key="req.id">
                <td>
                  <span class="req-number font-bold">{{ req.requestNumber }}</span>
                </td>
                <td>
                  <div class="name-dept">
                    <span class="font-bold">{{ req.requesterName }}</span>
                    <small class="text-muted">{{ req.requesterDepartment }}</small>
                  </div>
                </td>
                <td>
                  {{ new Date(req.requestDate).toLocaleDateString('th-TH') }} 
                  <small class="text-muted block">{{ new Date(req.requestDate).toLocaleTimeString('th-TH', {hour: '2-digit', minute:'2-digit'}) }} น.</small>
                </td>
                <td class="text-right font-semibold">{{ req.details.length }} รายการ</td>
                <td class="text-right font-bold text-success">{{ getRequestTotalAmount(req).toLocaleString('th-TH') }} บ.</td>
                <td>
                  <StatusBadge :status="req.status" />
                </td>
                <td class="text-center">
                  <button @click="handleViewDetails(req.id)" class="btn btn-outline btn-sm">
                    🔍 เปิดดูรายละเอียด
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="empty-state" v-else>
          <div class="empty-icon">📁</div>
          <p>ไม่พบรายการใบเบิกที่ค้นหาในขณะนี้</p>
        </div>
      </div>
    </div>

    <!-- Modal รายละเอียดใบเบิก -->
    <div class="modal-backdrop" v-if="showModal && selectedRequest" @click="showModal = false">
      <div class="modal-card" @click.stop>
        <div class="modal-header">
          <h2>รายละเอียดใบเบิก: {{ selectedRequest.requestNumber }}</h2>
          <button @click="showModal = false" class="modal-close-btn">&times;</button>
        </div>
        <div class="modal-body">
          <!-- Metadata Grid -->
          <div class="meta-grid">
            <div class="meta-item">
              <span class="meta-label">ผู้ขอเบิก:</span>
              <span class="meta-val">{{ selectedRequest.requesterName }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">ฝ่าย/แผนก:</span>
              <span class="meta-val">{{ selectedRequest.requesterDepartment }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">วันที่ส่งเบิก:</span>
              <span class="meta-val">{{ new Date(selectedRequest.requestDate).toLocaleString('th-TH') }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">สถานะปัจจุบัน:</span>
              <span class="meta-val"><StatusBadge :status="selectedRequest.status" /></span>
            </div>
            <div class="meta-item" v-if="selectedRequest.approverName">
              <span class="meta-label">ผู้จัดการ/สโตร์:</span>
              <span class="meta-val">{{ selectedRequest.approverName }}</span>
            </div>
            <div class="meta-item" v-if="selectedRequest.actionDate">
              <span class="meta-label">วันที่ดำเนินการ:</span>
              <span class="meta-val">{{ new Date(selectedRequest.actionDate).toLocaleString('th-TH') }}</span>
            </div>
          </div>

          <div class="remarks-box mt-3" v-if="selectedRequest.remarks">
            <div class="remarks-title">บันทึกหมายเหตุ/เหตุผล:</div>
            <p class="remarks-content">{{ selectedRequest.remarks }}</p>
          </div>

          <!-- Items Table -->
          <div class="items-section mt-4">
            <h3>รายการพัสดุที่เบิก</h3>
            <table class="table modal-table mt-2">
              <thead>
                <tr>
                  <th>พัสดุอุปกรณ์</th>
                  <th>หมวดหมู่</th>
                  <th class="text-right">เบิก (Qty)</th>
                  <th class="text-right" v-if="selectedRequest.status === 'Dispatched'">จ่ายจริง (Qty)</th>
                  <th class="text-right">ราคาต่อหน่วย</th>
                  <th class="text-right">ราคารวม</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="item in selectedRequest.details" :key="item.id">
                  <td>
                    <span class="font-semibold">{{ item.itemName }}</span>
                  </td>
                  <td>{{ getCategoryName(item.itemCategory) }}</td>
                  <td class="text-right font-bold">{{ item.requestedQuantity }} {{ item.unit }}</td>
                  <td class="text-right font-bold text-success" v-if="selectedRequest.status === 'Dispatched'">
                    {{ item.approvedQuantity }} {{ item.unit }}
                  </td>
                  <td class="text-right">{{ item.unitPrice.toLocaleString('th-TH') }} บ.</td>
                  <td class="text-right font-extrabold text-success">
                    {{ (item.unitPrice * (selectedRequest.status === 'Dispatched' ? item.approvedQuantity : item.requestedQuantity)).toLocaleString('th-TH') }} บ.
                  </td>
                </tr>
                <tr class="modal-summary-row">
                  <td :colspan="selectedRequest.status === 'Dispatched' ? 5 : 4" class="text-right font-bold">รวมยอดเงินเบิกประมาณ:</td>
                  <td class="text-right font-extrabold text-primary">
                    {{ getRequestTotalAmount(selectedRequest).toLocaleString('th-TH') }} บ.
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
        <div class="modal-footer">
          <button @click="showModal = false" class="btn btn-primary">ปิดหน้าต่าง</button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.list-container {
  max-width: 1280px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.list-header {
  margin-bottom: 2rem;
}

.list-header h1 {
  font-size: 1.75rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.subtitle {
  color: #64748b;
  margin-top: 0.25rem;
}

.filters-panel {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 1.5rem;
  flex-wrap: wrap;
  gap: 1rem;
}

.filters-left {
  display: flex;
  gap: 0.5rem;
  flex-wrap: wrap;
}

.filter-tab {
  background-color: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 0.5rem 1rem;
  font-size: 0.85rem;
  font-weight: 600;
  color: #475569;
  cursor: pointer;
  transition: all 0.2s;
}

.filter-tab:hover {
  background-color: #e2e8f0;
}

.filter-tab.active {
  background-color: #0f5132;
  color: white;
  border-color: #0f5132;
}

.filters-right {
  min-width: 250px;
}

.search-control {
  width: 100%;
  padding: 0.5rem 1rem;
  font-size: 0.9rem;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  outline: none;
}

.search-control:focus {
  border-color: #10b981;
}

.card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  box-shadow: 0 4px 12px -2px rgba(0, 0, 0, 0.03);
  overflow: hidden;
}

.card-body {
  padding: 1.5rem;
}

.p-0 {
  padding: 0 !important;
}

/* Table styles */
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
  padding: 1rem 1.25rem;
  border-bottom: 2px solid #f1f5f9;
  font-weight: 700;
  color: #475569;
  font-size: 0.85rem;
}

.table td {
  padding: 1.25rem;
  border-bottom: 1px solid #f1f5f9;
  font-size: 0.9rem;
  vertical-align: middle;
}

.table tr:hover td {
  background-color: #f8fafc;
}

.font-bold {
  font-weight: 700;
}

.font-semibold {
  font-weight: 600;
}

.font-extrabold {
  font-weight: 800;
}

.text-right {
  text-align: right;
}

.text-center {
  text-align: center;
}

.text-primary {
  color: #2563eb;
}

.text-success {
  color: #059669;
}

.text-muted {
  color: #64748b;
}

.block {
  display: block;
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
  padding: 4rem 2rem;
  color: #94a3b8;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
}

.btn {
  font-weight: 700;
  padding: 0.5rem 1rem;
  border-radius: 6px;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.85rem;
  display: inline-flex;
  align-items: center;
}

.btn-outline {
  background-color: transparent;
  color: #475569;
  border: 1px solid #cbd5e1;
}

.btn-outline:hover {
  background-color: #f1f5f9;
  border-color: #94a3b8;
}

.btn-sm {
  padding: 0.4rem 0.75rem;
  font-size: 0.8rem;
}

.btn-primary {
  background-color: #0f5132;
  color: white;
}

.btn-primary:hover {
  background-color: #146c43;
}

/* Modal Styling */
.modal-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(15, 23, 42, 0.6);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 1.5rem;
  backdrop-filter: blur(4px);
}

.modal-card {
  background-color: white;
  width: 100%;
  max-width: 800px;
  border-radius: 16px;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
  max-height: 90vh;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
}

.modal-header {
  padding: 1.25rem 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h2 {
  font-size: 1.25rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.modal-close-btn {
  background: none;
  border: none;
  font-size: 1.75rem;
  font-weight: bold;
  cursor: pointer;
  color: #94a3b8;
}

.modal-close-btn:hover {
  color: #475569;
}

.modal-body {
  padding: 1.5rem;
  overflow-y: auto;
  flex: 1;
}

.meta-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
  gap: 1rem;
  background-color: #f8fafc;
  padding: 1.25rem;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.meta-item {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.meta-label {
  font-size: 0.75rem;
  font-weight: 700;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.meta-val {
  font-weight: 700;
  color: #1e293b;
  font-size: 0.9rem;
}

.remarks-box {
  background-color: #fffbeb;
  border: 1px solid #fde68a;
  padding: 1rem;
  border-radius: 8px;
}

.remarks-title {
  font-weight: 700;
  font-size: 0.8rem;
  color: #d97706;
  text-transform: uppercase;
  margin-bottom: 0.25rem;
}

.remarks-content {
  font-size: 0.9rem;
  color: #451a03;
  margin: 0;
}

.modal-table th {
  padding: 0.75rem 1rem;
}

.modal-table td {
  padding: 0.85rem 1rem;
}

.modal-summary-row td {
  border-top: 2px solid #e2e8f0;
  background-color: #f8fafc;
  padding: 1rem;
}

.modal-footer {
  padding: 1rem 1.5rem;
  border-top: 1px solid #e2e8f0;
  display: flex;
  justify-content: flex-end;
}

.mt-2 { margin-top: 0.5rem; }
.mt-3 { margin-top: 1rem; }
.mt-4 { margin-top: 1.5rem; }
</style>
