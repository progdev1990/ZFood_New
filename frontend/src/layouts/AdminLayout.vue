<template>
  <div class="min-h-screen bg-gray-100 flex flex-col md:flex-row rtl">
    
    <!-- Sidebar -->
    <aside class="bg-gray-900 text-white w-full md:w-64 flex-shrink-0 md:min-h-screen flex flex-col shadow-2xl z-20 transition-all">
      <div class="p-6 border-b border-gray-800 text-center">
        <h2 class="text-xl font-black text-primary-400">پنل مدیریت</h2>
        <p class="text-xs text-gray-400 mt-2">سامانه تبرکی جمکران</p>
      </div>
      
      <nav class="flex-grow p-4 space-y-2">
        <router-link to="/admin/dashboard" class="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-primary/20 transition-colors" active-class="bg-primary text-white font-bold shadow-lg">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2V6zM14 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2V6zM4 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2v-2zM14 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2v-2z"></path></svg>
          داشبورد
        </router-link>
        
        <router-link to="/admin/campaigns" class="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-primary/20 transition-colors" active-class="bg-primary text-white font-bold shadow-lg">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path></svg>
          مدیریت قرعه‌کشی‌ها
        </router-link>

        <router-link to="/admin/messages" class="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-primary/20 transition-colors" active-class="bg-primary text-white font-bold shadow-lg">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z"></path></svg>
          قالب‌ها و پیامک‌ها
        </router-link>
        
        <router-link to="/admin/reports" class="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-primary/20 transition-colors" active-class="bg-primary text-white font-bold shadow-lg">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 17v-2m3 2v-4m3 4v-6m2 10H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
          گزارشات و خروجی
        </router-link>
        
        <router-link to="/admin/settings" class="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-primary/20 transition-colors" active-class="bg-primary text-white font-bold shadow-lg">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z"></path><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
          تنظیمات سیستم
        </router-link>
      </nav>

      <div class="p-4 border-t border-gray-800">
        <button class="w-full flex items-center justify-center gap-2 px-4 py-3 text-red-400 hover:bg-red-500/10 rounded-xl transition-colors">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"></path></svg>
          خروج
        </button>
      </div>
    </aside>

    <!-- Main Content Area -->
    <main class="flex-grow p-4 md:p-8 overflow-y-auto">
      <router-view v-slot="{ Component }">
        <transition name="fade" mode="out-in">
          <component :is="Component" />
        </transition>
      </router-view>
    </main>

  </div>
</template>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
  transform: translateY(10px);
}
</style>
