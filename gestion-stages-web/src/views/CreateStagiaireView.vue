<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

interface Candidature {
  id: number
  nom: string
  prenom: string
  email: string
  telephone: string
  statut: string
  offreId: number
}

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const candidature = ref<Candidature | null>(null)

const departement = ref('')
const encadrant = ref('')
const dateDebut = ref('')
const dateFin = ref('')

const loading = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

async function loadCandidature() {
  try {
    const response = await fetch(
      'https://localhost:7279/api/stagiaires/candidatures',
      {
        headers: {
          Authorization: `Bearer ${authStore.token}`,
        },
      },
    )

    if (!response.ok) {
      throw new Error('Impossible de récupérer la candidature.')
    }

    const candidatures = (await response.json()) as Candidature[]

    const id = Number(route.params.id)

    candidature.value =
      candidatures.find((item) => item.id === id) ?? null

    if (!candidature.value) {
      throw new Error('Candidature introuvable.')
    }

    if (candidature.value.statut !== 'Acceptée') {
      throw new Error(
        'Cette candidature ne permet pas de créer un stagiaire.',
      )
    }
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  }
}

async function createStagiaire() {
  if (!candidature.value) {
    return
  }

  errorMessage.value = ''
  successMessage.value = ''
  loading.value = true

  try {
    const response = await fetch(
      'https://localhost:7279/api/stagiaires',
      {
        method: 'POST',

        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${authStore.token}`,
        },

        body: JSON.stringify({
          candidatureId: candidature.value.id,
          departement: departement.value,
          encadrant: encadrant.value,
          dateDebut: dateDebut.value,
          dateFin: dateFin.value,
        }),
      },
    )

    const data = await response.json()

    if (!response.ok) {
      throw new Error(
        data.message || 'Impossible de créer le stagiaire.',
      )
    }

    successMessage.value = 'Stagiaire créé avec succès.'

    setTimeout(() => {
      router.push(`/stagiaires/${data.id}`)
    }, 1000)
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadCandidature()
})
</script>

<template>
  <main class="page">
    <h1>Créer un stagiaire</h1>

    <p v-if="errorMessage" class="error">
      {{ errorMessage }}
    </p>

    <p v-if="successMessage" class="success">
      {{ successMessage }}
    </p>

    <form
      v-if="candidature"
      class="form"
      @submit.prevent="createStagiaire"
    >
      <h2>Informations du candidat</h2>

      <div class="grid">
        <div>
          <label>Nom</label>
          <input :value="candidature.nom" disabled />
        </div>

        <div>
          <label>Prénom</label>
          <input :value="candidature.prenom" disabled />
        </div>

        <div>
          <label>Email</label>
          <input :value="candidature.email" disabled />
        </div>

        <div>
          <label>Téléphone</label>
          <input :value="candidature.telephone" disabled />
        </div>
      </div>

      <h2>Informations du stage</h2>

      <div class="grid">
        <div>
          <label for="departement">Département *</label>

          <input
            id="departement"
            v-model="departement"
            required
          />
        </div>

        <div>
          <label for="encadrant">Encadrant *</label>

          <input
            id="encadrant"
            v-model="encadrant"
            required
          />
        </div>

        <div>
          <label for="dateDebut">Date de début *</label>

          <input
            id="dateDebut"
            v-model="dateDebut"
            type="date"
            required
          />
        </div>

        <div>
          <label for="dateFin">Date de fin *</label>

          <input
            id="dateFin"
            v-model="dateFin"
            type="date"
            required
          />
        </div>
      </div>

      <div class="actions">
        <button
          type="button"
          class="cancel"
          @click="router.push('/candidatures')"
        >
          Annuler
        </button>

        <button type="submit" :disabled="loading">
          {{ loading ? 'Création...' : 'Créer le stagiaire' }}
        </button>
      </div>
    </form>
  </main>
</template>

<style scoped>
.page {
  max-width: 900px;
  margin: 0 auto;
  padding: 40px 24px;
}

h1 {
  margin-bottom: 30px;
  color: #1f2937;
}

h2 {
  margin-top: 25px;
  margin-bottom: 18px;
  font-size: 19px;
  color: #374151;
}

.form {
  padding: 28px;
  background: white;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.07);
}

.grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 18px;
}

label {
  display: block;
  margin-bottom: 7px;
  font-weight: 600;
  color: #374151;
}

input {
  box-sizing: border-box;
  width: 100%;
  padding: 11px;
  border: 1px solid #d1d5db;
  border-radius: 7px;
}

input:disabled {
  background: #f3f4f6;
  color: #6b7280;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 30px;
}

button {
  padding: 11px 18px;
  border: none;
  border-radius: 7px;
  background: #2563eb;
  color: white;
  cursor: pointer;
}

.cancel {
  background: #6b7280;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  padding: 12px;
  border-radius: 7px;
  background: #fee2e2;
  color: #b91c1c;
}

.success {
  padding: 12px;
  border-radius: 7px;
  background: #dcfce7;
  color: #15803d;
}

@media (max-width: 650px) {
  .grid {
    grid-template-columns: 1fr;
  }
}
</style>