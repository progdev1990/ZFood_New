<template>
  <div class="space-y-6">
    <div class="flex justify-between items-center border-b border-gray-200 pb-4">
      <h1 class="text-2xl font-black text-gray-800">مدیریت پیامک‌ها و قالب‌ها</h1>
      <button class="bg-primary hover:bg-secondary text-white px-5 py-2.5 rounded-xl shadow-lg flex items-center gap-2 transition-all">
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
        قالب جدید
      </button>
    </div>

    <!-- لیست قالب‌های پیامکی -->
    <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
      
      <!-- قالب 1 -->
      <div class="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden flex flex-col">
        <div class="p-4 border-b border-gray-50 flex justify-between items-center bg-gray-50/50">
          <div class="flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-green-500"></span>
            <h3 class="font-bold text-gray-800">اعلام برنده شدن (قرعه‌کشی)</h3>
          </div>
          <span class="text-xs font-bold text-gray-400 font-mono">WinNotification</span>
        </div>
        <div class="p-4 flex-grow">
          <textarea rows="4" class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary text-sm bg-gray-50 leading-relaxed" dir="rtl">زائر گرامی {Name} {Family}، شما در قرعه‌کشی {CampaignTitle} برنده شدید.
جهت ثبت‌نام نهایی و دریافت فیش غذا تا ساعت {Deadline} به سامانه app.jamkaran.ir مراجعه نمایید.</textarea>
          
          <div class="mt-4 flex flex-wrap gap-2">
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{Name}</span>
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{Family}</span>
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{CampaignTitle}</span>
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{Deadline}</span>
          </div>
        </div>
        <div class="p-4 bg-gray-50 border-t border-gray-100 flex justify-end gap-2">
          <label class="flex items-center gap-2 mr-auto cursor-pointer">
            <input type="checkbox" checked class="w-4 h-4 text-primary rounded border-gray-300 focus:ring-primary">
            <span class="text-sm text-gray-600 font-medium">فعال باشد</span>
          </label>
          <button class="bg-primary hover:bg-secondary text-white px-4 py-2 rounded-lg text-sm shadow transition-all font-medium">ذخیره تغییرات</button>
        </div>
      </div>

      <!-- قالب 2 -->
      <div class="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden flex flex-col">
        <div class="p-4 border-b border-gray-50 flex justify-between items-center bg-gray-50/50">
          <div class="flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-green-500"></span>
            <h3 class="font-bold text-gray-800">تأیید نهایی و دریافت ژتون</h3>
          </div>
          <span class="text-xs font-bold text-gray-400 font-mono">VoucherIssued</span>
        </div>
        <div class="p-4 flex-grow">
          <textarea rows="4" class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary text-sm bg-gray-50 leading-relaxed" dir="rtl">ثبت‌نام شما و همراهانتان نهایی شد.
کد پیگیری ژتون: {TrackingCode}
تاریخ توزیع غذا: {DeliveryDate}</textarea>
          
          <div class="mt-4 flex flex-wrap gap-2">
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{TrackingCode}</span>
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{DeliveryDate}</span>
          </div>
        </div>
        <div class="p-4 bg-gray-50 border-t border-gray-100 flex justify-end gap-2">
          <label class="flex items-center gap-2 mr-auto cursor-pointer">
            <input type="checkbox" checked class="w-4 h-4 text-primary rounded border-gray-300 focus:ring-primary">
            <span class="text-sm text-gray-600 font-medium">فعال باشد</span>
          </label>
          <button class="bg-primary hover:bg-secondary text-white px-4 py-2 rounded-lg text-sm shadow transition-all font-medium">ذخیره تغییرات</button>
        </div>
      </div>

      <!-- قالب 3 -->
      <div class="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden flex flex-col">
        <div class="p-4 border-b border-gray-50 flex justify-between items-center bg-gray-50/50">
          <div class="flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-gray-300"></span>
            <h3 class="font-bold text-gray-800">یادآوری قبل از توزیع</h3>
          </div>
          <span class="text-xs font-bold text-gray-400 font-mono">DeliveryReminder</span>
        </div>
        <div class="p-4 flex-grow">
          <textarea rows="4" class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary text-sm bg-gray-50 leading-relaxed" dir="rtl">زائر گرامی، یادآوری می‌گردد موعد دریافت غذای تبرکی شما فردا مورخ {DeliveryDate} می‌باشد.
لطفا کارت ملی خود را به همراه داشته باشید.</textarea>
          
          <div class="mt-4 flex flex-wrap gap-2">
            <span class="bg-blue-50 text-blue-600 text-xs px-2 py-1 rounded border border-blue-100 cursor-pointer hover:bg-blue-100">{DeliveryDate}</span>
          </div>
        </div>
        <div class="p-4 bg-gray-50 border-t border-gray-100 flex justify-end gap-2">
          <label class="flex items-center gap-2 mr-auto cursor-pointer">
            <input type="checkbox" class="w-4 h-4 text-primary rounded border-gray-300 focus:ring-primary">
            <span class="text-sm text-gray-600 font-medium">فعال باشد</span>
          </label>
          <button class="bg-primary hover:bg-secondary text-white px-4 py-2 rounded-lg text-sm shadow transition-all font-medium">ذخیره تغییرات</button>
        </div>
      </div>

    </div>
  </div>
</template>
