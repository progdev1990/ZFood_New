<template>
  <div class="glass-card mt-8 animate-[fade-in_0.5s_ease-out]">
    <div class="text-center mb-8">
      <div class="inline-flex items-center justify-center w-20 h-20 bg-primary/10 rounded-full mb-4">
        <svg class="w-10 h-10 text-primary" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z"></path></svg>
      </div>
      <h2 class="text-2xl font-bold text-gray-800">ورود به سامانه قرعه‌کشی</h2>
      <p class="text-gray-500 mt-2 text-sm leading-relaxed">برای شرکت در قرعه‌کشی غذای تبرکی، لطفاً از طریق سامانه یکپارچه جمکران وارد شوید.</p>
    </div>

    <div class="space-y-4">
      <button @click="simulateSSOLogin" class="btn-primary" :disabled="isLoading">
        <span v-if="isLoading" class="flex items-center gap-2">
          <svg class="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path></svg>
          در حال انتقال...
        </span>
        <span v-else>ورود از طریق سامانه جمکران</span>
      </button>

      <!-- صرفا برای تست و نمایش فرآیند -->
      <p class="text-xs text-center text-gray-400 mt-6 border-t border-gray-100 pt-4">
        (در نسخه نهایی کاربر به آدرس app.jamkaran.ir منتقل می‌شود و با توکن برمی‌گردد)
      </p>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const isLoading = ref(false)

const simulateSSOLogin = () => {
  isLoading.value = true
  // شبیه‌سازی خواندن توکن و درخواست به سرور
  setTimeout(() => {
    isLoading.value = false
    // فرض می‌کنیم کاربر جدید است و باید پروفایلش را کامل کند
    // در واقعیت این مسیر از طریق Response سرور (RequiresProfileCompletion) مشخص می‌شود
    router.push('/complete-profile')
  }, 1500)
}
</script>
