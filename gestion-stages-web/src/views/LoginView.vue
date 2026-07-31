<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const authStore = useAuthStore()

const email = ref('')
const password = ref('')
const errorMessage = ref('')
const loading = ref(false)

async function submitLogin() {
  errorMessage.value = ''
  loading.value = true

  try {
    await authStore.login(email.value, password.value)

    await router.push('/candidatures')
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main>
    <h1>Connexion</h1>

    <form @submit.prevent="submitLogin">
      <div>
        <label for="email">Email</label>

        <input
          id="email"
          v-model="email"
          type="email"
          required
        />
      </div>

      <div>
        <label for="password">Mot de passe</label>

        <input
          id="password"
          v-model="password"
          type="password"
          required
        />
      </div>

      <p v-if="errorMessage">
        {{ errorMessage }}
      </p>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Connexion...' : 'Se connecter' }}
      </button>
    </form>
  </main>
</template>