<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

interface DocumentStagiaire {
  id: number
  nom: string
  type: string
  url: string
  dateAjout: string
}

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
  nombreHeures: number
  statut: string
  documents: DocumentStagiaire[]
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

const dateDebut = ref('')
const dateFin = ref('')
const nombreHeures = ref<number | null>(null)
const statut = ref('Stage en cours')
const savingSuivi = ref(false)

const documentNom = ref('')
const documentType = ref('Convention')
const documentUrl = ref('')
const savingDocument = ref(false)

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

    dateDebut.value =
        stagiaire.value.dateDebut?.split('T')[0] || ''

    dateFin.value =
    stagiaire.value.dateFin?.split('T')[0] || ''

    nombreHeures.value =
        stagiaire.value.nombreHeures || null

    statut.value =
        stagiaire.value.statut || 'Stage en cours'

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
async function saveSuivi() {
  if (
    !stagiaire.value ||
    !dateDebut.value ||
    !dateFin.value ||
    nombreHeures.value === null ||
    nombreHeures.value <= 0
  ) {
    errorMessage.value =
      'Les dates et le nombre d’heures sont obligatoires.'

    return
  }

  if (dateFin.value <= dateDebut.value) {
    errorMessage.value =
      'La date de fin doit être postérieure à la date de début.'

    return
  }

  savingSuivi.value = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    const response = await fetch(
      `${API_URL}/stagiaires/${stagiaire.value.id}/suivi`,
      {
        method: 'PUT',

        headers: {
          ...authorizationHeaders(),
          'Content-Type': 'application/json',
        },

        body: JSON.stringify({
          dateDebut: dateDebut.value,
          dateFin: dateFin.value,
          nombreHeures: nombreHeures.value,
          statut: statut.value,
        }),
      },
    )

    const data = await response.json()

    if (!response.ok) {
      throw new Error(
        data.message ||
          'Impossible de modifier le suivi administratif.',
      )
    }

    stagiaire.value = data.stagiaire as Stagiaire

    successMessage.value =
      'Suivi administratif mis à jour avec succès.'
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    savingSuivi.value = false
  }
}
async function saveDocument() {
  if (
    !stagiaire.value ||
    !documentNom.value.trim() ||
    !documentUrl.value.trim()
  ) {
    errorMessage.value =
      'Le nom et le lien du document sont obligatoires.'

    return
  }

  savingDocument.value = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    const response = await fetch(
      `${API_URL}/stagiaires/${stagiaire.value.id}/documents`,
      {
        method: 'POST',

        headers: {
          ...authorizationHeaders(),
          'Content-Type': 'application/json',
        },

        body: JSON.stringify({
          nom: documentNom.value,
          type: documentType.value,
          url: documentUrl.value,
        }),
      },
    )

    const data = await response.json()

    if (!response.ok) {
      throw new Error(
        data.message || 'Impossible d’ajouter le document.',
      )
    }

    stagiaire.value.documents =
      data.documents as DocumentStagiaire[]

    documentNom.value = ''
    documentType.value = 'Convention'
    documentUrl.value = ''

    successMessage.value =
      'Document ajouté avec succès.'
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    savingDocument.value = false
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
      <h2>Suivi administratif</h2>

<form @submit.prevent="saveSuivi">
  <div class="grid">
    <div class="field">
      <label for="dateDebut">Date de début *</label>

      <input
        id="dateDebut"
        v-model="dateDebut"
        type="date"
        required
      />
    </div>

    <div class="field">
      <label for="dateFin">Date de fin *</label>

      <input
        id="dateFin"
        v-model="dateFin"
        type="date"
        required
      />
    </div>

    <div class="field">
      <label for="nombreHeures">
        Nombre d’heures *
      </label>

      <input
        id="nombreHeures"
        v-model.number="nombreHeures"
        type="number"
        min="1"
        max="5000"
        required
      />
    </div>

    <div class="field">
      <label for="statut">Statut *</label>

      <select id="statut" v-model="statut" required>
        <option value="Stage en cours">
          Stage en cours
        </option>

        <option value="Stage terminé">
          Stage terminé
        </option>
      </select>
    </div>
  </div>

  <div class="actions">
    <button type="submit" :disabled="savingSuivi">
      {{
        savingSuivi
          ? 'Enregistrement...'
          : 'Enregistrer le suivi'
      }}
    </button>
  </div>
</form>
<h2>Documents administratifs</h2>

<form @submit.prevent="saveDocument">
  <div class="grid">
    <div class="field">
      <label for="documentNom">
        Nom du document *
      </label>

      <input
        id="documentNom"
        v-model="documentNom"
        type="text"
        placeholder="Exemple : Convention de stage"
        required
      />
    </div>

    <div class="field">
      <label for="documentType">
        Type du document *
      </label>

      <select
        id="documentType"
        v-model="documentType"
        required
      >
        <option value="Convention">
          Convention
        </option>

        <option value="Attestation">
          Attestation
        </option>

        <option value="Autre">
          Autre
        </option>
      </select>
    </div>

    <div class="field full-width">
      <label for="documentUrl">
        Lien du document *
      </label>

      <input
        id="documentUrl"
        v-model="documentUrl"
        type="url"
        placeholder="https://example.com/document.pdf"
        required
      />
    </div>
  </div>

  <div class="actions">
    <button
      type="submit"
      :disabled="savingDocument"
    >
      {{
        savingDocument
          ? 'Ajout...'
          : 'Ajouter le document'
      }}
    </button>
  </div>
</form>

<div
  v-if="stagiaire.documents.length > 0"
  class="documents-list"
>
  <h3>Documents ajoutés</h3>

  <div
    v-for="document in stagiaire.documents"
    :key="document.id"
    class="document-item"
  >
    <div>
      <strong>{{ document.nom }}</strong>

      <p>
        Type : {{ document.type }}
      </p>
    </div>

    <a
      :href="document.url"
      target="_blank"
      rel="noopener noreferrer"
    >
      Ouvrir
    </a>
  </div>
</div>

<p v-else>
  Aucun document ajouté.
</p>
    </section>
  </main>
</template>

<style scoped>
.page {
  width: 100%;
  max-width: 1080px;
  min-height: 100vh;
  margin: 0 auto;
  padding: 32px 24px 64px;
  color: #172033;
}

h1 {
  margin: 22px 0 28px;
  font-size: 32px;
  font-weight: 750;
  letter-spacing: -0.7px;
  color: #172033;
}

h2 {
  display: flex;
  align-items: center;
  gap: 10px;
  margin: 34px 0 20px;
  font-size: 20px;
  font-weight: 700;
  color: #172033;
}

h2::before {
  width: 5px;
  height: 24px;
  border-radius: 10px;
  background: #2563eb;
  content: '';
}

h3 {
  margin: 0 0 16px;
  font-size: 17px;
  color: #172033;
}

.card {
  padding: 34px;
  overflow: hidden;
  border: 1px solid #e3e8f0;
  border-radius: 20px;
  background: #ffffff;
  box-shadow:
    0 18px 45px rgb(15 23 42 / 8%),
    0 2px 8px rgb(15 23 42 / 4%);
}

.card > h2:first-child {
  margin-top: 0;
}

.card form {
  padding: 24px;
  border: 1px solid #e8edf5;
  border-radius: 14px;
  background: #f8fafc;
}

.grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 20px;
}

