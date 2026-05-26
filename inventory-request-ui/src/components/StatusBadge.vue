<script setup lang="ts">
import { computed } from 'vue';
import type { RequestStatus } from '../types';

const props = defineProps<{
  status: RequestStatus;
}>();

const label = computed(() => {
  switch (props.status) {
    case 'PendingApproval':
      return 'รออนุมัติ';
    case 'Approved':
      return 'อนุมัติแล้ว (รอจ่ายของ)';
    case 'Rejected':
      return 'ปฏิเสธ';
    case 'Dispatched':
      return 'จ่ายของแล้ว';
    default:
      return props.status;
  }
});

const statusClass = computed(() => {
  switch (props.status) {
    case 'PendingApproval':
      return 'status-pending';
    case 'Approved':
      return 'status-approved';
    case 'Rejected':
      return 'status-rejected';
    case 'Dispatched':
      return 'status-dispatched';
    default:
      return '';
  }
});
</script>

<template>
  <span :class="['status-badge', statusClass]">
    {{ label }}
  </span>
</template>

<style scoped>
.status-badge {
  display: inline-flex;
  align-items: center;
  padding: 0.35rem 0.75rem;
  font-size: 0.85rem;
  font-weight: 600;
  border-radius: 9999px;
  text-transform: capitalize;
}

.status-pending {
  background-color: hsla(38, 100%, 94%, 1);
  color: hsla(38, 100%, 35%, 1);
  border: 1px solid hsla(38, 100%, 80%, 1);
}

.status-approved {
  background-color: hsla(200, 100%, 95%, 1);
  color: hsla(200, 100%, 30%, 1);
  border: 1px solid hsla(200, 100%, 85%, 1);
}

.status-rejected {
  background-color: hsla(0, 100%, 96%, 1);
  color: hsla(0, 100%, 40%, 1);
  border: 1px solid hsla(0, 100%, 85%, 1);
}

.status-dispatched {
  background-color: hsla(140, 70%, 94%, 1);
  color: hsla(140, 75%, 25%, 1);
  border: 1px solid hsla(140, 70%, 80%, 1);
}
</style>
