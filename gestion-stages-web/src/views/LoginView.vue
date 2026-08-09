<script setup lang="ts">
import {
  ref,
} from 'vue'

import {
  useRoute,
  useRouter,
} from 'vue-router'

import {
  useAuthStore,
} from '../stores/auth'

import {
  isRequired,
  isValidEmail,
} from '../utils/validators'

import {
  showToast,
} from '../utils/alerts'

const route = useRoute()
const router = useRouter()

const authStore =
  useAuthStore()

const email = ref('')
const password = ref('')

const errorMessage =
  ref('')

const loading =
  ref(false)

async function submitLogin() {
  errorMessage.value = ''

  if (
    !isRequired(email.value) ||
    !isValidEmail(email.value)
  ) {
    const message =
      'Veuillez saisir une adresse email valide.'

    errorMessage.value =
      message

    showToast(
      message,
      'warning',
    )

    return
  }

  if (
    !isRequired(password.value)
  ) {
    const message =
      'Le mot de passe est obligatoire.'

    errorMessage.value =
      message

    showToast(
      message,
      'warning',
    )

    return
  }

  loading.value = true

  try {
    await authStore.login(
      email.value.trim(),
      password.value,
    )

    const requestedRedirect =
      typeof route.query
        .redirect === 'string'
        ? route.query.redirect
        : null

    if (requestedRedirect) {
      await router.push(
        requestedRedirect,
      )

      return
    }

    if (
      authStore.role ===
      'Admin'
    ) {
      await router.push(
        '/dashboard',
      )

      return
    }

    if (
      authStore.role ===
      'RH'
    ) {
      await router.push(
        '/candidatures',
      )

      return
    }

    await router.push('/')
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="login-page">
    <form
      class="login-card"
      @submit.prevent="
        submitLogin
      "
    >
      <h1>
        Connexion
      </h1>

      <div>
        <label for="email">
          Email
        </label>

        <input
          id="email"
          v-model="email"
          type="email"
          autocomplete="email"
          required
        />
      </div>

      <div>
        <label for="password">
          Mot de passe
        </label>

        <input
          id="password"
          v-model="password"
          type="password"
          autocomplete="current-password"
          required
        />
      </div>

      <p
        v-if="errorMessage"
        class="error"
      >
        {{ errorMessage }}
      </p>

      <button
        type="submit"
        :disabled="loading"
      >
        {{
          loading
            ? 'Connexion...'
            : 'Se connecter'
        }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.login-page {
  display: flex;
  justify-content: center;
  padding: 60px 20px;
}

.login-card {
  display: grid;
  width: 100%;
  max-width: 420px;
  gap: 20px;
  padding: 30px;
  border: 1px solid #e5e7eb;
  border-radius: 14px;
  background: #ffffff;
  box-shadow:
    0 8px 25px
    rgba(15, 23, 42, 0.07);
}

h1 {
  margin: 0;
  color: #111827;
}

label {
  display: block;
  margin-bottom: 7px;
  color: #374151;
  font-weight: 600;
}

input {
  box-sizing: border-box;
  width: 100%;
  padding: 11px;
  border: 1px solid #d1d5db;
  border-radius: 8px;
}

input:focus {
  border-color: #2563eb;
  outline: none;
  box-shadow:
    0 0 0 3px
    rgba(37, 99, 235, 0.1);
}

button {
  padding: 12px;
  border: none;
  border-radius: 8px;
  background: #2563eb;
  color: white;
  font-weight: 700;
  cursor: pointer;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  margin: 0;
  padding: 10px;
  border-radius: 7px;
  background: #fee2e2;
  color: #b91c1c;
}
</style>