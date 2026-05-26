<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { useRouter } from 'vue-router';
import { useInventoryStore } from '../stores/inventory';
import { useRequestsStore } from '../stores/requests';
import { useAuthStore } from '../stores/auth';
import type { InventoryItem } from '../types';

const inventoryStore = useInventoryStore();
const requestsStore = useRequestsStore();
const authStore = useAuthStore();
const router = useRouter();

// รายการสินค้าที่เลือกใส่ "ตะกร้า" เบิก
interface CartItem {
  item: InventoryItem;
  quantity: number;
}

const cart = ref<CartItem[]>([]);
const selectedItemId = ref<number | string>('');
const requestQty = ref<number>(1);
const remarks = ref('');
const errorMsg = ref('');
const submitSuccess = ref(false);
const isSubmitting = ref(false);

onMounted(async () => {
  await inventoryStore.fetchItems();
});

// ดึงรายละเอียดของสินค้าที่เลือกใน dropdown ปัจจุบัน
const selectedItemDetail = computed(() => {
  if (!selectedItemId.value) return null;
  return inventoryStore.items.find(i => i.id === Number(selectedItemId.value)) || null;
});

// เพิ่มสินค้าลงตะกร้าเบิก
const handleAddToCart = () => {
  errorMsg.value = '';
  
  if (!selectedItemDetail.value) {
    errorMsg.value = 'กรุณาเลือกวัสดุอุปกรณ์ที่ต้องการเบิก';
    return;
  }

  const item = selectedItemDetail.value;

  if (requestQty.value <= 0) {
    errorMsg.value = 'จำนวนที่เบิกต้องมากกว่า 0';
    return;
  }

  // ค้นหายอดเบิกรวมของสินค้านี้ในตะกร้าปัจจุบัน (ถ้ามีอยู่แล้ว)
  const existingCartIndex = cart.value.findIndex(c => c.item.id === item.id);
  const existingQty = existingCartIndex !== -1 ? cart.value[existingCartIndex].quantity : 0;
  const totalProposedQty = existingQty + requestQty.value;

  // ตรวจสอบว่าเบิกเกินสต็อกคงเหลือหรือไม่
  if (totalProposedQty > item.stockQuantity) {
    errorMsg.value = `ไม่สามารถเบิกสินค้าเกินจำนวนในคลังได้ (คงเหลือในคลัง: ${item.stockQuantity} ${item.unit}, ในตะกร้ามีแล้ว: ${existingQty} ${item.unit})`;
    return;
  }

  if (existingCartIndex !== -1) {
    cart.value[existingCartIndex].quantity = totalProposedQty;
  } else {
    cart.value.push({
      item,
      quantity: requestQty.value
    });
  }

  // ล้างฟอร์มเลือกสินค้า
  selectedItemId.value = '';
  requestQty.value = 1;
};

// ลบสินค้าออกจากตะกร้า
const handleRemoveFromCart = (index: number) => {
  cart.value.splice(index, 1);
};

// คำนวณราคารวมทั้งหมด
const totalCartPrice = computed(() => {
  return cart.value.reduce((sum, item) => sum + (item.item.unitPrice * item.quantity), 0);
});

