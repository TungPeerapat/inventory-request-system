<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { useRequestsStore } from '../stores/requests';
import { useAuthStore } from '../stores/auth';
import type { RequestHeader } from '../types';
import StatusBadge from '../components/StatusBadge.vue';

const requestsStore = useRequestsStore();
const authStore = useAuthStore();

const selectedRequest = ref<RequestHeader | null>(null);
const approvalRemarks = ref('');
const rejectReason = ref('');
const showRejectForm = ref(false);
const errorMsg = ref('');
const successMsg = ref('');
const isProcessing = ref(false);

// ตารางปรับเปลี่ยนจำนวนของที่จะจ่ายจริงของเจ้าหน้าที่สโตร์
const dispatchQuantities = ref<Record<number, number>>({});

onMounted(async () => {
  await loadQueue();
});

// โหลดคิวงานตามสิทธิ์
const loadQueue = async () => {
  // หัวหน้าดึงคิว 'PendingApproval', สโตร์ดึงคิว 'Approved' (รอจ่าย)
  const statusFilter = authStore.userRole === 'Manager' ? 'PendingApproval' : 'Approved';
  await requestsStore.fetchRequests(statusFilter);
  selectedRequest.value = null;
  showRejectForm.value = false;
  approvalRemarks.value = '';
  rejectReason.value = '';
  dispatchQuantities.value = {};
};

// คัดเลือกใบเบิกตามคิวสิทธิ์ของหน้าปัจจุบัน
const queueRequests = computed(() => {
  return requestsStore.requests;
});

// เมื่อกดเลือกใบเบิกจากรายการคิว
const handleSelectRequest = async (req: RequestHeader) => {
  errorMsg.value = '';
  successMsg.value = '';
  showRejectForm.value = false;
  approvalRemarks.value = '';
  rejectReason.value = '';
  
  const fullReq = await requestsStore.fetchRequestById(req.id);
  if (fullReq) {
    selectedRequest.value = fullReq;
    
    // ตั้งค่าเริ่มต้นจำนวนจ่ายจริงสำหรับสโตร์ (เท่ากับจำนวนเบิก)
    if (authStore.userRole === 'Storekeeper') {
      const qtys: Record<number, number> = {};
      fullReq.details.forEach(d => {
        qtys[d.id] = d.requestedQuantity;
      });
      dispatchQuantities.value = qtys;
    }
  }
};

// --- ฝั่งหัวหน้าอนุมัติ (Manager) ---
const handleApprove = async () => {
  if (!selectedRequest.value) return;
  
  isProcessing.value = true;
  errorMsg.value = '';
  successMsg.value = '';
  
  try {
    await requestsStore.approveRequest(
      selectedRequest.value.id,
      authStore.user?.id || 0,
      approvalRemarks.value || 'Approved by Manager'
    );
    
    successMsg.value = `อนุมัติใบเบิก ${selectedRequest.value.requestNumber} สำเร็จแล้ว`;
    await loadQueue();
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การอนุมัติใบเบิกล้มเหลว';
  } finally {
    isProcessing.value = false;
  }
};

const handleReject = async () => {
  if (!selectedRequest.value) return;
  if (!rejectReason.value) {
    errorMsg.value = 'กรุณากรอกเหตุผลที่ปฏิเสธการอนุมัติ';
    return;
  }
  
  isProcessing.value = true;
  errorMsg.value = '';
  successMsg.value = '';
  
  try {
    await requestsStore.rejectRequest(
      selectedRequest.value.id,
      authStore.user?.id || 0,
      rejectReason.value
    );
    
    successMsg.value = `ปฏิเสธอนุมัติใบเบิก ${selectedRequest.value.requestNumber} เรียบร้อยแล้ว`;
    await loadQueue();
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การปฏิเสธใบเบิกล้มเหลว';
  } finally {
    isProcessing.value = false;
  }
};

