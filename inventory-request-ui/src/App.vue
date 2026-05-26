<script setup lang="ts">
import AppNavbar from './components/AppNavbar.vue';
</script>

<template>
  <div class="app-layout">
    <AppNavbar />
    <main class="app-content">
      <router-view />
    </main>
  </div>
</template>

<style>
/* สไตล์ภาพรวมที่ใช้ร่วมกันในระบบ */
.app-layout {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background-color: #f8fafc;
}

.app-content {
  flex: 1;
  width: 100%;
  box-sizing: border-box;
}
</style>
