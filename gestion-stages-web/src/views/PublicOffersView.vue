<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { API_URL } from '../config/api'

interface Offre {
  id: number
  titre: string
  departement: string
  technologie: string
  datePublication: string
}

interface OffresResponse {
  items: Offre[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}

const offres = ref<Offre[]>([])
const search = ref('')
const page = ref(1)
const pageSize = 3
const totalPages = ref(0)
const totalItems = ref(0)

const loading = ref(false)
const errorMessage = ref('')

async function loadOffres() {
  loading.value = true
  errorMessage.value = ''

  try {
    const params = new URLSearchParams({
      page: page.value.toString(),
      pageSize: pageSize.toString(),
      search: search.value,
    })

    const response = await fetch(
      `${API_URL}/offres/publiees?${params}`,
    )

    if (!response.ok) {
      throw new Error('Impossible de charger les offres.')
    }

    const data = (await response.json()) as OffresResponse

    offres.value = data.items
    totalPages.value = data.totalPages
    totalItems.value = data.totalItems
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loading.value = false
  }
}

function rechercher() {
  page.value = 1
  loadOffres()
}

function pagePrecedente() {
  if (page.value > 1) {
    page.value--
    loadOffres()
  }
}

function pageSuivante() {
  if (page.value < totalPages.value) {
    page.value++
    loadOffres()
  }
}

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('fr-FR')
}

onMounted(() => {
  loadOffres()
})
</script>

<template>
  <main class="offers-page">
    <div class="page-header">
      <h1>Offres de stage publiées</h1>
      <p>Découvrez les opportunités de stage disponibles.</p>
    </div>

    <form class="search-form" @submit.prevent="rechercher">
      <input
        v-model="search"
        type="search"
        placeholder="Rechercher par intitulé ou technologie"
      />

      <button type="submit">
        Rechercher
      </button>
    </form>

    <p v-if="loading" class="message">
      Chargement des offres...
    </p>

    <p v-if="errorMessage" class="error-message">
      {{ errorMessage }}
    </p>

    <p v-if="!loading && offres.length === 0" class="message">
      Aucune offre trouvée.
    </p>

    <div class="offers-list">
      <article
        v-for="offre in offres"
        :key="offre.id"
        class="offer-card"
      >
        <h2>{{ offre.titre }}</h2>

        <p>
          <strong>Département :</strong>
          {{ offre.departement }}
        </p>

        <p>
          <strong>Technologie :</strong>
          {{ offre.technologie }}
        </p>

        <p>
          <strong>Date de publication :</strong>
          {{ formatDate(offre.datePublication) }}
        </p>
      </article>
    </div>

    <div v-if="totalPages > 0" class="pagination">
      <button
        :disabled="page === 1"
        @click="pagePrecedente"
      >
        Précédent
      </button>

      <span>
        Page {{ page }} sur {{ totalPages }}
      </span>

      <button
        :disabled="page === totalPages"
        @click="pageSuivante"
      >
        Suivant
      </button>
    </div>

    <p class="total">
      Nombre total d’offres : {{ totalItems }}
    </p>
  </main>
</template>
<style scoped>
.offers-page {
  max-width: 950px;
  margin: 0 auto;
  padding: 40px 20px;
  font-family: Arial, sans-serif;
}

.page-header {
  text-align: center;
  margin-bottom: 32px;
}

.page-header h1 {
  margin-bottom: 8px;
  color: #1f2937;
}

.page-header p {
  color: #6b7280;
}

.search-form {
  display: flex;
  gap: 12px;
  margin-bottom: 30px;
}

.search-form input {
  flex: 1;
  padding: 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 16px;
}

button {
  padding: 11px 18px;
  border: none;
  border-radius: 6px;
  background-color: #2563eb;
  color: white;
  cursor: pointer;
}

button:hover {
  background-color: #1d4ed8;
}

button:disabled {
  background-color: #9ca3af;
  cursor: not-allowed;
}

.offers-list {
  display: grid;
  gap: 18px;
}

.offer-card {
  padding: 22px;
  border: 1px solid #e5e7eb;
  border-radius: 10px;
  background-color: white;
  box-shadow: 0 3px 10px rgba(0, 0, 0, 0.08);
}

.offer-card h2 {
  margin-top: 0;
  color: #2563eb;
}

.offer-card p {
  margin: 8px 0;
  color: #374151;
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 18px;
  margin-top: 30px;
}

.total {
  text-align: center;
  margin-top: 18px;
  color: #6b7280;
}

.message {
  text-align: center;
  color: #6b7280;
}

.error-message {
  text-align: center;
  color: #dc2626;
}

@media (max-width: 600px) {
  .search-form {
    flex-direction: column;
  }

  .pagination {
    flex-wrap: wrap;
  }
}
</style>