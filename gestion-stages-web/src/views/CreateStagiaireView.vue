<script setup lang="ts">
import {
  onMounted,
  ref,
} from 'vue'

import {
  useRoute,
  useRouter,
} from 'vue-router'

import { useAuthStore } from '../stores/auth'
import { API_URL } from '../config/api'
import { apiRequest } from '../utils/apiRequest'

import {
  isRequired,
  isValidDateRange,
} from '../utils/validators'

import {
  showToast,
} from '../utils/alerts'

interface Candidature {
  id: number
  nom: string
  prenom: string
  email: string
  telephone: string
  statut: string
  offreId: number
}

interface CreatedStagiaire {
  id: number
}

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const candidature =
  ref<Candidature | null>(null)

const departement = ref('')
const encadrant = ref('')
const dateDebut = ref('')
const dateFin = ref('')

const loading = ref(false)
const loadingCandidature = ref(true)

const errorMessage = ref('')
const successMessage = ref('')

function authorizationHeaders() {
  return {
    Authorization:
      `Bearer ${authStore.token}`,
  }
}

async function loadCandidature() {
  loadingCandidature.value = true
  errorMessage.value = ''

  try {
    const candidatureId =
      Number(route.params.id)

    if (
      !Number.isInteger(candidatureId) ||
      candidatureId <= 0
    ) {
      throw new Error(
        'Identifiant de candidature invalide.',
      )
    }

    const response =
      await apiRequest(
        `${API_URL}/stagiaires/candidatures`,
        {
          headers:
            authorizationHeaders(),
        },
        'Impossible de récupérer la candidature.',
      )

    const candidatures:
      Candidature[] =
      await response.json()

    candidature.value =
      candidatures.find(
        (item) =>
          item.id === candidatureId,
      ) ?? null

    if (!candidature.value) {
      throw new Error(
        'Candidature introuvable.',
      )
    }

    if (
      candidature.value.statut !==
      'Acceptée'
    ) {
      candidature.value = null

      throw new Error(
        'Cette candidature ne permet pas de créer un stagiaire.',
      )
    }
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loadingCandidature.value = false
  }
}

function validateForm(): boolean {
  errorMessage.value = ''

  if (
    !isRequired(departement.value)
  ) {
    const message =
      'Le département est obligatoire.'

    errorMessage.value = message

    showToast(
      message,
      'warning',
    )

    return false
  }

  if (
    !isRequired(encadrant.value)
  ) {
    const message =
      'L’encadrant est obligatoire.'

    errorMessage.value = message

    showToast(
      message,
      'warning',
    )

    return false
  }

  if (
    !dateDebut.value ||
    !dateFin.value
  ) {
    const message =
      'Les dates de début et de fin sont obligatoires.'

    errorMessage.value = message

    showToast(
      message,
      'warning',
    )

    return false
  }

  if (
    !isValidDateRange(
      dateDebut.value,
      dateFin.value,
    )
  ) {
    const message =
      'La date de fin doit être postérieure à la date de début.'

    errorMessage.value = message

    showToast(
      message,
      'warning',
    )

    return false
  }

  return true
}

async function createStagiaire() {
  if (!candidature.value) {
    return
  }

  if (!validateForm()) {
    return
  }

  errorMessage.value = ''
  successMessage.value = ''
  loading.value = true

  try {
    const response =
      await apiRequest(
        `${API_URL}/stagiaires`,
        {
          method: 'POST',

          headers: {
            'Content-Type':
              'application/json',

            Authorization:
              `Bearer ${authStore.token}`,
          },

          body: JSON.stringify({
            candidatureId:
              candidature.value.id,

            departement:
              departement.value.trim(),

            encadrant:
              encadrant.value.trim(),

            dateDebut:
              dateDebut.value,

            dateFin:
              dateFin.value,
          }),
        },
        'Impossible de créer le stagiaire.',
      )

    const data:
      CreatedStagiaire =
      await response.json()

    successMessage.value =
      'Stagiaire créé avec succès.'

    showToast(
      'Stagiaire créé avec succès.',
      'success',
    )

    setTimeout(() => {
      router.push(
        `/stagiaires/${data.id}`,
      )
    }, 700)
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
    <h1>
      Créer un stagiaire
    </h1>

    <p
      v-if="loadingCandidature"
      class="loading-message"
    >
      Chargement de la candidature...
    </p>

    <p
      v-if="errorMessage"
      class="error"
    >
      {{ errorMessage }}
    </p>

    <p
      v-if="successMessage"
      class="success"
    >
      {{ successMessage }}
    </p>

    <form
      v-if="
        candidature &&
        !loadingCandidature
      "
      class="form"
      @submit.prevent="createStagiaire"
    >
      <h2>
        Informations du candidat
      </h2>

      <div class="grid">
        <div>
          <label>
            Nom
          </label>

          <input
            :value="candidature.nom"
            disabled
          />
        </div>

        <div>
          <label>
            Prénom
          </label>

          <input
            :value="candidature.prenom"
            disabled
          />
        </div>

        <div>
          <label>
            Email
          </label>

          <input
            :value="candidature.email"
            disabled
          />
        </div>

        <div>
          <label>
            Téléphone
          </label>

          <input
            :value="candidature.telephone"
            disabled
          />
        </div>
      </div>

      <h2>
        Informations du stage
      </h2>

      <div class="grid">
        <div>
          <label for="departement">
            Département *
          </label>

          <input
            id="departement"
            v-model="departement"
            maxlength="100"
            autocomplete="off"
            required
          />
        </div>

        <div>
          <label for="encadrant">
            Encadrant *
          </label>

          <input
            id="encadrant"
            v-model="encadrant"
            maxlength="100"
            autocomplete="off"
            required
          />
        </div>

        <div>
          <label for="dateDebut">
            Date de début *
          </label>

          <input
            id="dateDebut"
            v-model="dateDebut"
            type="date"
            required
          />
        </div>

        <div>
          <label for="dateFin">
            Date de fin *
          </label>

          <input
            id="dateFin"
            v-model="dateFin"
            type="date"
            :min="dateDebut || undefined"
            required
          />
        </div>
      </div>

      <div class="actions">
        <button
          type="button"
          class="cancel"
          :disabled="loading"
          @click="
            router.push(
              '/candidatures',
            )
          "
        >
          Annuler
        </button>

        <button
          type="submit"
          :disabled="loading"
        >
          {{
            loading
              ? 'Création...'
              : 'Créer le stagiaire'
          }}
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
  box-shadow:
    0 4px 14px
    rgba(0, 0, 0, 0.07);
}

.grid {
  display: grid;
  grid-template-columns:
    repeat(2, 1fr);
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

input:focus {
  border-color: #2563eb;
  outline: none;
  box-shadow:
    0 0 0 3px
    rgba(37, 99, 235, 0.1);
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

.loading-message {
  padding: 16px;
  border-radius: 7px;
  background: #eff6ff;
  color: #1d4ed8;
}

@media (max-width: 650px) {
  .grid {
    grid-template-columns: 1fr;
  }
}
</style>