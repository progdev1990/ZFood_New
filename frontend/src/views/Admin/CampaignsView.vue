<template>
  <div class="space-y-6">
    <div class="flex justify-between items-center border-b border-gray-200 pb-4">
      <h1 class="text-2xl font-black text-gray-800">مدیریت قرعه‌کشی‌ها</h1>
      <button @click="showCreateModal = true" class="bg-primary hover:bg-secondary text-white px-5 py-2.5 rounded-xl shadow-lg flex items-center gap-2 transition-all">
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
        ایجاد دوره جدید
      </button>
    </div>

    <!-- لیست کمپین‌ها -->
    <div class="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden">
      <table class="w-full text-right text-sm text-gray-600">
        <thead class="bg-gray-50 border-b border-gray-100 text-gray-700 font-bold">
          <tr>
            <th class="p-4">عنوان قرعه‌کشی</th>
            <th class="p-4">زمان ثبت‌نام</th>
            <th class="p-4 text-center">ظرفیت</th>
            <th class="p-4 text-center">وضعیت</th>
            <th class="p-4 text-center">عملیات سیستم</th>
            <th class="p-4 text-center">گزارشات</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-50">
          
          <tr class="hover:bg-gray-50 transition-colors">
            <td class="p-4">
              <div class="font-bold text-gray-800 text-base">ناهار روز جمعه</div>
              <div class="text-xs text-gray-400 mt-1">توزیع: ۱۲ مرداد ۱۴۰۳</div>
            </td>
            <td class="p-4">تا فردا 23:59</td>
            <td class="p-4 text-center">
              <span class="font-bold text-gray-700">300</span> نفر
              <span class="block text-[10px] bg-blue-50 text-blue-600 px-1 py-0.5 rounded mt-1 mx-auto w-max">اتوماتیک</span>
            </td>
            <td class="p-4 text-center">
              <span class="bg-green-100 text-green-700 px-3 py-1 rounded-full text-xs font-medium inline-flex items-center gap-1.5">
                <span class="w-2 h-2 rounded-full bg-green-500 animate-pulse"></span>
                در حال ثبت‌نام
              </span>
            </td>
            <td class="p-4 text-center">
              <button disabled class="bg-gray-100 text-gray-400 px-3 py-1.5 rounded-lg text-xs font-bold w-full" title="قرعه‌کشی به صورت اتوماتیک در زمان مقرر انجام خواهد شد">
                انجام قرعه‌کشی
              </button>
            </td>
            <td class="p-4 text-center">
              <router-link to="/admin/campaigns/1" class="bg-indigo-50 text-indigo-600 hover:bg-indigo-100 px-3 py-1.5 rounded-lg text-xs font-bold inline-flex items-center gap-1 transition-colors w-full justify-center">
                لیست افراد و آمار
              </router-link>
            </td>
          </tr>

          <tr class="hover:bg-gray-50 transition-colors">
            <td class="p-4">
              <div class="font-bold text-gray-800 text-base">شام عید غدیر</div>
              <div class="text-xs text-gray-400 mt-1">توزیع: ۵ تیر ۱۴۰۳</div>
            </td>
            <td class="p-4">پایان یافته</td>
            <td class="p-4 text-center">
              <span class="font-bold text-gray-700">1500</span> نفر
              <span class="block text-[10px] bg-gray-100 text-gray-500 px-1 py-0.5 rounded mt-1 mx-auto w-max">دستی</span>
            </td>
            <td class="p-4 text-center">
              <span class="bg-orange-100 text-orange-700 px-3 py-1 rounded-full text-xs font-medium inline-flex items-center gap-1.5">
                آماده قرعه‌کشی
              </span>
            </td>
            <td class="p-4 text-center">
              <!-- دکمه‌ای که پاپ‌آپ شرط‌ساز را باز می‌کند -->
              <button @click="openDrawSettingsModal(2, 'شام عید غدیر', 1500)" class="bg-accent hover:bg-yellow-600 text-white px-3 py-1.5 rounded-lg text-xs font-bold shadow-md transition-all w-full flex justify-center items-center gap-1">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19.428 15.428a2 2 0 00-1.022-.547l-2.387-.477a6 6 0 00-3.86.517l-.318.158a6 6 0 01-3.86.517L6.05 15.21a2 2 0 00-1.806.547M8 4h8l-1 1v5.172a2 2 0 00.586 1.414l5 5c1.26 1.26.367 3.414-1.415 3.414H4.828c-1.782 0-2.674-2.154-1.414-3.414l5-5A2 2 0 009 10.172V5L8 4z"></path></svg>
                انجام قرعه‌کشی
              </button>
            </td>
            <td class="p-4 text-center">
              <router-link to="/admin/campaigns/2" class="bg-indigo-50 text-indigo-600 hover:bg-indigo-100 px-3 py-1.5 rounded-lg text-xs font-bold inline-flex items-center gap-1 transition-colors w-full justify-center">
                لیست افراد و آمار
              </router-link>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- مُدال تنظیمات و شرط‌ساز قرعه‌کشی داینامیک -->
    <div v-if="showDrawSettingsModal" class="fixed inset-0 bg-gray-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-5xl overflow-hidden animate-[fade-in_0.2s_ease-out] flex flex-col max-h-[90vh]">
        
        <!-- Header -->
        <div class="px-6 py-4 border-b border-gray-100 flex justify-between items-center bg-gray-50 shrink-0">
          <div>
            <h3 class="font-bold text-lg text-gray-800 flex items-center gap-2">
              <svg class="w-5 h-5 text-accent" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19.428 15.428a2 2 0 00-1.022-.547l-2.387-.477a6 6 0 00-3.86.517l-.318.158a6 6 0 01-3.86.517L6.05 15.21a2 2 0 00-1.806.547M8 4h8l-1 1v5.172a2 2 0 00.586 1.414l5 5c1.26 1.26.367 3.414-1.415 3.414H4.828c-1.782 0-2.674-2.154-1.414-3.414l5-5A2 2 0 009 10.172V5L8 4z"></path></svg>
              تنظیمات قرعه‌کشی: {{ drawSettings.campaignName }}
            </h3>
          </div>
          <button @click="showDrawSettingsModal = false" class="text-gray-400 hover:text-red-500 transition-colors">
            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <!-- Body -->
        <div class="p-6 overflow-y-auto flex-grow bg-gray-50/30 space-y-6">
          
          <!-- تنظیمات کلی این قرعه‌کشی -->
          <div class="bg-white p-5 rounded-xl border border-gray-200 shadow-sm flex flex-col md:flex-row items-center gap-4 justify-between">
            <div class="flex items-center gap-3 w-full md:w-auto">
              <div class="bg-blue-50 text-blue-600 p-2 rounded-lg">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path></svg>
              </div>
              <div>
                <h4 class="font-bold text-gray-800 text-sm">تعداد نفرات انتخابی (رندوم)</h4>
                <p class="text-xs text-gray-500">مشخص کنید چند نفر از بین این شروط برنده شوند.</p>
              </div>
            </div>
            <div class="w-full md:w-64">
              <div class="relative">
                <input v-model="drawSettings.count" type="number" class="w-full pl-12 pr-4 py-3 rounded-lg border-2 border-primary focus:ring-4 focus:ring-primary/20 bg-white font-black text-xl text-center shadow-inner">
                <span class="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400 font-bold">نفر</span>
              </div>
            </div>
          </div>

          <!-- شروط ساز داینامیک -->
          <div>
            <div class="flex justify-between items-center mb-4">
              <h4 class="font-bold text-gray-700 text-sm flex items-center gap-2">
                <svg class="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z"></path></svg>
                شروط فیلتر پیشرفته
              </h4>
              <button @click="addCondition" type="button" class="bg-indigo-50 text-indigo-600 hover:bg-indigo-100 border border-indigo-200 px-4 py-2 rounded-lg text-sm font-bold inline-flex items-center gap-2 transition-colors shadow-sm">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                افزودن شرط جدید
              </button>
            </div>

            <div class="space-y-3">
              <div v-if="conditions.length === 0" class="text-center py-8 bg-white rounded-xl border border-dashed border-gray-300">
                <p class="text-gray-500 font-medium">هیچ شرطی تعریف نشده است. سیستم به صورت رندوم از بین <span class="text-primary font-bold">کل ثبت‌نام‌کنندگان</span> انتخاب خواهد کرد.</p>
              </div>

              <transition-group name="list">
                <div v-for="(cond, index) in conditions" :key="cond.id" class="flex flex-col md:flex-row items-center gap-3 bg-white p-3 rounded-xl border border-gray-200 shadow-sm relative">
                  
                  <!-- عملگر منطقی (فقط برای سطرهای دوم به بعد) -->
                  <div class="w-full md:w-auto" v-if="index > 0">
                    <select v-model="cond.logic" class="bg-indigo-50 text-indigo-700 font-bold border-none text-sm rounded-lg px-3 py-2.5 focus:ring-2 focus:ring-indigo-500 cursor-pointer text-center">
                      <option value="AND">وَ (AND)</option>
                      <option value="OR">یا (OR)</option>
                    </select>
                  </div>
                  <div class="hidden md:block w-16 text-center text-gray-400 font-bold text-xs" v-else>
                    شروع:
                  </div>

                  <div class="w-full md:w-1/4 flex-grow">
                    <select v-model="cond.field" class="w-full px-3 py-2.5 rounded-lg border border-gray-200 text-sm font-medium focus:border-primary focus:ring-1 focus:ring-primary bg-gray-50">
                      <option value="province">استان</option>
                      <option value="city">شهر</option>
                      <option value="birthYear">سال تولد</option>
                      <option value="nationalCode">کد ملی</option>
                    </select>
                  </div>

                  <div class="w-full md:w-1/4">
                    <select v-model="cond.operator" class="w-full px-3 py-2.5 rounded-lg border border-gray-200 text-sm font-medium focus:border-primary focus:ring-1 focus:ring-primary bg-gray-50">
                      <option value="equals">برابر است با (=)</option>
                      <option value="notEquals">برابر نیست با (≠)</option>
                      <option value="contains">شامل می‌شود</option>
                      <option value="greaterThan">بزرگتر از (>)</option>
                      <option value="lessThan">کوچکتر از (<)</option>
                    </select>
                  </div>

                  <div class="w-full md:w-1/3 flex-grow">
                    <input v-model="cond.value" type="text" placeholder="مقدار شرط..." class="w-full px-3 py-2.5 rounded-lg border border-gray-200 text-sm focus:border-primary focus:ring-1 focus:ring-primary font-medium">
                  </div>

                  <div class="w-full md:w-auto flex justify-center">
                    <button @click="removeCondition(index)" type="button" class="text-red-400 hover:text-red-600 bg-red-50 hover:bg-red-100 p-2.5 rounded-lg transition-colors" title="حذف شرط">
                      <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                    </button>
                  </div>
                </div>
              </transition-group>
            </div>
          </div>
        </div>

        <!-- Footer -->
        <div class="p-6 border-t border-gray-200 bg-gray-50 flex flex-col sm:flex-row justify-between items-center gap-4 shrink-0">
          <p class="text-xs text-gray-500 font-medium">پس از تایید، سیستم دقیقاً <strong class="text-gray-800">{{ drawSettings.count }} نفر</strong> را با شروط بالا انتخاب و پیامک ارسال می‌کند.</p>
          <div class="flex gap-3 w-full sm:w-auto">
            <button type="button" @click="showDrawSettingsModal = false" class="px-5 py-2.5 text-gray-600 font-medium hover:bg-gray-200 rounded-xl transition-colors text-sm w-full sm:w-auto">انصراف</button>
            <button @click="executeDraw" type="button" class="bg-accent hover:bg-yellow-600 text-white px-8 py-2.5 rounded-xl shadow-lg font-bold transition-all flex justify-center items-center gap-2 w-full sm:w-auto">
              اجرای قرعه‌کشی
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- مُدال ایجاد کمپین -->
    <!-- (مخفی شده برای اختصار - در فایل اصلی قرار دارد) -->

  </div>
