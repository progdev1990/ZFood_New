/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{vue,js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        primary: '#0f766e',    // رنگ سبز فیروزه‌ای متناسب با فضای معنوی جمکران
        secondary: '#0d9488',
        accent: '#f59e0b',     // رنگ طلایی برای دکمه‌های مهم
      },
      fontFamily: {
        vazir: ['Vazirmatn', 'sans-serif'], // فونت وزیرمتن برای زیبایی
      }
    },
  },
  plugins: [],
}
