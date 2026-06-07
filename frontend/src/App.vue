<template>
  <div class="min-h-screen bg-gray-50 flex flex-col">
    <!-- Navbar (فقط برای صفحات زائرین نشان داده می‌شود) -->
    <header v-if="!isAdminRoute" class="bg-white shadow-sm border-b border-gray-100 sticky top-0 z-50">
      <div class="max-w-md mx-auto px-4 py-4 flex justify-between items-center">
        <h1 class="text-xl font-bold text-primary">مسجد مقدس جمکران</h1>
        <div class="w-10 h-10 bg-primary/10 rounded-full flex items-center justify-center">
          <svg class="w-6 h-6 text-primary" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"></path></svg>
        </div>
      </div>
    </header>

    <!-- Content Area -->
    <!-- اگر مسیر ادمین باشد تمام عرض (w-full)، در غیر این صورت محدود به عرض موبایل (max-w-md) -->
    <main :class="['flex-grow flex flex-col', !isAdminRoute ? 'items-center p-4' : '']">
      <div :class="['w-full relative', !isAdminRoute ? 'max-w-md mx-auto' : '']">
        <router-view v-slot="{ Component }">
          <transition name="fade" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </div>
    </main>

    <!-- Footer (فقط برای زائرین) -->
    <footer v-if="!isAdminRoute" class="mt-auto py-6 text-center text-sm text-gray-400">
      <p>سامانه مدیریت و رزرو غذای تبرکی</p>
      <p class="mt-1 opacity-70">نسخه جدید (هوشمند)</p>
    </footer>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()

// بررسی اینکه آیا کاربر در مسیرهای پنل مدیریت است یا خیر
const isAdminRoute = computed(() => {
  return route.path.startsWith('/admin')
})
</script>

<style>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease, transform 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
  transform: translateY(10px);
}
</style>
