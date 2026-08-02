import PublicOffersView from '../views/PublicOffersView.vue'
import { createRouter, createWebHistory } from 'vue-router'
import RhView from '../views/RhView.vue'
import AccessDeniedView from '../views/AccessDeniedView.vue'
import { useAuthStore, type UserRole } from '../stores/auth'
import LoginView from '../views/LoginView.vue'
import CreateStagiaireView from '../views/CreateStagiaireView.vue'
import CandidaturesView from '../views/CandidaturesView.vue'
import StagiaireDetailsView from '../views/StagiaireDetailsView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),

  routes: [
    {
      path: '/stagiaires/:id',
      name: 'stagiaire-details',
      component: StagiaireDetailsView,
      meta: {
      allowedRoles: ['RH', 'Admin'],
      },
    },
    {
      path: '/candidatures/:id/creer-stagiaire',
      name: 'creer-stagiaire',
      component: CreateStagiaireView,
      meta: {
      allowedRoles: ['RH', 'Admin'],
      },
    },
    {
      path: '/offres',
      name: 'offres-publiques',
      component: PublicOffersView,
    },
    // Home page
    {
      path: '/',
      name: 'home',
      component: {
        render: () => null,
      },
    },
    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },

    // Only RH and Admin can open this page
    {
      path: '/rh',
      name: 'rh',
      component: RhView,
      meta: {
        allowedRoles: ['RH', 'Admin'],
      },
    },

    // Displayed when access is refused
    {
      path: '/access-denied',
      name: 'access-denied',
      component: AccessDeniedView,
    },
    {
      path: '/candidatures',
      name: 'candidatures',
      component: CandidaturesView,
      meta: {
      allowedRoles: ['RH', 'Admin'],
      },
    },
  ],
})

// This code runs before opening every page
router.beforeEach((to) => {
  const authStore = useAuthStore()

  // Read the roles allowed for the requested page
  const allowedRoles = to.meta.allowedRoles as UserRole[] | undefined

  // If the page has no role restriction, allow access
  if (!allowedRoles) {
    return true
  }

  // No connected role: refuse access
  if (!authStore.role) {
    return { name: 'login' }
  }
  // Connected role is not allowed: refuse access
  if (!allowedRoles.includes(authStore.role)) {
    return { name: 'access-denied' }
  }

  // Correct role: allow access
  return true
})

export default router