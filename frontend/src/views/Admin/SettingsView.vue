<template>
  <div class="max-w-3xl mx-auto space-y-6">
    <h1 class="text-2xl font-black text-gray-800 border-b border-gray-200 pb-4">تنظیمات اصلی سامانه</h1>
    
    <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100">
      <form class="space-y-6">
        
        <div class="space-y-4">
          <h3 class="font-bold text-primary flex items-center gap-2">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
            تنظیمات محرومیت و ظرفیت
          </h3>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-6 p-4 bg-gray-50 rounded-xl border border-gray-100">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">مدت زمان محرومیت برندگان (روز)</label>
              <input type="number" value="270" class="w-full px-4 py-2 rounded-xl border border-gray-300 focus:ring-2 focus:ring-primary focus:border-primary bg-white">
              <p class="text-xs text-gray-500 mt-1">پس از این مدت، کدملی مجددا مجاز به ثبت‌نام می‌شود.</p>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">حداکثر تعداد همراهان مجاز</label>
              <input type="number" value="2" class="w-full px-4 py-2 rounded-xl border border-gray-300 focus:ring-2 focus:ring-primary focus:border-primary bg-white">
            </div>
          </div>
        </div>

        <div class="space-y-4 pt-4 border-t border-gray-100">
          <h3 class="font-bold text-primary flex items-center gap-2">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z"></path></svg>
            متن و قالب پیامک‌ها
          </h3>
          
          <div class="space-y-4 p-4 bg-gray-50 rounded-xl border border-gray-100">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">پیامک اعلام برنده شدن</label>
              <textarea rows="3" class="w-full px-4 py-2 rounded-xl border border-gray-300 focus:ring-2 focus:ring-primary focus:border-primary bg-white text-sm" dir="rtl">زائر گرامی {Name} {Family}، شما در قرعه‌کشی {CampaignTitle} برنده شدید. برای تکمیل ثبت‌نام تا ساعت {Deadline} به سامانه مراجعه کنید.</textarea>
              <p class="text-xs text-blue-600 mt-1 text-left" dir="ltr">Variables: {Name}, {Family}, {CampaignTitle}, {Deadline}</p>
            </div>
            
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">پیامک صدور فیش / ژتون</label>
              <textarea rows="3" class="w-full px-4 py-2 rounded-xl border border-gray-300 focus:ring-2 focus:ring-primary focus:border-primary bg-white text-sm" dir="rtl">ثبت‌نام شما نهایی شد. کد پیگیری ژتون: {TrackingCode}. تاریخ توزیع: {DeliveryDate}</textarea>
            </div>
          </div>
        </div>

        <div class="flex justify-end pt-4">
          <button type="button" class="bg-primary hover:bg-secondary text-white px-8 py-3 rounded-xl shadow-lg font-bold transition-all">
            ذخیره تنظیمات
          </button>
        </div>
      </form>
    </div>
  </div>
</template>
