<template>
  <div class="space-y-6">
    <div class="flex justify-between items-center border-b border-gray-200 pb-4">
      <h1 class="text-2xl font-black text-gray-800">گزارشات کلان سامانه</h1>
      <button class="bg-white border border-gray-200 text-gray-700 hover:bg-gray-50 px-5 py-2.5 rounded-xl shadow-sm flex items-center gap-2 transition-all font-medium">
        <svg class="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
        خروجی کل دیتابیس (Excel)
      </button>
    </div>

    <!-- فیلترهای گزارش کلی -->
    <div class="bg-white rounded-2xl shadow-sm border border-gray-100 p-5 flex flex-wrap md:flex-nowrap gap-4 items-end">
      
      <div class="w-full md:w-1/3">
        <label class="block text-sm font-medium text-gray-700 mb-1">از تاریخ (توزیع)</label>
        <date-picker placeholder="از تاریخ" format="jYYYY/jMM/jDD" custom-input=".custom-dp-start" />
        <input type="text" placeholder="انتخاب کنید" class="custom-dp-start w-full px-4 py-2.5 rounded-xl border border-gray-300 cursor-pointer text-center dir-ltr" readonly>
      </div>
      
      <div class="w-full md:w-1/3">
        <label class="block text-sm font-medium text-gray-700 mb-1">تا تاریخ (توزیع)</label>
        <date-picker placeholder="تا تاریخ" format="jYYYY/jMM/jDD" custom-input=".custom-dp-end" />
        <input type="text" placeholder="انتخاب کنید" class="custom-dp-end w-full px-4 py-2.5 rounded-xl border border-gray-300 cursor-pointer text-center dir-ltr" readonly>
      </div>

      <div class="w-full md:w-1/3">
        <button class="w-full bg-gray-900 hover:bg-gray-800 text-white px-5 py-2.5 rounded-xl shadow-lg transition-all font-medium">
          تهیه گزارش آماری
        </button>
      </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <!-- آمار کلان سیستم -->
      <div class="bg-white rounded-2xl shadow-sm border border-gray-100 p-6 flex flex-col justify-between">
        <h3 class="font-bold text-gray-800 mb-6">آمار تجمیعی (کل سیستم)</h3>
        <div class="space-y-4">
          <div class="flex justify-between items-center p-3 bg-gray-50 rounded-lg">
            <span class="text-sm font-medium text-gray-600">کل سرپرست‌های ثبت‌نام شده</span>
            <span class="font-bold text-lg text-gray-800">4,520 نفر</span>
          </div>
          <div class="flex justify-between items-center p-3 bg-gray-50 rounded-lg">
            <span class="text-sm font-medium text-gray-600">کل همراهان ثبت شده</span>
            <span class="font-bold text-lg text-gray-800">7,100 نفر</span>
          </div>
          <div class="flex justify-between items-center p-3 bg-green-50 rounded-lg border border-green-100">
            <span class="text-sm font-bold text-green-700">کل غذاهای دریافت شده (موفق)</span>
            <span class="font-black text-xl text-green-700">9,850 پرس</span>
          </div>
          <div class="flex justify-between items-center p-3 bg-red-50 rounded-lg border border-red-100">
            <span class="text-sm font-bold text-red-600">کل غایبین (عدم دریافت)</span>
            <span class="font-black text-lg text-red-600">1,770 پرس</span>
          </div>
        </div>
      </div>

      <!-- نمودار استانی کلان -->
      <div class="bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
        <h3 class="font-bold text-gray-800 mb-6">آمار استانی (کل سیستم)</h3>
        <div class="space-y-4">
          <div>
            <div class="flex justify-between text-sm mb-1"><span class="font-medium text-gray-700">قم</span><span class="text-gray-500">40%</span></div>
            <div class="w-full bg-gray-100 rounded-full h-2"><div class="bg-primary h-2 rounded-full" style="width: 40%"></div></div>
          </div>
          <div>
            <div class="flex justify-between text-sm mb-1"><span class="font-medium text-gray-700">تهران</span><span class="text-gray-500">25%</span></div>
            <div class="w-full bg-gray-100 rounded-full h-2"><div class="bg-secondary h-2 rounded-full" style="width: 25%"></div></div>
          </div>
          <div>
            <div class="flex justify-between text-sm mb-1"><span class="font-medium text-gray-700">اصفهان</span><span class="text-gray-500">12%</span></div>
            <div class="w-full bg-gray-100 rounded-full h-2"><div class="bg-accent h-2 rounded-full" style="width: 12%"></div></div>
          </div>
          <div>
            <div class="flex justify-between text-sm mb-1"><span class="font-medium text-gray-700">مرکزی</span><span class="text-gray-500">8%</span></div>
            <div class="w-full bg-gray-100 rounded-full h-2"><div class="bg-blue-400 h-2 rounded-full" style="width: 8%"></div></div>
          </div>
          <div>
            <div class="flex justify-between text-sm mb-1"><span class="font-medium text-gray-700">سایر استان‌ها</span><span class="text-gray-500">15%</span></div>
            <div class="w-full bg-gray-100 rounded-full h-2"><div class="bg-gray-400 h-2 rounded-full" style="width: 15%"></div></div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import DatePicker from 'vue3-persian-datetime-picker'
</script>

<style scoped>
.dir-ltr { direction: ltr; }
</style>