// ส่งใบเบิกไปยัง Backend API
const handleSubmitRequest = async () => {
  errorMsg.value = '';
  
  if (cart.value.length === 0) {
    errorMsg.value = 'กรุณาเลือกสินค้าลงตะกร้าอย่างน้อย 1 รายการ';
    return;
  }

  isSubmitting.value = true;
  try {
    const payload = {
      requesterId: authStore.user?.id || 1, // ค่า default หรือ ID จาก Auth Store
      remarks: remarks.value,
      items: cart.value.map(c => ({
        inventoryItemId: c.item.id,
        quantity: c.quantity
      }))
    };

    await requestsStore.createRequest(payload);
    submitSuccess.value = true;
    cart.value = [];
    remarks.value = '';
    
    // ย้ายไปหน้าประวัติหลังจากส่งคำขอสำเร็จ
    setTimeout(() => {
      router.push('/requests');
    }, 2000);
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'เกิดข้อผิดพลาดในการส่งใบเบิกสินค้า';
  } finally {
    isSubmitting.value = false;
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
  <div class="form-container">
    <div class="form-header">
      <h1>สร้างใบเบิกวัสดุอุปกรณ์ใหม่</h1>
      <p class="subtitle">เลือกรายการวัสดุและปริมาณที่ต้องการเบิกใช้ภายในงานโรงงาน</p>
    </div>

    <div class="alert alert-success" v-if="submitSuccess">
      🎉 ส่งใบเบิกสินค้าสำเร็จแล้ว! ระบบกำลังนำคุณไปยังหน้าประวัติการเบิก...
    </div>

    <div class="alert alert-danger" v-if="errorMsg">
      ⚠️ {{ errorMsg }}
    </div>

    <div class="form-body">
      <!-- ส่วนที่ 1: แผงเลือกพัสดุและระบุจำนวน -->
      <div class="item-selector-card card">
        <div class="card-header">
          <h2>1. ค้นหาและเลือกรายการพัสดุ</h2>
        </div>
        <div class="card-body">
          <div class="form-group">
            <label for="item-select">เลือกวัสดุอุปกรณ์</label>
            <select 
              id="item-select" 
              v-model="selectedItemId" 
              class="form-control"
              :disabled="isSubmitting"
            >
              <option value="">-- เลือกรายการพัสดุ --</option>
              <optgroup label="หมวดหมู่พัสดุอุปกรณ์">
                <option 
                  v-for="item in inventoryStore.items" 
                  :key="item.id" 
                  :value="item.id"
                  :disabled="item.stockQuantity <= 0"
                >
                  {{ item.name }} (คงเหลือ: {{ item.stockQuantity }} {{ item.unit }})
                </option>
              </optgroup>
            </select>
          </div>

          <!-- แสดงรายละเอียดสินค้าและสถิติแบบ Real-time เมื่อเลือก -->
          <div class="item-detail-preview" v-if="selectedItemDetail">
            <div class="preview-row">
              <span class="preview-label">หมวดหมู่:</span>
              <span class="preview-val">{{ formatCategoryName(selectedItemDetail.category) }}</span>
            </div>
            <div class="preview-row">
              <span class="preview-label">รายละเอียด:</span>
              <span class="preview-val">{{ selectedItemDetail.description || '-' }}</span>
            </div>
            <div class="preview-row">
              <span class="preview-label">คงเหลือจริงในคลัง:</span>
              <span class="preview-val stock-indicator" :class="{ 'low': selectedItemDetail.stockQuantity <= selectedItemDetail.reorderLevel }">
                {{ selectedItemDetail.stockQuantity }} {{ selectedItemDetail.unit }}
                <small v-if="selectedItemDetail.stockQuantity <= selectedItemDetail.reorderLevel" class="badge-warning">ใกล้หมด!</small>
              </span>
            </div>
            <div class="preview-row">
              <span class="preview-label">ราคาต่อหน่วยประมาณ:</span>
              <span class="preview-val font-semibold">{{ selectedItemDetail.unitPrice.toLocaleString('th-TH') }} บาท / {{ selectedItemDetail.unit }}</span>
            </div>
          </div>

          <div class="form-group mt-3">
            <label for="quantity">จำนวนที่ต้องการเบิก</label>
            <div class="quantity-input-group">
              <button 
                type="button" 
                class="qty-btn" 
                @click="requestQty > 1 ? requestQty-- : null"
                :disabled="!selectedItemDetail"
              >-</button>
              <input 
                type="number" 
                id="quantity" 
                v-model.number="requestQty" 
                min="1" 
                class="form-control qty-field"
                :disabled="!selectedItemDetail || isSubmitting"
              />
              <button 
                type="button" 
                class="qty-btn" 
                @click="requestQty++"
                :disabled="!selectedItemDetail"
              >+</button>
              <span class="qty-unit" v-if="selectedItemDetail">{{ selectedItemDetail.unit }}</span>
            </div>
          </div>

          <button 
            type="button" 
            @click="handleAddToCart" 
            class="btn btn-success btn-block mt-4"
            :disabled="!selectedItemId || isSubmitting"
          >
            ➕ เพิ่มรายการลงใบเบิก
          </button>
        </div>
      </div>

      <!-- ส่วนที่ 2: รายการของที่จะเบิกทั้งหมด (Cart) -->
      <div class="cart-card card">
        <div class="card-header">
          <h2>2. รายการคำขอเบิกปัจจุบัน</h2>
          <span class="cart-count">{{ cart.length }} รายการ</span>
        </div>
        <div class="card-body">
          <div class="table-responsive" v-if="cart.length > 0">
            <table class="table">
              <thead>
                <tr>
                  <th>รายการพัสดุ</th>
                  <th class="text-right">จำนวนเบิก</th>
                  <th class="text-right">ราคาหน่วย</th>
                  <th class="text-right">ราคารวม</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="(cartItem, idx) in cart" :key="cartItem.item.id">
                  <td>
                    <div class="cart-item-name">{{ cartItem.item.name }}</div>
                    <small class="text-muted">{{ formatCategoryName(cartItem.item.category) }}</small>
                  </td>
                  <td class="text-right font-semibold">{{ cartItem.quantity }} {{ cartItem.item.unit }}</td>
                  <td class="text-right">{{ cartItem.item.unitPrice.toLocaleString('th-TH') }} บ.</td>
                  <td class="text-right font-bold text-success">{{ (cartItem.item.unitPrice * cartItem.quantity).toLocaleString('th-TH') }} บ.</td>
                  <td class="text-center">
                    <button 
                      type="button" 
                      @click="handleRemoveFromCart(idx)" 
                      class="btn-delete"
                      title="ลบรายการ"
                      :disabled="isSubmitting"
                    >
                      ❌
                    </button>
                  </td>
                </tr>
                <tr class="summary-row">
                  <td colspan="3" class="text-right font-bold">ประมาณการยอดรวมเบิก:</td>
                  <td class="text-right font-extrabold text-primary">{{ totalCartPrice.toLocaleString('th-TH') }} บ.</td>
                  <td></td>
                </tr>
              </tbody>
            </table>
          </div>
          <div class="empty-cart-state" v-else>
            <div class="cart-icon">🛒</div>
            <p>ยังไม่มีรายการสินค้าที่เพิ่มเข้ามา กรุณาเลือกรายการสินค้าทางซ้ายมือ</p>
          </div>

          <!-- แบบฟอร์มกรอกเหตุผลเบิกพัสดุ -->
          <div class="form-group mt-4" v-if="cart.length > 0">
            <label for="remarks">หมายเหตุ / เหตุผลความจำเป็นในการเบิกใช้งาน</label>
            <textarea 
              id="remarks" 
              v-model="remarks" 
              rows="3" 
              placeholder="ตัวอย่าง: เบิกเพื่อใช้ในไลน์ผลิต A กะกลางคืน หรือ เบิกหมวกทดแทนใบเก่าที่ชำรุด" 
              class="form-control"
              :disabled="isSubmitting"
            ></textarea>
          </div>

          <div class="form-actions mt-4" v-if="cart.length > 0">
            <button 
              type="button" 
              @click="cart = []" 
              class="btn btn-outline"
              :disabled="isSubmitting"
            >
              ล้างตะกร้า
            </button>
            
            <button 
              type="button" 
              @click="handleSubmitRequest" 
              class="btn btn-primary"
              :disabled="isSubmitting"
            >
              {{ isSubmitting ? 'กำลังส่งใบเบิก...' : '✓ ส่งคำอนุมัติใบเบิก' }}
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.form-container {
  max-width: 1280px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.form-header {
  margin-bottom: 2rem;
}

.form-header h1 {
  font-size: 1.75rem;
  font-weight: 800;
  color: #1e293b;
  margin: 0;
}

.subtitle {
  color: #64748b;
  margin-top: 0.25rem;
}

.form-body {
  display: grid;
  grid-template-columns: 1fr 1.5fr;
  gap: 1.5rem;
  align-items: start;
}

@media (max-width: 992px) {
  .form-body {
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

.card-body {
  padding: 1.5rem;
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

.item-detail-preview {
  margin-top: 1rem;
  background-color: #f8fafc;
  padding: 1rem;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.preview-row {
  display: flex;
  justify-content: space-between;
  padding: 0.35rem 0;
  font-size: 0.85rem;
}

.preview-label {
  color: #64748b;
  font-weight: 600;
}

.preview-val {
  color: #1e293b;
  font-weight: 700;
  text-align: right;
  max-width: 60%;
}

.stock-indicator {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #059669;
}

.stock-indicator.low {
  color: #d97706;
}

.badge-warning {
  background-color: #fef3c7;
  color: #d97706;
  font-size: 0.75rem;
  padding: 0.1rem 0.35rem;
  border-radius: 4px;
}

/* Quantity input group */
.quantity-input-group {
  display: flex;
  align-items: center;
  max-width: 200px;
}

.qty-btn {
  background-color: #f1f5f9;
  border: 1px solid #cbd5e1;
  font-size: 1.2rem;
  font-weight: bold;
  width: 2.75rem;
  height: 2.75rem;
  cursor: pointer;
  outline: none;
  transition: all 0.1s;
}

.qty-btn:first-child {
  border-top-left-radius: 8px;
  border-bottom-left-radius: 8px;
}

.qty-btn:last-of-type {
  border-top-right-radius: 8px;
  border-bottom-right-radius: 8px;
}

.qty-btn:hover:not(:disabled) {
  background-color: #e2e8f0;
}

.qty-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.qty-field {
  text-align: center;
  border-radius: 0;
  border-left: none;
  border-right: none;
  height: 2.75rem;
  margin: 0;
}

.qty-unit {
  margin-left: 0.75rem;
  font-weight: 700;
  color: #475569;
}

/* Cart Specific */
.cart-count {
  background-color: #e6f4ea;
  color: #0f5132;
  font-size: 0.8rem;
  font-weight: 700;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
}

.cart-item-name {
  font-weight: 700;
  color: #1e293b;
}

.text-right {
  text-align: right;
}

.text-center {
  text-align: center;
}

.font-semibold {
  font-weight: 600;
}

.font-bold {
  font-weight: 700;
}

.font-extrabold {
  font-weight: 800;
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

.btn-delete {
  background: none;
  border: none;
  cursor: pointer;
  padding: 0.25rem;
  font-size: 1rem;
  border-radius: 4px;
}

.btn-delete:hover:not(:disabled) {
  background-color: #fee2e2;
}

.btn-delete:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.summary-row td {
  border-top: 2px solid #cbd5e1;
  background-color: #f8fafc;
  padding: 1.25rem 1rem;
}

.empty-cart-state {
  text-align: center;
  padding: 4rem 2rem;
  color: #94a3b8;
}

.cart-icon {
  font-size: 3.5rem;
  margin-bottom: 1rem;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
}

.btn {
  font-weight: 700;
  padding: 0.75rem 1.5rem;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.95rem;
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

.btn-success {
  background-color: #10b981;
  color: white;
}

.btn-success:hover:not(:disabled) {
  background-color: #059669;
}

.btn-outline {
  background-color: transparent;
  color: #64748b;
  border: 1px solid #cbd5e1;
}

.btn-outline:hover:not(:disabled) {
  background-color: #f1f5f9;
}

.btn-block {
  width: 100%;
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.alert {
  padding: 1rem;
  border-radius: 8px;
  font-size: 0.95rem;
  margin-bottom: 1.5rem;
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
