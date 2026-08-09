<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
} from 'vue'

import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { API_URL } from '../config/api'
import { apiRequest } from '../utils/apiRequest'

interface Candidature {
  id: number
  nom: string
  prenom: string
  email: string
  telephone: string
  statut: string
  offreId: number
}

type FilterStatus =
  | 'Toutes'
  | 'Acceptées'
  | 'En attente'

const router = useRouter()
const authStore = useAuthStore()

const candidatures =
  ref<Candidature[]>([])

const loading = ref(false)
const errorMessage = ref('')

const search = ref('')

const activeFilter =
  ref<FilterStatus>('Toutes')

const totalCandidatures = computed(
  () => candidatures.value.length,
)

const totalAcceptees = computed(
  () =>
    candidatures.value.filter(
      (candidature) =>
        candidature.statut ===
        'Acceptée',
    ).length,
)

const filteredCandidatures = computed(
  () => {
    const query =
      search.value
        .trim()
        .toLowerCase()

    return candidatures.value.filter(
      (candidature) => {
        const matchesSearch =
          !query ||
          candidature.nom
            .toLowerCase()
            .includes(query) ||
          candidature.prenom
            .toLowerCase()
            .includes(query) ||
          candidature.email
            .toLowerCase()
            .includes(query) ||
          candidature.telephone
            .toLowerCase()
            .includes(query)

        let matchesFilter = true

        if (
          activeFilter.value ===
          'Acceptées'
        ) {
          matchesFilter =
            candidature.statut ===
            'Acceptée'
        }

        if (
          activeFilter.value ===
          'En attente'
        ) {
          matchesFilter =
            candidature.statut ===
            'En attente'
        }

        return (
          matchesSearch &&
          matchesFilter
        )
      },
    )
  },
)

async function loadCandidatures() {
  loading.value = true
  errorMessage.value = ''

  try {
    const response =
      await apiRequest(
        `${API_URL}/stagiaires/candidatures`,
        {
          headers: {
            Authorization:
              `Bearer ${authStore.token}`,
          },
        },
        'Impossible de charger les candidatures.',
      )

    const data: Candidature[] =
      await response.json()

    candidatures.value = data
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'
  } finally {
    loading.value = false
  }
}

function setFilter(
  filter: FilterStatus,
) {
  activeFilter.value = filter
}

function createStagiaire(
  candidatureId: number,
) {
  router.push(
    `/candidatures/${candidatureId}/creer-stagiaire`,
  )
}

function initials(
  candidature: Candidature,
) {
  return `${candidature.prenom.charAt(
    0,
  )}${candidature.nom.charAt(
    0,
  )}`.toUpperCase()
}

onMounted(() => {
  loadCandidatures()
})
</script>

