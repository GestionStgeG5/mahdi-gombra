<script setup lang="ts">
import {
  nextTick,
  onBeforeUnmount,
  onMounted,
  ref,
} from 'vue'

import Chart from 'chart.js/auto'
import { useAuthStore } from '../stores/auth'
import { API_URL } from '../config/api'

interface StatutStat {
  statut: string
  total: number
}

interface DepartementStat {
  departement: string
  total: number
}

interface TendanceStat {
  semaine: string
  total: number
}

interface DashboardData {
  totalCandidatures: number
  totalStagiaires: number
  candidaturesParStatut: StatutStat[]
  stagiairesParDepartement: DepartementStat[]
  tendanceHebdomadaire: TendanceStat[]
}

const authStore = useAuthStore()

const loading = ref(true)
const errorMessage = ref('')

const dashboard = ref<DashboardData>({
  totalCandidatures: 0,
  totalStagiaires: 0,
  candidaturesParStatut: [],
  stagiairesParDepartement: [],
  tendanceHebdomadaire: [],
})

const statusCanvas =
  ref<HTMLCanvasElement | null>(null)

const departmentCanvas =
  ref<HTMLCanvasElement | null>(null)

const trendCanvas =
  ref<HTMLCanvasElement | null>(null)

let statusChart: Chart | null = null
let departmentChart: Chart | null = null
let trendChart: Chart | null = null

function authorizationHeaders() {
  return {
    Authorization: `Bearer ${authStore.token}`,
  }
}

async function loadDashboard() {
  loading.value = true
  errorMessage.value = ''

  try {
    const response = await fetch(
      `${API_URL}/stagiaires/dashboard/statistiques`,
      {
        headers: authorizationHeaders(),
      },
    )

    if (!response.ok) {
      throw new Error(
        'Impossible de charger les statistiques.',
      )
    }

    const data: DashboardData =
      await response.json()

    dashboard.value = data

    loading.value = false

    await nextTick()

    createCharts()
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Une erreur est survenue.'

    loading.value = false
  }
}

function destroyCharts() {
  statusChart?.destroy()
  departmentChart?.destroy()
  trendChart?.destroy()

  statusChart = null
  departmentChart = null
  trendChart = null
}

function createCharts() {
  destroyCharts()

  if (
    statusCanvas.value &&
    dashboard.value.candidaturesParStatut.length > 0
  ) {
    statusChart = new Chart(
      statusCanvas.value,
      {
        type: 'doughnut',

        data: {
          labels:
            dashboard.value
              .candidaturesParStatut
              .map((item) => item.statut),

          datasets: [
            {
              data:
                dashboard.value
                  .candidaturesParStatut
                  .map((item) => item.total),

              backgroundColor: [
                '#16a34a',
                '#f59e0b',
                '#2563eb',
                '#8b5cf6',
                '#dc2626',
              ],

              borderWidth: 0,
            },
          ],
        },

        options: {
          responsive: true,
          maintainAspectRatio: false,

          plugins: {
            legend: {
              position: 'bottom',
            },
          },
        },
      },
    )
  }

  if (
    departmentCanvas.value &&
    dashboard.value.stagiairesParDepartement.length > 0
  ) {
    departmentChart = new Chart(
      departmentCanvas.value,
      {
        type: 'bar',

        data: {
          labels:
            dashboard.value
              .stagiairesParDepartement
              .map(
                (item) =>
                  item.departement,
              ),

          datasets: [
            {
              label: 'Stagiaires',

              data:
                dashboard.value
                  .stagiairesParDepartement
                  .map(
                    (item) =>
                      item.total,
                  ),

              backgroundColor:
                '#2563eb',

              borderRadius: 8,
            },
          ],
        },

        options: {
          responsive: true,
          maintainAspectRatio: false,

          scales: {
            y: {
              beginAtZero: true,

              ticks: {
                precision: 0,
              },
            },
          },

          plugins: {
            legend: {
              display: false,
            },
          },
        },
      },
    )
  }

  if (
    trendCanvas.value &&
    dashboard.value.tendanceHebdomadaire.length > 0
  ) {
    trendChart = new Chart(
      trendCanvas.value,
      {
        type: 'line',

        data: {
          labels:
            dashboard.value
              .tendanceHebdomadaire
              .map(
                (item) =>
                  item.semaine,
              ),

          datasets: [
            {
              label: 'Candidatures',

              data:
                dashboard.value
                  .tendanceHebdomadaire
                  .map(
                    (item) =>
                      item.total,
                  ),

              borderColor:
                '#2563eb',

              backgroundColor:
                'rgba(37, 99, 235, 0.12)',

              fill: true,
              tension: 0.35,
              pointRadius: 5,
              pointHoverRadius: 7,
            },
          ],
        },

        options: {
          responsive: true,
          maintainAspectRatio: false,

          scales: {
            y: {
              beginAtZero: true,

              ticks: {
                precision: 0,
              },
            },
          },

          plugins: {
            legend: {
              display: false,
            },
          },
        },
      },
    )
  }
}

onMounted(() => {
  loadDashboard()
})

onBeforeUnmount(() => {
  destroyCharts()
})
</script>

