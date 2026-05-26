<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '../stores/auth';

const authStore = useAuthStore();
const router = useRouter();

const username = ref('');
const password = ref('password123'); // รหัสผ่านดีฟอลต์สำหรับรันเดโม
const isLoading = ref(false);
const errorMsg = ref('');

const handleLogin = async () => {
  if (!username.value) {
    errorMsg.value = 'กรุณากรอกชื่อผู้ใช้งาน';
    return;
  }

  isLoading.value = true;
  errorMsg.value = '';
  try {
    await authStore.login(username.value);
    router.push('/');
  } catch (err: any) {
    errorMsg.value = err.response?.data?.message || 'การล็อกอินล้มเหลว กรุณาตรวจสอบชื่อผู้ใช้งาน';
  } finally {
    isLoading.value = false;
  }
};

// ฟังก์ชั่นล็อกอินด่วนสำหรับการเดโม/พรีเซนต์
const handleQuickLogin = async (demoUsername: string) => {
  isLoading.value = true;
  errorMsg.value = '';
  try {
    await authStore.login(demoUsername);
    router.push('/');
  } catch (err: any) {
    errorMsg.value = 'เกิดข้อผิดพลาดในการเชื่อมต่อเซิร์ฟเวอร์';
  } finally {
    isLoading.value = false;
  }
};
</script>

<template>
  <div class="login-wrapper">
    <div class="login-card">
      <div class="login-header">
        <div class="scgp-logo">SCGP</div>
        <h1>ระบบเบิกวัสดุอุปกรณ์สำนักงาน</h1>
        <p>โรงงานผลิตและคลังสินค้า (Factory Inventory Request)</p>
      </div>

      <div class="alert alert-danger" v-if="errorMsg">
        {{ errorMsg }}
      </div>

      <form @submit.prevent="handleLogin" class="login-form">
        <div class="form-group">
          <label for="username">ชื่อผู้ใช้งาน (Username)</label>
          <input 
            type="text" 
            id="username" 
            v-model="username" 
            placeholder="ตัวอย่าง: employee, manager, storekeeper" 
            class="form-control"
            :disabled="isLoading"
          />
        </div>

        <div class="form-group">
          <label for="password">รหัสผ่าน (Password)</label>
          <input 
            type="password" 
            id="password" 
            v-model="password" 
            placeholder="กรอกรหัสผ่าน" 
            class="form-control"
            disabled
          />
          <small class="form-text text-muted">รหัสผ่านถูกล็อกไว้เป็น password123 สำหรับเดโม</small>
        </div>

        <button type="submit" class="btn btn-primary btn-block" :disabled="isLoading">
          {{ isLoading ? 'กำลังเข้าสู่ระบบ...' : 'เข้าสู่ระบบ' }}
        </button>
      </form>

      <!-- ส่วนสำหรับคนสัมภาษณ์ล็อกอินด่วน (ช่วยอำนวยความสะดวกในการนำเสนอ) -->
      <div class="quick-login-section">
        <div class="divider">
          <span>หรือ เลือกสิทธิ์เข้าใช้งานด่วน (Demo Profiles)</span>
        </div>
        <div class="quick-buttons">
          <button 
            @click="handleQuickLogin('employee')" 
            class="btn-quick employee" 
            :disabled="isLoading"
          >
            <div class="quick-role">พนักงานฝ่ายผลิต</div>
            <div class="quick-name">คุณสมชาย (Employee)</div>
          </button>
          
          <button 
            @click="handleQuickLogin('manager')" 
            class="btn-quick manager" 
            :disabled="isLoading"
          >
            <div class="quick-role">หัวหน้างานผู้อนุมัติ</div>
            <div class="quick-name">คุณสมศักดิ์ (Manager)</div>
          </button>
          
          <button 
            @click="handleQuickLogin('storekeeper')" 
            class="btn-quick storekeeper" 
            :disabled="isLoading"
          >
            <div class="quick-role">เจ้าหน้าที่สโตร์คลังสินค้า</div>
            <div class="quick-name">คุณวิชัย (Storekeeper)</div>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-wrapper {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: radial-gradient(circle at 10% 20%, rgba(240, 253, 244, 1) 0%, rgba(220, 252, 231, 0.4) 90%);
  padding: 1.5rem;
}

.login-card {
  background: white;
  padding: 2.5rem;
  border-radius: 16px;
  box-shadow: 0 10px 30px -5px rgba(0, 0, 0, 0.08), 0 1px 3px 0 rgba(0, 0, 0, 0.02);
  width: 100%;
  max-width: 480px;
  border: 1px solid #e2e8f0;
}

.login-header {
  text-align: center;
  margin-bottom: 2rem;
}

.scgp-logo {
  display: inline-block;
  background: linear-gradient(135deg, #0f5132 0%, #198754 100%);
  color: white;
  font-weight: 800;
  padding: 0.5rem 1.25rem;
  border-radius: 8px;
  font-size: 1.5rem;
  margin-bottom: 1rem;
}

.login-header h1 {
  font-size: 1.35rem;
  font-weight: 700;
  color: #1e293b;
  margin-bottom: 0.35rem;
}

.login-header p {
  font-size: 0.9rem;
  color: #64748b;
}

.login-form {
  margin-bottom: 2rem;
}

.form-group {
  margin-bottom: 1.25rem;
}

.form-group label {
  display: block;
  font-weight: 600;
  margin-bottom: 0.4rem;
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

.form-control:disabled {
  background-color: #f8fafc;
  color: #94a3b8;
  cursor: not-allowed;
}

.form-text {
  font-size: 0.75rem;
  margin-top: 0.25rem;
}

.text-muted {
  color: #94a3b8;
}

.btn {
  font-weight: 600;
  padding: 0.75rem 1.5rem;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 0.95rem;
}

.btn-primary {
  background-color: #0f5132;
  color: white;
}

.btn-primary:hover {
  background-color: #157347;
}

.btn-block {
  width: 100%;
}

.alert {
  padding: 0.75rem 1rem;
  border-radius: 8px;
  font-size: 0.9rem;
  margin-bottom: 1.25rem;
}

.alert-danger {
  background-color: #fef2f2;
  color: #b91c1c;
  border: 1px solid #fecaca;
}

.divider {
  display: flex;
  align-items: center;
  text-align: center;
  color: #94a3b8;
  font-size: 0.75rem;
  font-weight: 600;
  margin-bottom: 1.5rem;
  text-transform: uppercase;
}

.divider::before,
.divider::after {
  content: '';
  flex: 1;
  border-bottom: 1px solid #e2e8f0;
}

.divider:not(:empty)::before {
  margin-right: .5em;
}

.divider:not(:empty)::after {
  margin-left: .5em;
}

.quick-buttons {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.btn-quick {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 0.75rem 1rem;
  text-align: left;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  flex-direction: column;
}

.btn-quick:hover {
  border-color: #cbd5e1;
  transform: translateY(-1px);
}

.quick-role {
  font-size: 0.75rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.quick-name {
  font-size: 0.9rem;
  font-weight: 600;
  color: #1e293b;
  margin-top: 0.15rem;
}

.employee .quick-role { color: #2563eb; }
.employee:hover { background-color: #f0f6ff; border-color: #bfdbfe; }

.manager .quick-role { color: #d97706; }
.manager:hover { background-color: #fffbeb; border-color: #fde68a; }

.storekeeper .quick-role { color: #16a34a; }
.storekeeper:hover { background-color: #f0fdf4; border-color: #bbf7d0; }
</style>
