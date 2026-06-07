<template>
  <div class="space-y-6">
    <h1 class="text-2xl font-black text-gray-800">داشبورد آماری</h1>
    
    <!-- کارت‌های آماری -->
    <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
      <!-- کارت 1 -->
      <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 flex items-start gap-4">
        <div class="w-12 h-12 rounded-xl bg-blue-50 text-blue-500 flex items-center justify-center shrink-0">
          <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path></svg>
        </div>
        <div>
          <p class="text-gray-500 text-sm font-medium">کل کاربران سامانه</p>
          <p class="text-2xl font-black text-gray-800 mt-1">12,450</p>
          <p class="text-xs text-green-500 mt-1 flex items-center gap-1"><svg class="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 10l7-7m0 0l7 7m-7-7v18"></path></svg> 2% رشد این هفته</p>
        </div>
      </div>
      
      <!-- کارت 2 -->
      <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 flex items-start gap-4">
        <div class="w-12 h-12 rounded-xl bg-green-50 text-green-500 flex items-center justify-center shrink-0">
          <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z"></path></svg>
        </div>
        <div>
          <p class="text-gray-500 text-sm font-medium">غذاهای توزیع شده</p>
          <p class="text-2xl font-black text-gray-800 mt-1">8,200</p>
        </div>
      </div>
      
      <!-- کارت 3 -->
      <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 flex items-start gap-4">
        <div class="w-12 h-12 rounded-xl bg-orange-50 text-orange-500 flex items-center justify-center shrink-0">
          <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
        </div>
        <div>
          <p class="text-gray-500 text-sm font-medium">در حال انتظار (ثبت‌نام شده)</p>
          <p class="text-2xl font-black text-gray-800 mt-1">450</p>
          <p class="text-xs text-gray-400 mt-1">برای قرعه‌کشی فردا</p>
        </div>
      </div>
      
      <!-- کارت 4 -->
      <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 flex items-start gap-4">
        <div class="w-12 h-12 rounded-xl bg-purple-50 text-purple-500 flex items-center justify-center shrink-0">
          <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
        </div>
        <div>
          <p class="text-gray-500 text-sm font-medium">کمپین‌های فعال</p>
          <p class="text-2xl font-black text-gray-800 mt-1">1</p>
        </div>
      </div>
    </div>
    
    <!-- نمودار یا لاگ عملیات (ماکت) -->
    <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100">
      <h3 class="font-bold text-gray-800 mb-4 border-b border-gray-50 pb-4">آخرین عملیات سیستم</h3>
      <div class="space-y-4">
        <div class="flex items-center gap-3">
          <div class="w-2 h-2 rounded-full bg-green-500"></div>
          <p class="text-sm text-gray-600"><span class="font-bold">سیستم (Hangfire)</span> پیامک‌های قرعه‌کشی عید غدیر را با موفقیت ارسال کرد. <span class="text-gray-400 text-xs mr-2">دیروز 14:30</span></p>
        </div>
        <div class="flex items-center gap-3">
          <div class="w-2 h-2 rounded-full bg-blue-500"></div>
          <p class="text-sm text-gray-600"><span class="font-bold">ادمین</span> تنظیمات "زمان محرومیت" را به 270 روز تغییر داد. <span class="text-gray-400 text-xs mr-2">دو روز پیش</span></p>
        </div>
      </div>
    </div>
  </div>
</template>
