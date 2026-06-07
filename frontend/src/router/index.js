import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '../views/LoginView.vue'
import DashboardView from '../views/DashboardView.vue'
import CompleteProfileView from '../views/CompleteProfileView.vue'
import CompleteRegistrationView from '../views/CompleteRegistrationView.vue'

// Admin Views
import AdminLayout from '../layouts/AdminLayout.vue'
import AdminDashboardView from '../views/Admin/DashboardView.vue'
import AdminCampaignsView from '../views/Admin/CampaignsView.vue'
import AdminCampaignReportView from '../views/Admin/CampaignReportView.vue'
import AdminSettingsView from '../views/Admin/SettingsView.vue'
import AdminMessagesView from '../views/Admin/MessagesView.vue'
import AdminReportsView from '../views/Admin/ReportsView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'login',
      component: LoginView
    },
    {
      path: '/complete-profile',
      name: 'complete-profile',
      component: CompleteProfileView
    },
    {
      path: '/dashboard',
      name: 'dashboard',
      component: DashboardView
    },
    {
      path: '/complete-registration',
      name: 'complete-registration',
      component: CompleteRegistrationView
    },
    
    // Admin Routes
    {
      path: '/admin',
      component: AdminLayout,
      redirect: '/admin/dashboard',
      children: [
        {
          path: 'dashboard',
          component: AdminDashboardView
        },
        {
          path: 'campaigns',
          component: AdminCampaignsView
        },
        {
          path: 'campaigns/:id',
          component: AdminCampaignReportView
        },
        {
          path: 'settings',
          component: AdminSettingsView
        },
        {
          path: 'messages',
          component: AdminMessagesView
        },
        {
          path: 'reports',
          component: AdminReportsView
        }
      ]
    }
  ]
})

export default router