</template>

<script setup>
import { ref } from 'vue'

const showCreateModal = ref(false)

// متغیرهای مُدال شرط‌ساز قرعه‌کشی
const showDrawSettingsModal = ref(false)
const drawSettings = ref({
  campaignId: null,
  campaignName: '',
  count: 0
})
const conditions = ref([])

const openDrawSettingsModal = (campaignId, campaignName, defaultCount) => {
  drawSettings.value.campaignId = campaignId
  drawSettings.value.campaignName = campaignName
  drawSettings.value.count = defaultCount // لود ظرفیت پیش‌فرض
  conditions.value = [] 
  showDrawSettingsModal.value = true
}

const addCondition = () => {
  conditions.value.push({
    id: Date.now(),
    logic: 'AND', // پیش‌فرض برای اتصال به شرط قبلی
    field: 'province',
    operator: 'equals',
    value: ''
  })
}

const removeCondition = (index) => {
  conditions.value.splice(index, 1)
}

const executeDraw = () => {
  const payload = {
    campaignId: drawSettings.value.campaignId,
    winnersCount: drawSettings.value.count,
    conditions: conditions.value
  }
  
  console.log("Sending Draw Execution to API:", payload)
  
  alert(`قرعه‌کشی با موفقیت برای ${drawSettings.value.count} نفر اعمال شد.\nشروط در کنسول مرورگر قابل مشاهده است.`)
  showDrawSettingsModal.value = false
}
</script>

<style scoped>
.list-enter-active,
.list-leave-active {
  transition: all 0.3s ease;
}
.list-enter-from {
  opacity: 0;
  transform: translateY(10px) scale(0.98);
}
.list-leave-to {
  opacity: 0;
  transform: translateY(-10px) scale(0.98);
}
</style>
