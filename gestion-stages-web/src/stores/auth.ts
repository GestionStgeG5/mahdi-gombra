import { defineStore } from 'pinia'

export type UserRole = 'Admin' | 'RH' | 'Encadrant'

interface LoginResponse {
  token: string
  email: string
  role: UserRole
  fullName: string
  expiresAt: string
}

const API_URL = 'https://localhost:7279'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: sessionStorage.getItem('token') as string | null,
    role: sessionStorage.getItem('role') as UserRole | null,
    email: sessionStorage.getItem('email') as string | null,
    fullName: sessionStorage.getItem('fullName') as string | null,
  }),

  actions: {
    async login(email: string, password: string) {
      const response = await fetch(`${API_URL}/api/auth/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          email,
          password,
        }),
      })

      if (!response.ok) {
        throw new Error('Email ou mot de passe incorrect')
      }

      const data = (await response.json()) as LoginResponse

      this.token = data.token
      this.role = data.role
      this.email = data.email
      this.fullName = data.fullName

      sessionStorage.setItem('token', data.token)
      sessionStorage.setItem('role', data.role)
      sessionStorage.setItem('email', data.email)
      sessionStorage.setItem('fullName', data.fullName)
    },

    logout() {
      this.token = null
      this.role = null
      this.email = null
      this.fullName = null

      sessionStorage.removeItem('token')
      sessionStorage.removeItem('role')
      sessionStorage.removeItem('email')
      sessionStorage.removeItem('fullName')
    },
  },
})