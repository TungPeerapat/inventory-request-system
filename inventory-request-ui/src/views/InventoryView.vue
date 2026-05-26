<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useInventoryStore } from '../stores/inventory';
import { useAuthStore } from '../stores/auth';
import type { ItemCategory } from '../types';

const inventoryStore = useInventoryStore();
const authStore = useAuthStore();

// State สำหรับการจัดตั้งโมดอลเติมสต็อก (Restock Modal)
const showRestockModal = ref(false);
const restockItemId = ref<number | null>(null);
const restockItemName = ref('');
const restockQuantity = ref(10);

// State สำหรับโมดอลเพิ่มสินค้าใหม่ (Add Item Modal)
const showAddItemModal = ref(false);
const newItem = ref({
  name: '',
  description: '',
  category: 'PPE' as ItemCategory,
  stockQuantity: 50,
  reorderLevel: 10,
  unit: 'ชิ้น',
  unitPrice: 100.0
});

const errorMsg = ref('');
const successMsg = ref('');
const isProcessing = ref(false);
const activeTab = ref<string>('ALL'); // ALL, PPE, Stationery, ITEquipment, ProductionConsumables

onMounted(async () => {
  await loadInventory();
});

const loadInventory = async () => {
  const categoryFilter = activeTab.value === 'ALL' ? undefined : activeTab.value;
  await inventoryStore.fetchItems(categoryFilter);
  await inventoryStore.fetchLowStock();
};

const handleTabChange = async (tab: string) => {
  activeTab.value = tab;
  await loadInventory();
};

// --- เปิดโมดอลเติมสต็อก ---
const openRestockModal = (id: number, name: string) => {
  errorMsg.value = '';
  successMsg.value = '';
  restockItemId.value = id;
  restockItemName.value = name;
  restockQuantity.value = 10;
  showRestockModal.value = true;
};

// --- ยืนยันการเติมสต็อก ---
const submitRestock = async () => {
  if (restockItemId.value === null || restockQuantity.value <= 0) return;
  
  isProcessing.value = true;
  errorMsg.value = '';
  successMsg.value = '';
  
  try {
    await inventoryStore.restock(restockItemId.value, restockQuantity.value);
    successMsg.value = `เติมสต็อกพัสดุ ${restockItemName.value} สำเร็จแล้ว (+${restockQuantity.value})`;
    showRestockModal.value = false;
    await loadInventory();
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การเติมสต็อกล้มเหลว';
  } finally {
    isProcessing.value = false;
  }
};

// --- เปิดโมดอลเพิ่มสินค้า ---
const openAddItemModal = () => {
  errorMsg.value = '';
  successMsg.value = '';
  newItem.value = {
    name: '',
    description: '',
    category: 'PPE',
    stockQuantity: 50,
    reorderLevel: 10,
    unit: 'ชิ้น',
    unitPrice: 100.0
  };
  showAddItemModal.value = true;
};

