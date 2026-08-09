import { defineStore } from 'pinia'
import { API_URL } from '../config/api'
import { apiRequest } from '../utils/apiRequest'

export type UserRole =
  | 'Admin'
  | 'RH'
  | 'Encadrant'

interface LoginResponse {
  token: string
  email: string
  role: UserRole
  fullName: string
  expiresAt: string
}

interface CurrentUserResponse {
  id: number
  email: string
  role: UserRole
  fullName: string
  isActive: boolean
}

export const useAuthStore = defineStore(
  'auth',
  {
    state: () => ({
      token:
        sessionStorage.getItem(
          'token',
        ) as string | null,

      role:
        sessionStorage.getItem(
          'role',
        ) as UserRole | null,

      email:
        sessionStorage.getItem(
          'email',
        ) as string | null,

      fullName:
        sessionStorage.getItem(
          'fullName',
        ) as string | null,
    }),

    actions: {
      async login(
        email: string,
        password: string,
      ) {
        const response =
          await apiRequest(
            `${API_URL}/auth/login`,
            {
              method: 'POST',

              headers: {
                'Content-Type':
                  'application/json',
              },

              body: JSON.stringify({
                email,
                password,
              }),
            },
            'Email ou mot de passe incorrect.',
          )

        const data: LoginResponse =
          await response.json()

        this.token = data.token
        this.role = data.role
        this.email = data.email
        this.fullName = data.fullName

        sessionStorage.setItem(
          'token',
          data.token,
        )

        sessionStorage.setItem(
          'role',
          data.role,
        )

        sessionStorage.setItem(
          'email',
          data.email,
        )

        sessionStorage.setItem(
          'fullName',
          data.fullName,
        )
      },

      async refreshCurrentUser() {
        if (!this.token) {
          return
        }

        try {
          const response =
            await apiRequest(
              `${API_URL}/auth/me`,
              {
                headers: {
                  Authorization:
                    `Bearer ${this.token}`,
                },
              },
              'Impossible de vérifier la session.',
            )

          const data:
            CurrentUserResponse =
            await response.json()

          this.role = data.role
          this.email = data.email
          this.fullName = data.fullName

          sessionStorage.setItem(
            'role',
            data.role,
          )

          sessionStorage.setItem(
            'email',
            data.email,
          )

          sessionStorage.setItem(
            'fullName',
            data.fullName,
          )
        } catch (error) {
          this.logout()
          throw error
        }
      },

      logout() {
        this.token = null
        this.role = null
        this.email = null
        this.fullName = null

        sessionStorage.removeItem(
          'token',
        )

        sessionStorage.removeItem(
          'role',
        )

        sessionStorage.removeItem(
          'email',
        )

        sessionStorage.removeItem(
          'fullName',
        )
      },
    },
  },
)