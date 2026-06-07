<template>
  <div class="space-y-6 mt-4 pb-10 animate-[fade-in_0.5s_ease-out]">
    
    <!-- هدر راهنما -->
    <div class="glass-card bg-primary text-white border-0 shadow-lg p-6 relative overflow-hidden">
      <div class="absolute -left-10 -top-10 w-32 h-32 bg-white opacity-10 rounded-full blur-2xl"></div>
      <div class="relative z-10">
        <h2 class="text-xl font-bold mb-2">تبریک! شما برنده شدید 🎉</h2>
        <p class="text-sm opacity-90 leading-relaxed">
          لطفاً برای دریافت ژتون غذای تبرکی، اسامی همراهان خود را وارد نموده و ثبت‌نام را نهایی کنید. 
          عدم تکمیل در زمان مقرر به منزله انصراف است.
        </p>
      </div>
    </div>

    <form @submit.prevent="submitFinalRegistration" class="space-y-6">
      
      <!-- لیست همراهان -->
      <div>
        <div class="flex justify-between items-center mb-4 px-1">
          <h3 class="font-bold text-gray-800">لیست همراهان (حداکثر {{ maxCompanions }} نفر)</h3>
          <span class="text-xs font-bold px-2 py-1 rounded-full bg-gray-200 text-gray-600">
            ثبت شده: {{ companions.length }}
          </span>
        </div>

        <!-- کارت‌های افراد همراه -->
        <div class="space-y-4">
          <transition-group name="list">
            <div 
              v-for="(comp, index) in companions" 
              :key="comp.id" 
              class="glass-card p-5 relative border-l-4 border-l-accent"
            >
              <button 
                type="button" 
                @click="removeCompanion(index)" 
                class="absolute top-4 left-4 text-red-400 hover:text-red-600 bg-red-50 p-1.5 rounded-lg transition-colors"
                title="حذف این نفر"
              >
                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
              </button>
              
              <h4 class="text-sm font-bold text-gray-500 mb-4">همراه شماره {{ index + 1 }}</h4>
              
              <div class="space-y-4">
                <div>
                  <label class="block text-xs font-medium text-gray-700 mb-1">کد ملی</label>
                  <input 
                    v-model="comp.nationalCode" 
                    type="text" 
                    maxlength="10" 
                    placeholder="مثال: 0123456789" 
                    class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary transition-all dir-ltr"
                    required
                  >
                </div>
                <div class="grid grid-cols-2 gap-3">
                  <div>
                    <label class="block text-xs font-medium text-gray-700 mb-1">نام</label>
                    <input v-model="comp.firstName" type="text" class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary" required>
                  </div>
                  <div>
                    <label class="block text-xs font-medium text-gray-700 mb-1">نام خانوادگی</label>
                    <input v-model="comp.lastName" type="text" class="w-full px-3 py-2 rounded-xl border border-gray-200 focus:ring-2 focus:ring-primary focus:border-primary" required>
                  </div>
                </div>
              </div>
            </div>
          </transition-group>
        </div>

        <!-- دکمه افزودن همراه جدید -->
        <button 
          v-if="companions.length < maxCompanions" 
          type="button" 
          @click="addCompanion" 
          class="mt-4 w-full py-4 rounded-xl border-2 border-dashed border-gray-300 text-gray-500 hover:border-primary hover:text-primary hover:bg-primary/5 transition-all flex items-center justify-center gap-2 font-medium"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
          افزودن همراه جدید
        </button>
      </div>

      <!-- پیغام خطا در صورت وجود -->
      <div v-if="errorMessage" class="bg-red-50 text-red-600 p-4 rounded-xl text-sm border border-red-100 flex items-start gap-3">
        <svg class="w-5 h-5 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
        <span>{{ errorMessage }}</span>
      </div>

      <button type="submit" class="btn-primary shadow-primary/30" :disabled="isSubmitting">
        <span v-if="isSubmitting" class="flex items-center gap-2">
          <svg class="animate-spin h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path></svg>
          در حال بررسی و ثبت...
        </span>
        <span v-else>نهایی‌سازی ثبت‌نام و دریافت فیش</span>
      </button>

    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const maxCompanions = ref(2) // این را در پروژه واقعی از API (یا Store) می‌گیریم
const isSubmitting = ref(false)
const errorMessage = ref('')

// آرایه همراهان
const companions = ref([])

const addCompanion = () => {
  if (companions.value.length < maxCompanions.value) {
    companions.value.push({
      id: Date.now(), // یک شناسه موقت برای انیمیشن‌های لیست Vue
      nationalCode: '',
      firstName: '',
      lastName: ''
    })
  }
}

const removeCompanion = (index) => {
  companions.value.splice(index, 1)
}

const submitFinalRegistration = async () => {
  isSubmitting.value = true
  errorMessage.value = ''

  // یک اعتبارسنجی ساده سمت کلاینت برای کدملی ۱۰ رقمی
  for (let c of companions.value) {
    if (c.nationalCode.length !== 10 || isNaN(c.nationalCode)) {
      errorMessage.value = `کد ملی وارد شده برای ${c.firstName || 'یکی از همراهان'} معتبر نیست.`
      isSubmitting.value = false
      return
    }
  }

  // شبیه‌سازی درخواست به متد CompleteRegistrationAsync در بک‌اند
  setTimeout(() => {
    isSubmitting.value = false
    // در صورت دریافت 200 OK از بک‌اند:
    alert('ثبت‌نام شما نهایی شد! ژتون شما با موفقیت صادر گردید.')
    router.push('/dashboard')
    
    // اگر بک‌اند ارور داد (مثل محروم بودن یک نفر)
    // errorMessage.value = err.response.data.message
  }, 2000)
}
</script>

<style scoped>
.list-enter-active,
.list-leave-active {
  transition: all 0.4s ease;
}
.list-enter-from {
  opacity: 0;
  transform: translateX(30px);
}
.list-leave-to {
  opacity: 0;
  transform: translateX(-30px);
}
</style>