// --- ยืนยันการเพิ่มสินค้าใหม่ ---
const submitAddItem = async () => {
  if (!newItem.value.name) {
    errorMsg.value = 'กรุณากรอกชื่อสินค้าพัสดุ';
    return;
  }
  
  isProcessing.value = true;
  errorMsg.value = '';
  successMsg.value = '';
  
  try {
    await inventoryStore.createItem(newItem.value);
    successMsg.value = `เพิ่มรายการสินค้าใหม่ '${newItem.value.name}' สำเร็จแล้ว`;
    showAddItemModal.value = false;
    await loadInventory();
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การสร้างสินค้าใหม่ล้มเหลว';
  } finally {
    isProcessing.value = false;
  }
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
  <div class="inventory-container">
    <div class="inventory-header">
      <div>
        <h1>บริหารจัดการคลังพัสดุ</h1>
        <p class="subtitle">ตรวจสอบสถานะสินค้าคงคลัง ระดับเกณฑ์แจ้งเตือน และบันทึกพัสดุรับเข้า</p>
      </div>
      <div>
        <!-- ปุ่มเพิ่มสินค้าสำหรับ Storekeeper -->
        <button 
          v-if="authStore.userRole === 'Storekeeper'" 
          @click="openAddItemModal" 
          class="btn btn-primary"
        >
          ➕ ลงทะเบียนพัสดุใหม่
        </button>
      </div>
    </div>

    <div class="alert alert-success" v-if="successMsg">
      {{ successMsg }}
    </div>

    <div class="alert alert-danger" v-if="errorMsg">
      ⚠️ {{ errorMsg }}
    </div>

    <!-- Category Tabs -->
    <div class="tabs-bar card">
      <button 
        @click="handleTabChange('ALL')" 
        :class="['tab-btn', { active: activeTab === 'ALL' }]"
      >
        สินค้าทั้งหมด
      </button>
      <button 
        @click="handleTabChange('PPE')" 
        :class="['tab-btn', { active: activeTab === 'PPE' }]"
      >
        🛡️ อุปกรณ์ป้องกันภัย (PPE)
      </button>
      <button 
        @click="handleTabChange('Stationery')" 
        :class="['tab-btn', { active: activeTab === 'Stationery' }]"
      >
        📄 เครื่องเขียนออฟฟิศ
      </button>
      <button 
        @click="handleTabChange('ITEquipment')" 
        :class="['tab-btn', { active: activeTab === 'ITEquipment' }]"
      >
        💻 อุปกรณ์ไอที
      </button>
      <button 
        @click="handleTabChange('ProductionConsumables')" 
        :class="['tab-btn', { active: activeTab === 'ProductionConsumables' }]"
      >
        🔧 วัสดุสิ้นเปลืองโรงงาน
      </button>
    </div>

    <!-- Inventory Table Card -->
    <div class="table-card card mt-4">
      <div class="card-body p-0">
        <div class="table-responsive" v-if="inventoryStore.items.length > 0">
          <table class="table">
            <thead>
              <tr>
                <th>ไอดี</th>
                <th>รายการพัสดุอุปกรณ์</th>
                <th>หมวดหมู่</th>
                <th class="text-right">จำนวนคงคลัง</th>
                <th class="text-right">ระดับแจ้งเตือน (Min)</th>
                <th class="text-right">ราคาประมาณ</th>
                <th class="text-center" v-if="authStore.userRole === 'Storekeeper'">การจัดการสต็อก</th>
              </tr>
            </thead>
            <tbody>
              <tr 
                v-for="item in inventoryStore.items" 
                :key="item.id"
                :class="{ 'row-warning': item.stockQuantity <= item.reorderLevel }"
              >
                <td><small class="text-muted">#{{ item.id }}</small></td>
                <td>
                  <div class="item-meta">
                    <span class="item-title font-bold">{{ item.name }}</span>
                    <small class="text-muted">{{ item.description || 'ไม่มีคำอธิบาย' }}</small>
                  </div>
                </td>
                <td>
                  <span class="badge-category">{{ formatCategoryName(item.category) }}</span>
                </td>
                <td class="text-right">
                  <span 
                    :class="['qty-badge', item.stockQuantity <= item.reorderLevel ? 'qty-low' : 'qty-normal']"
                  >
                    {{ item.stockQuantity }} {{ item.unit }}
                  </span>
                </td>
                <td class="text-right font-semibold">{{ item.reorderLevel }} {{ item.unit }}</td>
                <td class="text-right font-bold text-success">{{ item.unitPrice.toLocaleString('th-TH') }} บ.</td>
                
                <!-- คอลัมน์จัดการสต็อก สำหรับสโตร์คลังสินค้า -->
                <td class="text-center" v-if="authStore.userRole === 'Storekeeper'">
                  <button 
                    @click="openRestockModal(item.id, item.name)" 
                    class="btn btn-outline-success btn-sm"
                  >
                    📥 เติมสต็อกสินค้า
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="empty-state" v-else>
          <div class="empty-icon">📦</div>
          <p>ไม่มีสินค้าพัสดุคงเหลือในคลังขณะนี้</p>
        </div>
      </div>
    </div>

    <!-- Modal: เติมสต็อกสินค้า (Restock Modal) -->
    <div class="modal-backdrop" v-if="showRestockModal" @click="showRestockModal = false">
      <div class="modal-card mini" @click.stop>
        <div class="modal-header">
          <h2>รับเข้าสินค้า / เติมสต็อก</h2>
          <button @click="showRestockModal = false" class="modal-close-btn">&times;</button>
        </div>
        <div class="modal-body">
          <p class="modal-subtitle">พัสดุ: <strong>{{ restockItemName }}</strong></p>
          <div class="form-group mt-3">
            <label for="restock-qty">จำนวนพัสดุรับเข้าคลังคราวนี้</label>
            <input 
              type="number" 
              id="restock-qty" 
              v-model.number="restockQuantity" 
              min="1" 
              class="form-control"
              :disabled="isProcessing"
            />
          </div>
        </div>
        <div class="modal-footer">
          <button @click="showRestockModal = false" class="btn btn-outline" :disabled="isProcessing">ยกเลิก</button>
          <button @click="submitRestock" class="btn btn-primary" :disabled="isProcessing">
            {{ isProcessing ? 'กำลังบันทึก...' : 'บันทึกรับสต็อก' }}
          </button>
        </div>
      </div>
    </div>

    <!-- Modal: เพิ่มสินค้าใหม่ (Add Item Modal) -->
    <div class="modal-backdrop" v-if="showAddItemModal" @click="showAddItemModal = false">
      <div class="modal-card" @click.stop>
        <div class="modal-header">
          <h2>ลงทะเบียนพัสดุชิ้นใหม่เข้าคลัง</h2>
          <button @click="showAddItemModal = false" class="modal-close-btn">&times;</button>
        </div>
        <div class="modal-body">
          <div class="alert alert-danger" v-if="errorMsg">
            {{ errorMsg }}
          </div>

          <div class="form-grid">
            <div class="form-group span-2">
              <label for="new-name">ชื่อพัสดุอุปกรณ์ *</label>
              <input 
                type="text" 
                id="new-name" 
                v-model="newItem.name" 
                placeholder="เช่น แว่นตานิรภัยมาตรฐานอุตสาหกรรม SCGP" 
                class="form-control"
                :disabled="isProcessing"
              />
            </div>

            <div class="form-group span-2">
              <label for="new-desc">คำอธิบายรายละเอียด</label>
              <textarea 
                id="new-desc" 
                v-model="newItem.description" 
                rows="2" 
                placeholder="รายละเอียดการนำไปใช้หรือมาตรฐานการผลิต" 
                class="form-control"
                :disabled="isProcessing"
              ></textarea>
            </div>

            <div class="form-group">
              <label for="new-cat">หมวดหมู่สินค้า</label>
              <select id="new-cat" v-model="newItem.category" class="form-control" :disabled="isProcessing">
                <option value="PPE">🛡️ อุปกรณ์ป้องกันภัย (PPE)</option>
                <option value="Stationery">📄 เครื่องเขียนออฟฟิศ</option>
                <option value="ITEquipment">💻 อุปกรณ์ไอที</option>
                <option value="ProductionConsumables">🔧 วัสดุสิ้นเปลืองโรงงาน</option>
              </select>
            </div>

            <div class="form-group">
              <label for="new-unit">หน่วยนับพัสดุ</label>
              <input 
                type="text" 
                id="new-unit" 
                v-model="newItem.unit" 
                placeholder="ชิ้น / คู่ / รีม / กล่อง" 
                class="form-control"
                :disabled="isProcessing"
              />
            </div>

            <div class="form-group">
              <label for="new-qty">จำนวนพัสดุเริ่มต้นคงเหลือ</label>
              <input 
                type="number" 
                id="new-qty" 
                v-model.number="newItem.stockQuantity" 
                min="0"
                class="form-control"
                :disabled="isProcessing"
              />
            </div>

            <div class="form-group">
              <label for="new-reorder">ระดับแจ้งเตือนขั้นต่ำ (Reorder Level)</label>
              <input 
                type="number" 
                id="new-reorder" 
                v-model.number="newItem.reorderLevel" 
                min="0"
                class="form-control"
                :disabled="isProcessing"
              />
            </div>

            <div class="form-group span-2">
              <label for="new-price">ราคาต่อหน่วยพัสดุ (บาท)</label>
              <input 
                type="number" 
                id="new-price" 
                v-model.number="newItem.unitPrice" 
                min="0"
                step="0.01"
                class="form-control"
                :disabled="isProcessing"
              />
            </div>
          </div>
        </div>
        <div class="modal-footer">
          <button @click="showAddItemModal = false" class="btn btn-outline" :disabled="isProcessing">ยกเลิก</button>
          <button @click="submitAddItem" class="btn btn-primary" :disabled="isProcessing">
            {{ isProcessing ? 'กำลังลงทะเบียน...' : '✓ ลงทะเบียนและจัดเก็บ' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.inventory-container {
  max-width: 1280px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.inventory-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
  flex-wrap: wrap;
  gap: 1rem;
}

.inventory-header h1 {
  font-size: 1.75rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.subtitle {
  color: #64748b;
  margin-top: 0.25rem;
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

/* Category Tabs Styles */
.tabs-bar {
  display: flex;
  padding: 0.5rem;
  gap: 0.5rem;
  background-color: #f8fafc;
  overflow-x: auto;
}

.tab-btn {
  background: none;
  border: none;
  padding: 0.6rem 1.2rem;
  font-size: 0.9rem;
  font-weight: 700;
  color: #64748b;
  border-radius: 8px;
  cursor: pointer;
  white-space: nowrap;
  transition: all 0.2s;
}

.tab-btn:hover {
  background-color: #f1f5f9;
  color: #1e293b;
}

.tab-btn.active {
  background-color: #0f5132;
  color: white;
}

/* Table styling */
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

/* Warning row for low stock */
.row-warning {
  background-color: #fffaf0;
}

.row-warning:hover td {
  background-color: #fff6e5 !important;
}

.item-meta {
  display: flex;
  flex-direction: column;
}

.item-title {
  color: #1e293b;
  font-size: 0.95rem;
}

.badge-category {
  background-color: #f1f5f9;
  color: #475569;
  font-size: 0.75rem;
  font-weight: 600;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
}

.qty-badge {
  display: inline-block;
  font-weight: 700;
  padding: 0.25rem 0.6rem;
  border-radius: 6px;
  font-size: 0.85rem;
}

.qty-normal {
  background-color: #ecfdf5;
  color: #059669;
}

.qty-low {
  background-color: #fee2e2;
  color: #dc2626;
  border: 1px solid #fecaca;
  animation: border-flash 2s infinite;
}

@keyframes border-flash {
  0% { border-color: #fecaca; }
  50% { border-color: #ef4444; }
  100% { border-color: #fecaca; }
}

.text-right { text-align: right; }
.text-center { text-align: center; }
.font-bold { font-weight: 700; }
.font-semibold { font-weight: 600; }
.text-success { color: #059669; }
.text-muted { color: #64748b; }

.empty-state {
  text-align: center;
  padding: 4rem 2rem;
  color: #94a3b8;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 1rem;
}

/* Modal styling */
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
  max-width: 600px;
  border-radius: 16px;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
  max-height: 90vh;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
}

.modal-card.mini {
  max-width: 400px;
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

.modal-subtitle {
  font-size: 0.95rem;
  color: #475569;
  margin: 0;
}

.modal-body {
  padding: 1.5rem;
}

.modal-footer {
  padding: 1rem 1.5rem;
  border-top: 1px solid #e2e8f0;
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

/* Grid form layout */
.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
}

.span-2 {
  grid-column: span 2;
}

.form-group {
  margin-bottom: 1.25rem;
}

.form-group label {
  display: block;
  font-weight: 600;
  margin-bottom: 0.5rem;
  color: #475569;
  font-size: 0.85rem;
}

.form-control {
  width: 100%;
  padding: 0.75rem 1rem;
  font-size: 0.95rem;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  outline: none;
  transition: all 0.2s;
  box-sizing: border-box;
}

.form-control:focus {
  border-color: #10b981;
  box-shadow: 0 0 0 3px rgba(16, 185, 129, 0.15);
}

.btn {
  font-weight: 700;
  padding: 0.6rem 1.25rem;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.9rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.btn-primary {
  background-color: #0f5132;
  color: white;
}

.btn-primary:hover:not(:disabled) {
  background-color: #146c43;
}

.btn-outline-success {
  background-color: transparent;
  color: #0f5132;
  border: 1px solid #0f5132;
}

.btn-outline-success:hover {
  background-color: #e6f4ea;
}

.btn-outline {
  background-color: transparent;
  color: #64748b;
  border: 1px solid #cbd5e1;
}

.btn-outline:hover {
  background-color: #f1f5f9;
}

.btn-sm {
  padding: 0.4rem 0.8rem;
  font-size: 0.8rem;
  border-radius: 6px;
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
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
