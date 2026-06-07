<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex justify-between items-center border-b border-gray-200 pb-4">
      <div>
        <div class="flex items-center gap-3">
          <router-link to="/admin/campaigns" class="text-gray-400 hover:text-primary transition-colors">
            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8l4 4m0 0l-4 4m4-4H3"></path></svg>
          </router-link>
          <h1 class="text-2xl font-black text-gray-800">گزارش کمپین: شام عید غدیر</h1>
        </div>
        <p class="text-sm text-gray-500 mt-2">مدیریت لیست برندگان، ثبت‌نام‌کنندگان و آمار این دوره</p>
      </div>
      <div class="flex items-center gap-3">
        <button class="bg-green-50 text-green-700 border border-green-200 hover:bg-green-100 px-4 py-2 rounded-xl text-sm font-bold flex items-center gap-2 transition-colors">
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
          خروجی اکسل این دوره
        </button>
      </div>
    </div>

    <!-- ویجت‌های آماری -->
    <div class="grid grid-cols-2 md:grid-cols-4 gap-4 shrink-0">
      <div class="bg-white p-4 rounded-2xl border border-gray-100 shadow-sm text-center">
        <p class="text-xs text-gray-500 font-bold mb-1">ظرفیت اعلام شده</p>
        <p class="text-2xl font-black text-gray-800">1,500</p>
      </div>
      <div class="bg-white p-4 rounded-2xl border border-gray-100 shadow-sm text-center">
        <p class="text-xs text-blue-500 font-bold mb-1">کل افراد (اصلی + همراه)</p>
        <p class="text-2xl font-black text-blue-600">{{ totalRecords.toLocaleString() }}</p>
      </div>
      <div class="bg-white p-4 rounded-2xl border border-gray-100 shadow-sm text-center">
        <p class="text-xs text-green-500 font-bold mb-1">غذاهای توزیع شده</p>
        <p class="text-2xl font-black text-green-600">3,100</p>
      </div>
      <div class="bg-white p-4 rounded-2xl border border-gray-100 shadow-sm text-center">
        <p class="text-xs text-red-500 font-bold mb-1">غایب / انصرافی</p>
        <p class="text-2xl font-black text-red-600">320</p>
      </div>
    </div>

    <!-- فیلترهای پیشرفته -->
    <div class="bg-white p-5 rounded-2xl border border-gray-100 shadow-sm">
      <h3 class="text-sm font-bold text-gray-700 mb-4 flex items-center gap-2">
        <svg class="w-4 h-4 text-primary" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z"></path></svg>
        فیلترهای پیشرفته
      </h3>
      
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <div class="lg:col-span-2">
          <input v-model="filters.search" type="text" placeholder="جستجوی کدملی، نام یا موبایل..." class="w-full px-4 py-2.5 rounded-xl border border-gray-200 focus:border-primary focus:ring-1 focus:ring-primary text-sm">
        </div>
        
        <!-- بازه تاریخ تولد -->
        <div class="lg:col-span-2 flex items-center gap-2">
          <div class="flex-1 relative">
            <date-picker v-model="filters.birthDateFrom" placeholder="تولد (از تاریخ)" format="jYYYY/jMM/jDD" custom-input=".dp-from" />
            <input type="text" :value="filters.birthDateFrom" placeholder="تولد از تاریخ" class="dp-from w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm cursor-pointer text-center dir-ltr" readonly>
          </div>
          <span class="text-gray-400">تا</span>
          <div class="flex-1 relative">
            <date-picker v-model="filters.birthDateTo" placeholder="تولد (تا تاریخ)" format="jYYYY/jMM/jDD" custom-input=".dp-to" />
            <input type="text" :value="filters.birthDateTo" placeholder="تولد تا تاریخ" class="dp-to w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm cursor-pointer text-center dir-ltr" readonly>
          </div>
        </div>

        <div>
          <select v-model="filters.status" class="w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm">
            <option value="">همه وضعیت‌ها</option>
            <option value="delivered">تحویل گرفته</option>
            <option value="pending">در انتظار / غایب</option>
          </select>
        </div>
        <div>
          <select v-model="filters.type" class="w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm">
            <option value="">سرپرست و همراه</option>
            <option value="main">فقط سرپرست</option>
            <option value="companion">فقط همراه</option>
          </select>
        </div>
        <div>
          <select v-model="filters.province" class="w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm">
            <option value="">همه استان‌ها</option>
            <option value="قم">قم</option>
            <option value="تهران">تهران</option>
            <option value="اصفهان">اصفهان</option>
            <option value="فارس">فارس</option>
          </select>
        </div>
      </div>
    </div>

    <!-- جدول لیست افراد (با دیتای حجیم و صفحه‌بندی) -->
    <div class="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full text-right text-sm text-gray-600">
          <thead class="bg-gray-50 border-b border-gray-200 text-gray-700 font-bold text-xs">
            <tr>
              <th class="p-4">ردیف</th>
              <th class="p-4">نام و نام خانوادگی</th>
              <th class="p-4">کد ملی</th>
              <th class="p-4">سال تولد</th>
              <th class="p-4">شماره تماس</th>
              <th class="p-4">استان / شهر</th>
              <th class="p-4 text-center">نوع</th>
              <th class="p-4">کدملی سرپرست</th>
              <th class="p-4 text-center">وضعیت تحویل</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-100">
            <tr v-for="(person, index) in paginatedData" :key="person.id" :class="person.type === 'main' ? 'bg-white hover:bg-blue-50/30' : 'bg-gray-50/50 hover:bg-gray-100/50'">
              <td class="p-4 text-gray-400">{{ (currentPage - 1) * itemsPerPage + index + 1 }}</td>
              <td class="p-4 font-medium" :class="person.type === 'main' ? 'text-gray-800 font-bold' : 'text-gray-600'">
                <div class="flex items-center gap-2">
                  <svg v-if="person.type === 'companion'" class="w-4 h-4 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h10a8 8 0 018 8v2M3 10l6 6m-6-6l6-6"></path></svg>
                  {{ person.name }}
                </div>
              </td>
              <td class="p-4 font-mono">{{ person.nationalCode }}</td>
              <td class="p-4 font-mono text-xs">{{ person.birthYear }}</td>
              <td class="p-4" dir="ltr">{{ person.phone || '-' }}</td>
              <td class="p-4 text-xs text-gray-500">{{ person.province }} / {{ person.city }}</td>
              <td class="p-4 text-center">
                <span v-if="person.type === 'main'" class="bg-indigo-100 text-indigo-700 px-2 py-0.5 rounded text-[11px] font-bold">سرپرست</span>
                <span v-else class="bg-gray-200 text-gray-600 px-2 py-0.5 rounded text-[11px]">همراه</span>
              </td>
              <td class="p-4 text-xs text-gray-400 font-mono">{{ person.supervisorCode || '-' }}</td>
              <td class="p-4 text-center">
                <span v-if="person.status === 'delivered'" class="bg-green-100 text-green-700 px-2 py-1 rounded flex items-center justify-center gap-1 w-max mx-auto text-[11px] font-bold">
                  <svg class="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path></svg> تحویل شده
                </span>
                <span v-else class="bg-red-50 text-red-600 px-2 py-1 rounded flex items-center justify-center gap-1 w-max mx-auto text-[11px] font-bold border border-red-100">
                  <svg class="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg> غایب
                </span>
              </td>
            </tr>
            <tr v-if="paginatedData.length === 0">
              <td colspan="9" class="p-8 text-center text-gray-400">موردی یافت نشد.</td>
            </tr>
          </tbody>
        </table>
      </div>
      
      <!-- صفحه‌بندی -->
      <div class="p-4 border-t border-gray-100 flex items-center justify-between bg-white shrink-0">
        <span class="text-sm text-gray-500 font-medium">نمایش {{ startIndex + 1 }} تا {{ endIndex }} از {{ filteredData.length.toLocaleString() }} نفر</span>
        <div class="flex gap-1">
          <button @click="currentPage--" :disabled="currentPage === 1" class="px-3 py-1.5 border border-gray-200 rounded-lg text-sm disabled:text-gray-300 disabled:bg-gray-50 hover:bg-gray-50 transition-colors">قبلی</button>
          <span class="px-4 py-1.5 bg-primary text-white rounded-lg text-sm font-bold shadow">{{ currentPage }} از {{ totalPages }}</span>
          <button @click="currentPage++" :disabled="currentPage === totalPages" class="px-3 py-1.5 border border-gray-200 rounded-lg text-sm disabled:text-gray-300 disabled:bg-gray-50 hover:bg-gray-50 transition-colors">بعدی</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'