<template>
  <main class="page">
    <div class="page-header">
      <div>
        <p class="eyebrow">
          RECRUTEMENT
        </p>

        <h1>
          Candidatures
        </h1>

        <p class="subtitle">
          Consultez les candidatures
          reçues et transformez les
          profils acceptés en
          stagiaires.
        </p>
      </div>

      <div class="stats">
        <div class="stat-card">
          <span>
            Total
          </span>

          <strong>
            {{ totalCandidatures }}
          </strong>
        </div>

        <div class="stat-card">
          <span>
            Acceptées
          </span>

          <strong>
            {{ totalAcceptees }}
          </strong>
        </div>
      </div>
    </div>

    <section class="toolbar">
      <input
        v-model="search"
        type="search"
        placeholder="Rechercher par nom, prénom, email..."
      />

      <div class="filters">
        <button
          type="button"
          :class="{
            active:
              activeFilter ===
              'Toutes',
          }"
          @click="
            setFilter('Toutes')
          "
        >
          Toutes
        </button>

        <button
          type="button"
          :class="{
            active:
              activeFilter ===
              'Acceptées',
          }"
          @click="
            setFilter('Acceptées')
          "
        >
          Acceptées
        </button>

        <button
          type="button"
          :class="{
            active:
              activeFilter ===
              'En attente',
          }"
          @click="
            setFilter('En attente')
          "
        >
          En attente
        </button>
      </div>
    </section>

    <p
      v-if="loading"
      class="state-card"
    >
      Chargement des candidatures...
    </p>

    <p
      v-else-if="errorMessage"
      class="state-card error"
    >
      {{ errorMessage }}
    </p>

    <section
      v-else-if="
        filteredCandidatures.length > 0
      "
      class="candidates-grid"
    >
      <article
        v-for="
          candidature
          in filteredCandidatures
        "
        :key="candidature.id"
        class="candidate-card"
      >
        <div class="candidate-header">
          <div class="identity">
            <div class="avatar">
              {{
                initials(
                  candidature,
                )
              }}
            </div>

            <div>
              <h2>
                {{
                  candidature.prenom
                }}
                {{
                  candidature.nom
                }}
              </h2>

              <p>
                {{
                  candidature.email
                }}
              </p>
            </div>
          </div>

          <span
            class="status"
            :class="{
              accepted:
                candidature.statut ===
                'Acceptée',

              pending:
                candidature.statut ===
                'En attente',

              internship:
                candidature.statut ===
                'Stage en cours',
            }"
          >
            {{
              candidature.statut
            }}
          </span>
        </div>

        <div class="candidate-info">
          <div class="info-box">
            <span>
              TÉLÉPHONE
            </span>

            <strong>
              {{
                candidature.telephone
              }}
            </strong>
          </div>

          <div class="info-box">
            <span>
              ID
            </span>

            <strong>
              #{{ candidature.id }}
            </strong>
          </div>
        </div>

        <div class="card-footer">
          <button
            v-if="
              candidature.statut ===
              'Acceptée'
            "
            type="button"
            class="create-button"
            @click="
              createStagiaire(
                candidature.id,
              )
            "
          >
            Créer un stagiaire
          </button>

          <span
            v-else-if="
              candidature.statut ===
              'En attente'
            "
            class="unavailable"
          >
            En attente de validation
          </span>

          <span
            v-else
            class="unavailable"
          >
            {{
              candidature.statut
            }}
          </span>
        </div>
      </article>
    </section>

    <section
      v-else
      class="empty-state"
    >
      <div class="empty-icon">
        ▤
      </div>

      <h2>
        Aucune candidature trouvée
      </h2>

      <p>
        Essayez de modifier votre
        recherche ou vos filtres.
      </p>
    </section>
  </main>
</template>

<style scoped>
.page {
  width: 100%;
  max-width: 1080px;
  margin: 0 auto;
  padding: 30px 24px 70px;
  color: #111827;
}

.page-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 30px;
  margin-bottom: 32px;
}

.eyebrow {
  margin: 0 0 12px;
  color: #2563eb;
  font-size: 13px;
  font-weight: 800;
  letter-spacing: 0.5px;
}

h1 {
  margin: 0;
  font-size: 36px;
  line-height: 1.1;
  letter-spacing: -1px;
}

.subtitle {
  max-width: 700px;
  margin: 14px 0 0;
  color: #667085;
  font-size: 15px;
  line-height: 1.6;
}

.stats {
  display: flex;
  gap: 14px;
}

.stat-card {
  min-width: 105px;
  padding: 16px;
  border: 1px solid #e4e9f2;
  border-radius: 15px;
  background: #ffffff;
  box-shadow:
    0 8px 25px
    rgb(15 23 42 / 5%);
}

.stat-card span {
  display: block;
  margin-bottom: 8px;
  color: #7b8497;
  font-size: 12px;
}

.stat-card strong {
  font-size: 23px;
  color: #0f172a;
}

.toolbar {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 24px;
  padding: 16px;
  border: 1px solid #e4e9f2;
  border-radius: 17px;
  background: #ffffff;
  box-shadow:
    0 8px 25px
    rgb(15 23 42 / 4%);
}

.toolbar input {
  flex: 1;
  min-height: 44px;
  padding: 0 14px;
  border: 1px solid #d4dce9;
  border-radius: 11px;
  outline: none;
  font: inherit;
}

