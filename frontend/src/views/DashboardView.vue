<template>
  <div class="space-y-6 mt-4 pb-10">
    <!-- بخش خوش‌آمدگویی و وضعیت محرومیت -->
    <div class="glass-card bg-gradient-to-br from-primary to-secondary text-white border-0 shadow-lg p-6 relative overflow-hidden">
      <!-- پس‌زمینه تزئینی -->
      <div class="absolute -left-10 -top-10 w-32 h-32 bg-white opacity-10 rounded-full blur-2xl"></div>
      <div class="absolute -right-5 -bottom-5 w-24 h-24 bg-white opacity-10 rounded-full blur-xl"></div>
      
      <div class="relative z-10">
        <h2 class="text-xl font-bold mb-1">سلام، محمد پارسا!</h2>
        <p class="text-primary-100 text-sm opacity-90 mb-4">به پنل رزرو غذای تبرکی خوش آمدید</p>
        
        <!-- استتوس محرومیت -->
        <div class="bg-white/20 backdrop-blur-md rounded-xl p-3 flex items-start gap-3 border border-white/30">
          <div class="bg-white/30 p-2 rounded-lg">
            <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
          </div>
          <div>
            <h3 class="font-bold text-sm">وضعیت شما: مجاز برای ثبت‌نام</h3>
            <p class="text-xs opacity-80 mt-1">شما در حال حاضر هیچ محرومیت فعالی ندارید.</p>
          </div>
        </div>
      </div>
    </div>

    <!-- لیست کمپین‌ها (قرعه‌کشی‌های فعال) -->
    <div>
      <div class="flex items-center justify-between mb-4 px-1">
        <h3 class="font-bold text-gray-800 text-lg">قرعه‌کشی‌های فعال</h3>
        <span class="bg-primary/10 text-primary text-xs font-bold px-2.5 py-1 rounded-full">۱ مورد</span>
      </div>

      <!-- کارت کمپین -->
      <div class="glass-card p-0 overflow-hidden relative">
        <div class="absolute top-0 right-0 w-1.5 h-full bg-accent"></div>
        <div class="p-5">
          <div class="flex justify-between items-start mb-3">
            <div>
              <span class="inline-block bg-green-100 text-green-700 text-xs px-2 py-0.5 rounded mb-2">ثبت‌نام باز است</span>
              <h4 class="font-bold text-gray-800 text-lg">ناهار تبرکی روز جمعه</h4>
            </div>
            <div class="text-left">
              <span class="block text-xl font-black text-primary">۳۰۰</span>
              <span class="text-xs text-gray-400">ظرفیت (نفر)</span>
            </div>
          </div>
          
          <div class="flex flex-col gap-2 text-sm text-gray-600 mb-5 border-t border-gray-100 pt-3">
            <div class="flex items-center gap-2">
              <svg class="w-4 h-4 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
              <span>تاریخ توزیع: <strong>۱۲ مرداد ۱۴۰۳</strong></span>
            </div>
            <div class="flex items-center gap-2">
              <svg class="w-4 h-4 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
              <span>مهلت ثبت‌نام: <strong>تا امشب ساعت ۲۳:۵۹</strong></span>
            </div>
          </div>

          <button @click="registerForLott" class="btn-accent" :disabled="isRegistering">
            <span v-if="isRegistering">در حال ثبت‌نام...</span>
            <span v-else>شرکت در قرعه‌کشی</span>
          </button>
        </div>
      </div>
    </div>
    
    <!-- تاریخچه من -->
    <div>
      <h3 class="font-bold text-gray-800 text-lg mb-4 px-1">سوابق اخیر</h3>
      <div class="glass-card text-center p-8">
        <svg class="w-12 h-12 text-gray-300 mx-auto mb-3" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2"></path></svg>
        <p class="text-gray-500 text-sm">شما تاکنون در قرعه‌کشی شرکت نکرده‌اید.</p>
      </div>
    </div>

  </div>
</template>

<script setup>
import { ref } from 'vue'

const isRegistering = ref(false)

const registerForLott = () => {
  isRegistering.value = true
  setTimeout(() => {
    isRegistering.value = false
    alert('ثبت‌نام شما در قرعه‌کشی با موفقیت انجام شد! نتیجه از طریق پیامک به شما اطلاع داده می‌شود.')
  }, 1000)
}
</script>