const filters = ref({
  search: '',
  status: '',
  type: '',
  province: '',
  birthDateFrom: '',
  birthDateTo: ''
})

const allData = ref([])
const totalRecords = ref(1500)

onMounted(() => {
  generateDummyData()
})

const generateDummyData = () => {
  const names = ['محمد', 'علی', 'فاطمه', 'زهرا', 'رضا', 'حسین', 'مریم', 'حسن', 'زینب', 'مهدی', 'احمد', 'محمود', 'سارا']
  const families = ['احمدی', 'حسینی', 'موسوی', 'محمدی', 'کریمی', 'رضایی', 'هاشمی', 'پارسا', 'اکبری', 'صادقی']
  const provinces = ['قم', 'تهران', 'اصفهان', 'خراسان رضوی', 'فارس', 'مرکزی', 'خوزستان']
  const statuses = ['delivered', 'pending']
  
  const data = []
  let idCounter = 1
  
  for (let i = 0; i < 600; i++) {
    const supervisorNC = `037${Math.floor(Math.random() * 9000000 + 1000000)}`
    const prov = provinces[Math.floor(Math.random() * provinces.length)]
    
    data.push({
      id: idCounter++,
      name: `${names[Math.floor(Math.random() * names.length)]} ${families[Math.floor(Math.random() * families.length)]}`,
      nationalCode: supervisorNC,
      birthYear: Math.floor(Math.random() * 50 + 1330),
      phone: `0912${Math.floor(Math.random() * 9000000 + 1000000)}`,
      province: prov,
      city: 'مرکز استان',
      type: 'main',
      supervisorCode: null,
      status: statuses[Math.floor(Math.random() * statuses.length)]
    })
    
    const companionCount = Math.floor(Math.random() * 2) + 1
    for (let j = 0; j < companionCount; j++) {
      data.push({
        id: idCounter++,
        name: `${names[Math.floor(Math.random() * names.length)]} ${families[Math.floor(Math.random() * families.length)]}`,
        nationalCode: `038${Math.floor(Math.random() * 9000000 + 1000000)}`,
        birthYear: Math.floor(Math.random() * 60 + 1340),
        phone: null,
        province: prov,
        city: 'مرکز استان',
        type: 'companion',
        supervisorCode: supervisorNC,
        status: statuses[Math.floor(Math.random() * statuses.length)]
      })
    }
  }
  
  totalRecords.value = data.length
  allData.value = data
}

