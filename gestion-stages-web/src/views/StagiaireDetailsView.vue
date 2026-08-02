<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

interface Stagiaire {
  id: number
  nom: string
  prenom: string
  email: string
  telephone: string
  departement: string
  encadrant: string
  encadrantId: number | null
  dateDebut: string
  dateFin: string
  offreId: number
  candidatureId: number
}

interface Encadrant {
  id: number
  fullName: string
  email: string
}

const API_URL = 'https://localhost:7279/api'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const stagiaire = ref<Stagiaire | null>(null)
const departements = ref<string[]>([])
const encadrants = ref<Encadrant[]>([])

const selectedDepartement = ref('')
const selectedEncadrantId = ref<number | null>(null)

const loading = ref(true)
const saving = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

function authorizationHeaders() {
  return {
    Authorization: `Bearer ${authStore.token}`,
  }
}

async function loadPage() {
  loading.value = true
  errorMessage.value = ''

  try {
    const id = Number(route.params.id)

    const [
      stagiaireResponse,
      departementsResponse,
      encadrantsResponse,
    ] = await Promise.all([
      fetch(`${API_URL}/stagiaires/${id}`, {
        headers: authorizationHeaders(),
      }),

      fetch(`${API_URL}/stagiaires/options/departements`, {
        headers: authorizationHeaders(),
      }),

      fetch(`${API_URL}/stagiaires/options/encadrants`, {
        headers: authorizationHeaders(),
      }),
    ])

    if (!stagiaireResponse.ok) {
      throw new Error('Stagiaire introuvable.')
    }

    if (!departementsResponse.ok || !encadrantsResponse.ok) {
      throw new Error(
        'Impossible de charger les options d’affectation.',
      )
    }

    stagiaire.value =
      (await stagiaireResponse.json()) as Stagiaire

    departements.value =
      (await departementsResponse.json()) as string[]

    encadrants.value =
      (await encadrantsResponse.json()) as Encadrant[]

    selectedDepartement.value =
      stagiaire.value.departement

    selectedEncadrantId.value =
      stagiaire.value.encadrantId
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loading.value = false
  }
}

async function saveAffectation() {
  if (
    !stagiaire.value ||
    !selectedDepartement.value ||
    selectedEncadrantId.value === null
  ) {
    errorMessage.value =
      'Le département et l’encadrant sont obligatoires.'

    return
  }

  saving.value = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    const response = await fetch(
      `${API_URL}/stagiaires/${stagiaire.value.id}/affectation`,
      {
        method: 'PUT',

        headers: {
          ...authorizationHeaders(),
          'Content-Type': 'application/json',
        },

        body: JSON.stringify({
          departement: selectedDepartement.value,
          encadrantId: selectedEncadrantId.value,
        }),
      },
    )

    const data = await response.json()

    if (!response.ok) {
      throw new Error(
        data.message ||
          'Impossible de modifier l’affectation.',
      )
    }

    stagiaire.value = data.stagiaire as Stagiaire

    selectedDepartement.value =
      stagiaire.value.departement

    selectedEncadrantId.value =
      stagiaire.value.encadrantId

    successMessage.value =
      'Affectation mise à jour avec succès.'
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  loadPage()
})
</script>

<template>
  <main class="page">
    <button
      type="button"
      class="back-button"
      @click="router.push('/candidatures')"
    >
      ← Retour
    </button>

    <h1>Fiche du stagiaire</h1>

    <p v-if="loading" class="loading">
      Chargement...
    </p>

    <p v-if="errorMessage" class="message error">
      {{ errorMessage }}
    </p>

    <p v-if="successMessage" class="message success">
      {{ successMessage }}
    </p>

    <section v-if="stagiaire && !loading" class="card">
      <h2>Informations personnelles</h2>

      <div class="grid">
        <div class="field">
          <label>Nom</label>
          <input :value="stagiaire.nom" disabled />
        </div>

        <div class="field">
          <label>Prénom</label>
          <input :value="stagiaire.prenom" disabled />
        </div>

        <div class="field">
          <label>Email</label>
          <input :value="stagiaire.email" disabled />
        </div>

        <div class="field">
          <label>Téléphone</label>
          <input :value="stagiaire.telephone" disabled />
        </div>
      </div>

      <h2>Affectation</h2>

      <form @submit.prevent="saveAffectation">
        <div class="grid">
          <div class="field">
            <label for="departement">
              Département *
            </label>

            <select
              id="departement"
              v-model="selectedDepartement"
              required
            >
              <option value="" disabled>
                Sélectionner un département
              </option>

              <option
                v-for="departement in departements"
                :key="departement"
                :value="departement"
              >
                {{ departement }}
              </option>
            </select>
          </div>

          <div class="field">
            <label for="encadrant">
              Encadrant technique *
            </label>

            <select
              id="encadrant"
              v-model="selectedEncadrantId"
              required
            >
              <option :value="null" disabled>
                Sélectionner un encadrant
              </option>

              <option
                v-for="encadrant in encadrants"
                :key="encadrant.id"
                :value="encadrant.id"
              >
                {{ encadrant.fullName }}
                — {{ encadrant.email }}
              </option>
            </select>
          </div>
        </div>

        <div class="current-assignment">
          <p>
            <strong>Département actuel :</strong>
            {{ stagiaire.departement }}
          </p>

          <p>
            <strong>Encadrant actuel :</strong>
            {{ stagiaire.encadrant }}
          </p>
        </div>

        <div class="actions">
          <button type="submit" :disabled="saving">
            {{
              saving
                ? 'Enregistrement...'
                : 'Enregistrer l’affectation'
            }}
          </button>
        </div>
      </form>
    </section>
  </main>
</template>

<style scoped>
.page {
  max-width: 950px;
  margin: 0 auto;
  padding: 40px 24px;
}

h1 {
  margin: 20px 0 30px;
  color: #1f2937;
}

h2 {
  margin: 10px 0 20px;
  color: #374151;
  font-size: 20px;
}

h2:not(:first-child) {
  margin-top: 35px;
}

.card {
  padding: 30px;
  background: white;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  box-shadow: 0 4px 14px rgb(0 0 0 / 7%);
}

.grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20px;
}

.field label {
  display: block;
  margin-bottom: 7px;
  font-weight: 600;
  color: #374151;
}

input,
select {
  box-sizing: border-box;
  width: 100%;
  padding: 11px;
  border: 1px solid #d1d5db;
  border-radius: 7px;
  background: white;
}

input:disabled {
  background: #f3f4f6;
  color: #6b7280;
}

.current-assignment {
  margin-top: 25px;
  padding: 16px;
  border-radius: 8px;
  background: #f9fafb;
  color: #374151;
}

.current-assignment p {
  margin: 5px 0;
}

.actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 25px;
}

button {
  padding: 11px 18px;
  border: none;
  border-radius: 7px;
  background: #2563eb;
  color: white;
  cursor: pointer;
}

.back-button {
  background: #6b7280;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.message {
  padding: 12px;
  border-radius: 7px;
}

.error {
  background: #fee2e2;
  color: #b91c1c;
}

.success {
  background: #dcfce7;
  color: #15803d;
}

.loading {
  color: #6b7280;
}

@media (max-width: 650px) {
  .grid {
    grid-template-columns: 1fr;
  }
}
</style>