.field {
  min-width: 0;
}

.field label {
  display: block;
  margin-bottom: 8px;
  font-size: 14px;
  font-weight: 650;
  color: #344054;
}

input,
select {
  box-sizing: border-box;
  width: 100%;
  min-height: 46px;
  padding: 11px 13px;
  border: 1px solid #d5dce7;
  border-radius: 10px;
  outline: none;
  background: #ffffff;
  color: #172033;
  font: inherit;
  transition:
    border-color 0.2s ease,
    box-shadow 0.2s ease,
    background 0.2s ease;
}

input::placeholder {
  color: #98a2b3;
}

input:hover,
select:hover {
  border-color: #9ba8ba;
}

input:focus,
select:focus {
  border-color: #2563eb;
  box-shadow: 0 0 0 4px rgb(37 99 235 / 12%);
}

input:disabled {
  border-color: #e3e8ef;
  background: #f1f4f8;
  color: #667085;
  cursor: not-allowed;
}

.full-width {
  grid-column: 1 / -1;
}

.current-assignment {
  margin-top: 20px;
  padding: 18px 20px;
  border: 1px solid #bfdbfe;
  border-radius: 12px;
  background: #eff6ff;
  color: #1e3a5f;
}

.current-assignment p {
  margin: 5px 0;
}

.actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 22px;
  padding-top: 20px;
  border-top: 1px solid #e3e8ef;
}

button {
  min-height: 44px;
  padding: 11px 20px;
  border: none;
  border-radius: 10px;
  background: linear-gradient(135deg, #2563eb, #1d4ed8);
  box-shadow: 0 6px 14px rgb(37 99 235 / 22%);
  color: #ffffff;
  font-weight: 650;
  cursor: pointer;
  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease,
    opacity 0.2s ease;
}

button:hover:not(:disabled) {
  transform: translateY(-1px);
  box-shadow: 0 9px 20px rgb(37 99 235 / 28%);
}

button:active:not(:disabled) {
  transform: translateY(0);
}

button:disabled {
  opacity: 0.55;
  cursor: not-allowed;
}

.back-button {
  min-height: 40px;
  padding: 9px 16px;
  border: 1px solid #d5dce7;
  background: #ffffff;
  box-shadow: 0 2px 6px rgb(15 23 42 / 6%);
  color: #344054;
}

.back-button:hover:not(:disabled) {
  border-color: #2563eb;
  background: #eff6ff;
  box-shadow: 0 4px 10px rgb(15 23 42 / 8%);
  color: #1d4ed8;
}

.message {
  margin: 0 0 20px;
  padding: 14px 17px;
  border: 1px solid transparent;
  border-radius: 11px;
  font-weight: 550;
}

.error {
  border-color: #fecaca;
  background: #fef2f2;
  color: #b42318;
}

.success {
  border-color: #a7f3d0;
  background: #ecfdf3;
  color: #067647;
}

.loading {
  padding: 24px;
  text-align: center;
  color: #667085;
}

.documents-list {
  margin-top: 24px;
  padding: 22px;
  border: 1px solid #e3e8ef;
  border-radius: 14px;
  background: #ffffff;
}

.document-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  padding: 16px;
  border: 1px solid #e3e8ef;
  border-radius: 11px;
  background: #f8fafc;
}

.document-item + .document-item {
  margin-top: 12px;
}

.document-item p {
  margin: 5px 0 0;
  color: #667085;
  font-size: 14px;
}

.document-item a {
  flex-shrink: 0;
  padding: 8px 14px;
  border: 1px solid #bfdbfe;
  border-radius: 8px;
  background: #eff6ff;
  color: #1d4ed8;
  font-weight: 650;
  text-decoration: none;
  transition: background 0.2s ease;
}

.document-item a:hover {
  background: #dbeafe;
}

@media (max-width: 750px) {
  .page {
    padding: 24px 16px 48px;
  }

  h1 {
    font-size: 27px;
  }

  .card {
    padding: 22px;
    border-radius: 15px;
  }

  .card form {
    padding: 18px;
  }

  .grid {
    grid-template-columns: 1fr;
  }

  .full-width {
    grid-column: auto;
  }

  .actions {
    justify-content: stretch;
  }

  .actions button {
    width: 100%;
  }

  .document-item {
    align-items: flex-start;
    flex-direction: column;
  }
}

@media (max-width: 420px) {
  .page {
    padding-inline: 12px;
  }

  .card {
    padding: 16px;
  }
}
</style>