.toolbar input:focus {
  border-color: #2563eb;
  box-shadow:
    0 0 0 3px
    rgb(37 99 235 / 10%);
}

.filters {
  display: flex;
  gap: 10px;
}

.filters button {
  min-height: 38px;
  padding: 8px 18px;
  border: 1px solid #d8e0ec;
  border-radius: 999px;
  background: #ffffff;
  color: #344054;
  font-weight: 650;
  cursor: pointer;
}

.filters button.active {
  border-color: #2563eb;
  background: #2563eb;
  color: #ffffff;
}

.candidates-grid {
  display: grid;
  grid-template-columns:
    repeat(
      2,
      minmax(0, 1fr)
    );
  gap: 18px;
}

.candidate-card {
  padding: 20px;
  border: 1px solid #e4e9f2;
  border-radius: 18px;
  background: #ffffff;
  box-shadow:
    0 8px 28px
    rgb(15 23 42 / 5%);
}

.candidate-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 14px;
}

.identity {
  display: flex;
  align-items: center;
  min-width: 0;
  gap: 12px;
}

.avatar {
  display: flex;
  flex: 0 0 46px;
  align-items: center;
  justify-content: center;
  width: 46px;
  height: 46px;
  border-radius: 13px;
  background:
    linear-gradient(
      135deg,
      #2563eb,
      #5b7cfa
    );
  color: #ffffff;
  font-weight: 800;
}

.identity h2 {
  margin: 0 0 4px;
  font-size: 19px;
  color: #111827;
}

.identity p {
  margin: 0;
  overflow: hidden;
  color: #748096;
  font-size: 13px;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.status {
  flex-shrink: 0;
  padding: 7px 11px;
  border-radius: 999px;
  background: #eef2f7;
  color: #667085;
  font-size: 12px;
  font-weight: 700;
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
  grid-template-columns:
    repeat(2, 1fr);
  gap: 12px;
  margin-top: 16px;
}

.info-box {
  padding: 13px;
  border: 1px solid #e1e7ef;
  border-radius: 12px;
  background: #f8fafc;
}

.info-box span {
  display: block;
  margin-bottom: 6px;
  color: #8a94a6;
  font-size: 11px;
  font-weight: 700;
}

.info-box strong {
  color: #101828;
  font-size: 14px;
}

.card-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.create-button {
  min-height: 40px;
  padding: 9px 17px;
  border: none;
  border-radius: 10px;
  background:
    linear-gradient(
      135deg,
      #2563eb,
      #1d4ed8
    );
  box-shadow:
    0 6px 14px
    rgb(37 99 235 / 20%);
  color: #ffffff;
  font-weight: 700;
  cursor: pointer;
}

.create-button:hover {
  transform: translateY(-1px);
}

.unavailable {
  padding: 10px 16px;
  border-radius: 10px;
  background: #eef2f7;
  color: #8390a4;
  font-size: 13px;
  font-weight: 650;
}

.state-card,
.empty-state {
  padding: 55px 25px;
  border: 1px solid #e4e9f2;
  border-radius: 18px;
  background: #ffffff;
  text-align: center;
}

.error {
  color: #b42318;
}

.empty-icon {
  margin-bottom: 15px;
  color: #c1b3d7;
  font-size: 32px;
}

.empty-state h2 {
  margin: 0 0 10px;
  font-size: 17px;
}

.empty-state p {
  margin: 0;
  color: #667085;
  font-size: 14px;
}

@media (max-width: 800px) {
  .page-header {
    flex-direction: column;
  }

  .toolbar {
    align-items: stretch;
    flex-direction: column;
  }

  .filters {
    flex-wrap: wrap;
  }

  .candidates-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 500px) {
  .page {
    padding-inline: 15px;
  }

  .stats {
    width: 100%;
  }

  .stat-card {
    flex: 1;
  }

  .candidate-info {
    grid-template-columns: 1fr;
  }
}
</style>