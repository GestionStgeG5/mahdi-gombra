import {
  createRouter,
  createWebHistory,
} from 'vue-router'

import {
  useAuthStore,
  type UserRole,
} from '../stores/auth'

const PublicOffersView = () =>
  import('../views/PublicOffersView.vue')

const RhView = () =>
  import('../views/RhView.vue')

const AccessDeniedView = () =>
  import('../views/AccessDeniedView.vue')

const LoginView = () =>
  import('../views/LoginView.vue')

const CreateStagiaireView = () =>
  import('../views/CreateStagiaireView.vue')

const CandidaturesView = () =>
  import('../views/CandidaturesView.vue')

const StagiaireDetailsView = () =>
  import('../views/StagiaireDetailsView.vue')

const AdminUsersView = () =>
  import('../views/AdminUsersView.vue')

const DashboardView = () =>
  import('../views/DashboardView.vue')

const router = createRouter({
  history: createWebHistory(
    import.meta.env.BASE_URL,
  ),

  routes: [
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

    {
      path: '/offres',
      name: 'offres-publiques',
      component: PublicOffersView,
    },

    {
      path: '/dashboard',
      name: 'dashboard',
      component: DashboardView,
      meta: {
        allowedRoles: [
          'RH',
          'Admin',
        ],
      },
    },

    {
      path: '/candidatures',
      name: 'candidatures',
      component: CandidaturesView,
      meta: {
        allowedRoles: [
          'RH',
          'Admin',
        ],
      },
    },

    {
      path:
        '/candidatures/:id/creer-stagiaire',
      name: 'creer-stagiaire',
      component: CreateStagiaireView,
      meta: {
        allowedRoles: [
          'RH',
          'Admin',
        ],
      },
    },

    {
      path: '/stagiaires/:id',
      name: 'stagiaire-details',
      component: StagiaireDetailsView,
      meta: {
        allowedRoles: [
          'RH',
          'Admin',
        ],
      },
    },

    {
      path: '/rh',
      name: 'rh',
      component: RhView,
      meta: {
        allowedRoles: [
          'RH',
          'Admin',
        ],
      },
    },

    {
      path: '/admin/utilisateurs',
      name: 'admin-users',
      component: AdminUsersView,
      meta: {
        allowedRoles: [
          'Admin',
        ],
      },
    },

    {
      path: '/access-denied',
      name: 'access-denied',
      component: AccessDeniedView,
    },
  ],
})

router.beforeEach(
  async (to) => {
    const authStore =
      useAuthStore()

    const allowedRoles =
      to.meta.allowedRoles as
        | UserRole[]
        | undefined

    if (!allowedRoles) {
      return true
    }

    if (!authStore.token) {
      return {
        name: 'login',
        query: {
          redirect: to.fullPath,
        },
      }
    }

    try {
      await authStore.refreshCurrentUser()
    } catch {
      return {
        name: 'login',
        query: {
          redirect: to.fullPath,
        },
      }
    }

    if (
      !authStore.role ||
      !allowedRoles.includes(
        authStore.role,
      )
    ) {
      return {
        name: 'access-denied',
      }
    }

    return true
  },
)

export default router