// --- ฝั่งเจ้าหน้าที่สโตร์จ่ายของ (Storekeeper) ---
const handleDispatch = async () => {
  if (!selectedRequest.value) return;
  
  isProcessing.value = true;
  errorMsg.value = '';
  successMsg.value = '';
  
  try {
    // แปลงข้อมูลที่แก้ไขจำนวนกลับเป็นโครงสร้างของ Dto
    const customDetails = selectedRequest.value.details.map(d => ({
      id: d.id,
      inventoryItemId: d.inventoryItemId,
      itemName: d.itemName,
      itemCategory: d.itemCategory,
      unit: d.unit,
      requestedQuantity: d.requestedQuantity,
      approvedQuantity: dispatchQuantities.value[d.id] || 0,
      unitPrice: d.unitPrice
    }));

    // ตรวจสอบว่าไม่มีตัวใดจ่ายเกินกว่าสต็อกคงเหลือ
    await requestsStore.dispatchRequest(
      selectedRequest.value.id,
      authStore.user?.id || 0,
      customDetails
    );

    successMsg.value = `จ่ายวัสดุอุปกรณ์ของใบเบิก ${selectedRequest.value.requestNumber} และอัปเดตสต็อกเรียบร้อยแล้ว`;
    await loadQueue();
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การยืนยันจ่ายของล้มเหลว ตรวจสอบสต็อกสินค้าในคลัง';
  } finally {
    isProcessing.value = false;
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
</script>

<template>
  <div class="approvals-container">
    <div class="approvals-header">
      <h1>
        {{ authStore.userRole === 'Manager' ? 'หน้าต่างพิจารณาอนุมัติคำขอ' : 'หน้าต่างเบิกจ่ายและหักคลังพัสดุ' }}
      </h1>
      <p class="subtitle">
        {{ authStore.userRole === 'Manager' 
          ? 'พิจารณารายละเอียดใบขอเบิกของพนักงานในสังกัดและอนุมัติใช้งาน' 
          : 'ตรวจสอบใบเบิกที่ผ่านการอนุมัติ เตรียมจัดจ่ายพัสดุ และหักลบยอดจริงในคลังสินค้า' }}
      </p>
    </div>

    <div class="alert alert-success" v-if="successMsg">
      {{ successMsg }}
    </div>

    <div class="alert alert-danger" v-if="errorMsg">
      ⚠️ {{ errorMsg }}
    </div>

    <div class="approvals-body">
      <!-- Left column: คิวใบเบิก -->
      <div class="queue-card card">
        <div class="card-header">
          <h2>
            {{ authStore.userRole === 'Manager' ? '📥 คิวรอการอนุมัติ' : '📦 คิวรอเบิกจ่ายสินค้า' }}
          </h2>
          <span class="queue-badge">{{ queueRequests.length }} ใบงาน</span>
        </div>
        <div class="card-body p-0">
          <div class="queue-list" v-if="queueRequests.length > 0">
            <div 
              v-for="req in queueRequests" 
              :key="req.id" 
              :class="['queue-item', { active: selectedRequest?.id === req.id }]"
              @click="handleSelectRequest(req)"
            >
              <div class="queue-item-header">
                <span class="req-no">{{ req.requestNumber }}</span>
                <span class="req-date">{{ new Date(req.requestDate).toLocaleDateString('th-TH') }}</span>
              </div>
              <div class="queue-item-body">
                <div class="requester-name">{{ req.requesterName }}</div>
                <div class="requester-dept">{{ req.requesterDepartment }}</div>
              </div>
              <div class="queue-item-footer">
                <span>{{ req.details.length }} รายการพัสดุ</span>
                <StatusBadge :status="req.status" />
              </div>
            </div>
          </div>
          <div class="empty-queue" v-else>
            <div class="empty-icon">🎉</div>
            <p>ไม่มีใบงานค้างอยู่ในคิวนี้ในขณะนี้</p>
          </div>
        </div>
      </div>

      <!-- Right column: รายละเอียดและการตัดสินใจ -->
      <div class="details-card card">
        <div class="card-header">
          <h2>รายละเอียดการพิจารณาใบงาน</h2>
        </div>
        
        <div class="card-body" v-if="selectedRequest">
          <div class="request-details-header">
            <h3>ใบขอเบิกเลขที่: {{ selectedRequest.requestNumber }}</h3>
            <p class="text-muted">ส่งยื่นเมื่อ: {{ new Date(selectedRequest.requestDate).toLocaleString('th-TH') }}</p>
          </div>

          <!-- Metadata -->
          <div class="info-grid mt-3">
            <div class="info-item">
              <span class="info-label">พนักงานผู้ขอเบิก:</span>
              <span class="info-val">{{ selectedRequest.requesterName }}</span>
            </div>
            <div class="info-item">
              <span class="info-label">แผนก/ฝ่าย:</span>
              <span class="info-val">{{ selectedRequest.requesterDepartment }}</span>
            </div>
            <div class="info-item">
              <span class="info-label">อีเมลติดต่อ:</span>
              <span class="info-val">{{ selectedRequest.remarks ? 'มีหมายเหตุเพิ่มเติม' : '-' }}</span>
            </div>
          </div>

          <div class="remarks-box mt-3" v-if="selectedRequest.remarks">
            <div class="remarks-title">หมายเหตุความจำเป็นของผู้เบิก:</div>
            <p class="remarks-desc">{{ selectedRequest.remarks }}</p>
          </div>

          <!-- Items Table -->
          <div class="items-table-section mt-4">
            <h4>รายการพัสดุที่ขอเบิก</h4>
            <table class="table mt-2">
              <thead>
                <tr>
                  <th>พัสดุอุปกรณ์</th>
                  <th>หมวดหมู่</th>
                  <th class="text-right">จำนวนเบิก</th>
                  <th class="text-right" v-if="authStore.userRole === 'Storekeeper'">จ่ายจริง (Qty)</th>
                  <th class="text-right">ราคาต่อหน่วย</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="item in selectedRequest.details" :key="item.id">
                  <td>
                    <div class="item-name-cell">{{ item.itemName }}</div>
                  </td>
                  <td>{{ getCategoryName(item.itemCategory) }}</td>
                  <td class="text-right font-bold">{{ item.requestedQuantity }} {{ item.unit }}</td>
                  
                  <!-- หากเป็น Storekeeper ให้มีช่องแก้ไขจำนวนเบิกจ่ายจริงได้ -->
                  <td class="text-right" v-if="authStore.userRole === 'Storekeeper'">
                    <div class="dispatch-qty-editor">
                      <input 
                        type="number" 
                        v-model.number="dispatchQuantities[item.id]" 
                        min="0"
                        :max="item.requestedQuantity"
                        class="qty-editor-field"
                        :disabled="isProcessing"
                      />
                      <span class="qty-editor-unit">{{ item.unit }}</span>
                    </div>
                  </td>
                  <td class="text-right">{{ item.unitPrice.toLocaleString('th-TH') }} บ.</td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- แผงคำสั่งอนุมัติ (Manager View) -->
          <div class="action-panel mt-4" v-if="authStore.userRole === 'Manager'">
            <div class="form-group" v-if="!showRejectForm">
              <label for="approval-remarks">ความคิดเห็นหัวหน้างาน (ไม่บังคับ)</label>
              <input 
                type="text" 
                id="approval-remarks" 
                v-model="approvalRemarks" 
                placeholder="ตัวอย่าง: อนุมัติเบิกใช้งานโครงการพิเศษ ไลน์ A" 
                class="form-control"
                :disabled="isProcessing"
              />
            </div>

            <div class="form-group reject-box" v-if="showRejectForm">
              <label for="reject-reason" class="text-danger font-bold">เหตุผลความจำเป็นในการปฏิเสธการอนุมัติ *</label>
              <textarea 
                id="reject-reason" 
                v-model="rejectReason" 
                rows="2" 
                placeholder="กรอกเหตุผล เช่น อุปกรณ์คงคลังพนักงานยังมีอยู่ หรือแผนกอื่นจำเป็นต้องใช้มากกว่า" 
                class="form-control border-danger"
                :disabled="isProcessing"
              ></textarea>
            </div>

            <div class="button-group mt-3">
              <div v-if="!showRejectForm" class="btn-row">
                <button 
                  @click="showRejectForm = true" 
                  class="btn btn-outline-danger"
                  :disabled="isProcessing"
                >
                  ✖ ปฏิเสธคำขอ
                </button>
                <button 
                  @click="handleApprove" 
                  class="btn btn-success"
                  :disabled="isProcessing"
                >
                  ✓ อนุมัติใบเบิก
                </button>
              </div>

              <div v-else class="btn-row">
                <button 
                  @click="showRejectForm = false" 
                  class="btn btn-outline"
                  :disabled="isProcessing"
                >
                  ยกเลิก
                </button>
                <button 
                  @click="handleReject" 
                  class="btn btn-danger"
                  :disabled="isProcessing"
                >
                  ยืนยันการปฏิเสธ
                </button>
              </div>
            </div>
          </div>

          <!-- แผงคำสั่งอนุมัติจ่ายของ (Storekeeper View) -->
          <div class="action-panel mt-4" v-if="authStore.userRole === 'Storekeeper'">
            <p class="storekeeper-hint">
              ℹ️ ตรวจสอบรายการพัสดุและจำนวนจ่ายจริงก่อนคลิกปุ่ม หากพัสดุมีน้อยกว่าที่ขอ สามารถปรับเปลี่ยนจำนวนในตารางแล้วจึงหักยอด
            </p>
            <button 
              @click="handleDispatch" 
              class="btn btn-primary btn-block mt-3"
              :disabled="isProcessing"
            >
              🚚 ยืนยันจัดจ่ายพัสดุและตัดสต็อก (Auto-Inventory Deduction)
            </button>
          </div>
        </div>

        <div class="card-body empty-details" v-else>
          <div class="details-placeholder-icon">📄</div>
          <p>กรุณาเลือกใบเบิกพัสดุจากลิสต์แถบซ้ายมือเพื่อตรวจสอบรายละเอียดความถูกต้อง</p>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.approvals-container {
  max-width: 1280px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.approvals-header {
  margin-bottom: 2rem;
}

.approvals-header h1 {
  font-size: 1.75rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.subtitle {
  color: #64748b;
  margin-top: 0.25rem;
}

.approvals-body {
  display: grid;
  grid-template-columns: 1.25fr 2fr;
  gap: 1.5rem;
  align-items: start;
}

@media (max-width: 992px) {
  .approvals-body {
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

.queue-badge {
  background-color: #f1f5f9;
  color: #475569;
  font-size: 0.8rem;
  font-weight: 700;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
}

.p-0 {
  padding: 0 !important;
}

/* Queue List CSS */
.queue-list {
  display: flex;
  flex-direction: column;
  max-height: 70vh;
  overflow-y: auto;
}

.queue-item {
  padding: 1.25rem;
  border-bottom: 1px solid #f1f5f9;
  cursor: pointer;
  transition: all 0.2s;
}

.queue-item:hover {
  background-color: #f8fafc;
}

.queue-item.active {
  background-color: #f0fdf4;
  border-left: 4px solid #10b981;
}

.queue-item-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.5rem;
}

.req-no {
  font-weight: 700;
  color: #1e293b;
  font-size: 0.95rem;
}

.req-date {
  font-size: 0.75rem;
  color: #64748b;
}

.queue-item-body {
  margin-bottom: 0.75rem;
}

.requester-name {
  font-weight: 600;
  color: #475569;
  font-size: 0.9rem;
}

.requester-dept {
  font-size: 0.75rem;
  color: #94a3b8;
}

.queue-item-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.8rem;
  color: #64748b;
  font-weight: 600;
}

.empty-queue {
  text-align: center;
  padding: 4rem 2rem;
  color: #94a3b8;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
}

/* Details Panel Style */
.request-details-header {
  border-bottom: 1px solid #f1f5f9;
  padding-bottom: 1rem;
}

.request-details-header h3 {
  font-size: 1.25rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
  gap: 1rem;
  background-color: #f8fafc;
  padding: 1rem;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.info-item {
  display: flex;
  flex-direction: column;
}

.info-label {
  font-size: 0.75rem;
  color: #64748b;
  font-weight: 700;
}

.info-val {
  font-weight: 700;
  color: #1e293b;
  font-size: 0.85rem;
}

.remarks-box {
  background-color: #fff9db;
  border: 1px solid #ffe066;
  padding: 0.85rem 1rem;
  border-radius: 8px;
}

.remarks-title {
  font-size: 0.75rem;
  font-weight: 700;
  color: #856404;
}

.remarks-desc {
  font-size: 0.85rem;
  margin: 0.15rem 0 0 0;
  color: #5c3e00;
}

/* Table Style */
.table {
  width: 100%;
  border-collapse: collapse;
}

.table th {
  padding: 0.5rem 0.75rem;
  border-bottom: 2px solid #e2e8f0;
  font-weight: 700;
  color: #475569;
  font-size: 0.8rem;
  text-align: left;
}

.table td {
  padding: 0.75rem;
  border-bottom: 1px solid #f1f5f9;
  font-size: 0.85rem;
  vertical-align: middle;
}

.item-name-cell {
  font-weight: 700;
  color: #1e293b;
}

.text-right { text-align: right; }
.font-bold { font-weight: 700; }

/* Qty Editor for Storekeeper */
.dispatch-qty-editor {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 0.25rem;
}

.qty-editor-field {
  width: 60px;
  padding: 0.25rem 0.4rem;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  text-align: center;
  font-weight: 700;
  font-size: 0.85rem;
  color: #0f5132;
  outline: none;
}

.qty-editor-field:focus {
  border-color: #10b981;
}

.qty-editor-unit {
  font-size: 0.75rem;
  color: #64748b;
  font-weight: 600;
}

/* Action forms */
.action-panel {
  background-color: #f8fafc;
  padding: 1.25rem;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.form-group {
  margin-bottom: 1rem;
}

.form-group label {
  display: block;
  font-weight: 700;
  margin-bottom: 0.4rem;
  color: #475569;
  font-size: 0.8rem;
}

.form-control {
  width: 100%;
  padding: 0.6rem 0.85rem;
  font-size: 0.9rem;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  outline: none;
  box-sizing: border-box;
}

.border-danger {
  border-color: #fecaca;
}

.border-danger:focus {
  border-color: #ef4444;
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.1);
}

.btn-row {
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

.btn {
  font-weight: 700;
  padding: 0.6rem 1.25rem;
  border-radius: 6px;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.85rem;
  display: inline-flex;
  align-items: center;
}

.btn-primary {
  background-color: #0f5132;
  color: white;
}

.btn-primary:hover {
  background-color: #146c43;
}

.btn-success {
  background-color: #10b981;
  color: white;
}

.btn-success:hover {
  background-color: #059669;
}

.btn-danger {
  background-color: #ef4444;
  color: white;
}

.btn-danger:hover {
  background-color: #dc2626;
}

.btn-outline-danger {
  background-color: transparent;
  color: #ef4444;
  border: 1px solid #fecaca;
}

.btn-outline-danger:hover {
  background-color: #fef2f2;
}

.btn-outline {
  background-color: transparent;
  color: #64748b;
  border: 1px solid #cbd5e1;
}

.btn-block {
  width: 100%;
  justify-content: center;
}

.storekeeper-hint {
  font-size: 0.8rem;
  color: #4b5563;
  margin: 0;
}

.empty-details {
  text-align: center;
  padding: 8rem 2rem;
  color: #94a3b8;
}

.details-placeholder-icon {
  font-size: 4rem;
  margin-bottom: 1rem;
}

.alert {
  padding: 0.75rem 1rem;
  border-radius: 8px;
  font-size: 0.9rem;
  margin-bottom: 1rem;
}

.alert-success {
  background-color: #d1fae5;
  color: #065f46;
  border: 1px solid #a7f3d0;
}

.alert-danger {
  background-color: #fee2e2;
  color: #991b1b;
  border: 1px solid #fecaca;
}

.mt-3 { margin-top: 1rem; }
.mt-4 { margin-top: 1.5rem; }
</style>
