<script setup lang="ts">
import { onMounted, ref } from 'vue'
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

const authStore = useAuthStore()

const candidatures = ref<Candidature[]>([])
const loading = ref(false)
const errorMessage = ref('')

async function loadCandidatures() {
  loading.value = true
  errorMessage.value = ''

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
      throw new Error('Impossible de charger les candidatures.')
    }

    candidatures.value = await response.json()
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
  loadCandidatures()
})
</script>

<template>
  <main>
    <h1>Candidatures</h1>

    <p v-if="loading">
      Chargement...
    </p>

    <p v-if="errorMessage">
      {{ errorMessage }}
    </p>

    <section
      v-for="candidature in candidatures"
      :key="candidature.id"
    >
      <h2>
        {{ candidature.prenom }} {{ candidature.nom }}
      </h2>

      <p>Email : {{ candidature.email }}</p>
      <p>Téléphone : {{ candidature.telephone }}</p>
      <p>Statut : {{ candidature.statut }}</p>

      <RouterLink
        v-if="candidature.statut === 'Acceptée'"
        :to="`/candidatures/${candidature.id}/creer-stagiaire`"
      >
        Créer un stagiaire
      </RouterLink>

      <hr />
    </section>
  </main>
</template>
<style scoped>
.candidatures-page {
  max-width: 1000px;
  margin: 0 auto;
  padding: 40px 24px;
  font-family: Arial, sans-serif;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 20px;
  margin-bottom: 30px;
}

.page-header h1 {
  margin: 0 0 8px;
  color: #1f2937;
  font-size: 32px;
}

.page-header p {
  margin: 0;
  color: #6b7280;
}

.count {
  background: #eff6ff;
  color: #2563eb;
  padding: 9px 14px;
  border-radius: 20px;
  font-weight: 600;
  white-space: nowrap;
}

.candidatures-list {
  display: grid;
  gap: 20px;
}

.candidature-card {
  background: white;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.07);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 20px;
  margin-bottom: 22px;
}

.card-header h2 {
  margin: 0 0 6px;
  font-size: 20px;
  color: #1f2937;
}

.offer {
  font-size: 14px;
  color: #6b7280;
}

.status {
  padding: 7px 12px;
  border-radius: 20px;
  font-size: 13px;
  font-weight: 600;
  background: #f3f4f6;
  color: #374151;
}

.status.accepted {
  background: #dcfce7;
  color: #15803d;
}

.status.pending {
  background: #fef3c7;
  color: #b45309;
}

.status.internship {
  background: #dbeafe;
  color: #1d4ed8;
}

.candidate-info {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 16px;
}

.info-item {
  padding: 14px;
  background: #f9fafb;
  border-radius: 8px;
}

.info-item span {
  display: block;
  margin-bottom: 5px;
  color: #6b7280;
  font-size: 13px;
}

.info-item strong {
  color: #1f2937;
}

.card-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 22px;
  padding-top: 18px;
  border-top: 1px solid #e5e7eb;
}

.create-button {
  display: inline-block;
  padding: 11px 18px;
  border-radius: 7px;
  background: #2563eb;
  color: white;
  text-decoration: none;
  font-weight: 600;
}

.create-button:hover {
  background: #1d4ed8;
}

.unavailable {
  color: #9ca3af;
  font-size: 14px;
}

.message {
  padding: 25px;
  text-align: center;
  color: #6b7280;
}

.error-message {
  padding: 14px;
  border-radius: 8px;
  background: #fee2e2;
  color: #b91c1c;
}

@media (max-width: 650px) {
  .page-header,
  .card-header {
    flex-direction: column;
  }

  .candidate-info {
    grid-template-columns: 1fr;
  }

  .card-footer {
    justify-content: stretch;
  }

  .create-button {
    width: 100%;
    text-align: center;
  }
}
</style>