// فیلترینگ
const filteredData = computed(() => {
  return allData.value.filter(p => {
    const matchSearch = filters.value.search === '' || 
      p.name.includes(filters.value.search) || 
      p.nationalCode.includes(filters.value.search) || 
      (p.phone && p.phone.includes(filters.value.search))
      
    const matchStatus = filters.value.status === '' || p.status === filters.value.status
    const matchType = filters.value.type === '' || p.type === filters.value.type
    const matchProvince = filters.value.province === '' || p.province === filters.value.province
    
    // شبیه‌سازی فیلتر بازه تاریخ تولد برای سال
    let matchBirth = true
    if (filters.value.birthDateFrom) {
      const fromYear = parseInt(filters.value.birthDateFrom.substring(0, 4))
      if (p.birthYear < fromYear) matchBirth = false
    }
    if (filters.value.birthDateTo) {
      const toYear = parseInt(filters.value.birthDateTo.substring(0, 4))
      if (p.birthYear > toYear) matchBirth = false
    }
    
    return matchSearch && matchStatus && matchType && matchProvince && matchBirth
  })
})

const currentPage = ref(1)
const itemsPerPage = 15

const totalPages = computed(() => Math.ceil(filteredData.value.length / itemsPerPage) || 1)
const startIndex = computed(() => (currentPage.value - 1) * itemsPerPage)
const endIndex = computed(() => Math.min(startIndex.value + itemsPerPage, filteredData.value.length))

const paginatedData = computed(() => {
  return filteredData.value.slice(startIndex.value, endIndex.value)
})
</script>