<template>
  <main class="dashboard-page">
    <header class="page-header">
      <div>
        <p class="eyebrow">
          PILOTAGE RH
        </p>

        <h1>
          Tableau de bord
        </h1>

        <p class="subtitle">
          Suivez les candidatures,
          les stagiaires et leur
          évolution en un coup d'œil.
        </p>
      </div>
    </header>

    <p
      v-if="loading"
      class="state-card"
    >
      Chargement des statistiques...
    </p>

    <p
      v-else-if="errorMessage"
      class="state-card error"
    >
      {{ errorMessage }}
    </p>

    <template v-else>
      <section class="kpi-grid">
        <article class="kpi-card">
          <span>
            Candidatures
          </span>

          <strong>
            {{
              dashboard.totalCandidatures
            }}
          </strong>

          <p>
            Candidatures enregistrées
          </p>
        </article>

        <article class="kpi-card">
          <span>
            Stagiaires
          </span>

          <strong>
            {{
              dashboard.totalStagiaires
            }}
          </strong>

          <p>
            Stagiaires créés
          </p>
        </article>

        <article class="kpi-card">
          <span>
            Statuts
          </span>

          <strong>
            {{
              dashboard
                .candidaturesParStatut
                .length
            }}
          </strong>

          <p>
            Statuts de candidature
          </p>
        </article>

        <article class="kpi-card">
          <span>
            Départements
          </span>

          <strong>
            {{
              dashboard
                .stagiairesParDepartement
                .length
            }}
          </strong>

          <p>
            Départements représentés
          </p>
        </article>
      </section>

      <section class="charts-grid">
        <article class="chart-card">
          <div class="chart-header">
            <h2>
              Candidatures par statut
            </h2>

            <p>
              Répartition du pipeline
              de recrutement.
            </p>
          </div>

          <div
            v-if="
              dashboard
                .candidaturesParStatut
                .length > 0
            "
            class="chart-container"
          >
            <canvas
              ref="statusCanvas"
            />
          </div>

          <div
            v-else
            class="empty-chart"
          >
            Aucune candidature.
          </div>
        </article>

        <article class="chart-card">
          <div class="chart-header">
            <h2>
              Stagiaires par département
            </h2>

            <p>
              Répartition des stagiaires
              dans l'organisation.
            </p>
          </div>

          <div
            v-if="
              dashboard
                .stagiairesParDepartement
                .length > 0
            "
            class="chart-container"
          >
            <canvas
              ref="departmentCanvas"
            />
          </div>

          <div
            v-else
            class="empty-chart"
          >
            Aucun stagiaire disponible.
          </div>
        </article>

        <article
          class="
            chart-card
            trend-card
          "
        >
          <div class="chart-header">
            <h2>
              Évolution hebdomadaire
            </h2>

            <p>
              Nombre de candidatures
              reçues par semaine.
            </p>
          </div>

          <div
            v-if="
              dashboard
                .tendanceHebdomadaire
                .length > 0
            "
            class="
              chart-container
              trend-container
            "
          >
            <canvas
              ref="trendCanvas"
            />
          </div>

          <div
            v-else
            class="empty-chart"
          >
            Aucune donnée disponible.
          </div>
        </article>
      </section>
    </template>
  </main>
</template>

<style scoped>
.dashboard-page {
  width: 100%;
  max-width: 1100px;
  margin: 0 auto;
  padding: 32px 24px 70px;
  color: #111827;
}

.page-header {
  margin-bottom: 28px;
}

.eyebrow {
  margin: 0 0 10px;
  color: #2563eb;
  font-size: 13px;
  font-weight: 800;
  letter-spacing: 0.6px;
}

h1 {
  margin: 0;
  font-size: 36px;
  letter-spacing: -1px;
}

.subtitle {
  margin: 12px 0 0;
  color: #667085;
  line-height: 1.6;
}

.kpi-grid {
  display: grid;
  grid-template-columns:
    repeat(4, minmax(0, 1fr));
  gap: 16px;
  margin-bottom: 22px;
}

.kpi-card {
  padding: 20px;
  border: 1px solid #e5eaf2;
  border-radius: 16px;
  background: #ffffff;
  box-shadow:
    0 8px 28px
    rgb(15 23 42 / 5%);
}

.kpi-card span {
  display: block;
  margin-bottom: 12px;
  color: #667085;
  font-size: 13px;
  font-weight: 650;
}

.kpi-card strong {
  display: block;
  color: #101828;
  font-size: 30px;
}

.kpi-card p {
  margin: 8px 0 0;
  color: #98a2b3;
  font-size: 12px;
}

.charts-grid {
  display: grid;
  grid-template-columns:
    repeat(2, minmax(0, 1fr));
  gap: 18px;
}

.chart-card {
  min-width: 0;
  padding: 22px;
  border: 1px solid #e5eaf2;
  border-radius: 18px;
  background: #ffffff;
  box-shadow:
    0 8px 28px
    rgb(15 23 42 / 5%);
}

.trend-card {
  grid-column: 1 / -1;
}

.chart-header {
  margin-bottom: 18px;
}

.chart-header h2 {
  margin: 0;
  color: #101828;
  font-size: 18px;
}

.chart-header p {
  margin: 7px 0 0;
  color: #667085;
  font-size: 13px;
}

.chart-container {
  position: relative;
  height: 300px;
}

.trend-container {
  height: 320px;
}

.empty-chart {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 300px;
  border-radius: 12px;
  background: #f8fafc;
  color: #98a2b3;
  font-size: 14px;
}

.state-card {
  padding: 50px 20px;
  border: 1px solid #e5eaf2;
  border-radius: 16px;
  background: #ffffff;
  color: #667085;
  text-align: center;
}

.state-card.error {
  color: #b42318;
}

@media (max-width: 850px) {
  .kpi-grid {
    grid-template-columns:
      repeat(2, 1fr);
  }

  .charts-grid {
    grid-template-columns: 1fr;
  }

  .trend-card {
    grid-column: auto;
  }
}

@media (max-width: 520px) {
  .dashboard-page {
    padding-inline: 15px;
  }

  .kpi-grid {
    grid-template-columns: 1fr;
  }

  h1 {
    font-size: 30px;
  }

  .chart-container {
    height: 260px;
  }
}
</style>