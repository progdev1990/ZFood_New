<template>
  <div class="glass-card mt-8">
    <h2 class="text-xl font-bold text-gray-800 border-b border-gray-100 pb-4 mb-6">تکمیل اطلاعات فردی</h2>
    <p class="text-sm text-gray-600 mb-6 bg-blue-50 text-blue-800 p-3 rounded-lg border border-blue-100">
      زائر گرامی، برای شرکت در قرعه‌کشی وارد کردن کد ملی و نام الزامی است.
    </p>

    <form @submit.prevent="submitProfile" class="space-y-5">
      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">کد ملی</label>
        <input type="text" maxlength="10" placeholder="مثال: 0123456789" class="w-full px-4 py-3 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary transition-all text-left dir-ltr" required>
      </div>

      <div class="grid grid-cols-2 gap-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">نام</label>
          <input type="text" class="w-full px-4 py-3 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary transition-all" required>
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">نام خانوادگی</label>
          <input type="text" class="w-full px-4 py-3 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary transition-all" required>
        </div>
      </div>

      <div>
        <label class="block text-sm font-medium text-gray-700 mb-1">استان</label>
        <select class="w-full px-4 py-3 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary bg-white transition-all">
          <option value="" disabled selected>انتخاب کنید</option>
          <option value="qom">قم</option>
          <option value="tehran">تهران</option>
          <option value="other">سایر استان‌ها...</option>
        </select>
      </div>

      <button type="submit" class="btn-primary mt-6">
        ثبت اطلاعات و ورود به داشبورد
      </button>
    </form>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
const router = useRouter()

const submitProfile = () => {
  // ارسال اطلاعات به API
  router.push('/dashboard')
}
</script>
