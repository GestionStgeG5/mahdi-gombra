<script setup lang="ts">
import { computed } from 'vue'
import { useAuthStore, type UserRole } from './stores/auth'

const authStore = useAuthStore()



const canManageOffers = computed(() => {
  return authStore.role === 'RH' || authStore.role === 'Admin'
})

const canManageInterns = computed(() => {
  return authStore.role === 'Encadrant' || authStore.role === 'Admin'
})

const isAdmin = computed(() => {
  return authStore.role === 'Admin'
})
import { useRouter } from 'vue-router'

const router = useRouter()

function disconnect() {
  authStore.logout()
  router.push('/login')
}
</script>

<template>
  <nav>
    <RouterLink v-if="!authStore.role" to="/login">
      Connexion
    </RouterLink>

    <template v-else>
      <span>
      Connecté : {{ authStore.fullName }}
      — {{ authStore.role }}
      </span>

      <button @click="disconnect">
        Déconnexion
      </button>
    </template>
  </nav>
  <main>
    <RouterLink to="/rh">Tester l’accès à l’espace RH</RouterLink>
    <h1>Gestion des stages</h1>

    <p>
      Rôle connecté :
      <strong>{{ authStore.role ?? 'Visiteur' }}</strong>
    </p>

    

    <hr />

    <!-- Visible pour tout le monde -->
    <section>
      <h2>Offres de stage publiées</h2>
      <p>Cette partie est visible par les visiteurs.</p>
    </section>

    <!-- Visible uniquement pour RH et Admin -->
    <section v-if="canManageOffers">
      <h2>Gestion des offres et candidatures</h2>
      <p>Accessible aux rôles RH et Admin.</p>
    </section>

    <!-- Visible uniquement pour Encadrant et Admin -->
    <section v-if="canManageInterns">
      <h2>Suivi des stagiaires</h2>
      <p>Accessible aux rôles Encadrant et Admin.</p>
    </section>

    <!-- Visible uniquement pour Admin -->
    <section v-if="isAdmin">
      <h2>Administration</h2>
      <p>Accessible uniquement à l’Admin.</p>
    </section>
  </main>
  <RouterView />
</template>

<style scoped>
main {
  max-width: 800px;
  margin: 40px auto;
  font-family: Arial, sans-serif;
}

.buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

button {
  padding: 10px 14px;
  cursor: pointer;
}

section {
  margin-top: 20px;
  padding: 15px;
  border: 1px solid #cccccc;
  border-radius: 8px;
}
</style>