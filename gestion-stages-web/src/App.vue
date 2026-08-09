<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from './stores/auth'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

const canManageOffers = computed(() => {
  return authStore.role === 'RH' || authStore.role === 'Admin'
})

const canManageInterns = computed(() => {
  return (
    authStore.role === 'Encadrant' ||
    authStore.role === 'Admin'
  )
})

const isAdmin = computed(() => {
  return authStore.role === 'Admin'
})

const showHomeContent = computed(() => {
  return route.path === '/'
})

const userInitial = computed(() => {
  return authStore.fullName?.charAt(0).toUpperCase() || 'U'
})

function disconnect() {
  authStore.logout()
  router.push('/login')
}
</script>

<template>
  <header class="app-header">
    <div class="navbar">
      <RouterLink to="/" class="brand">
        <span class="brand-icon">GS</span>

        <span class="brand-text">
          <strong>GestionStages</strong>
          <small>Portail de gestion des stages</small>
        </span>
      </RouterLink>

      
     <nav class="navigation">
      <RouterLink to="/">
        Accueil
      </RouterLink>

      <RouterLink
        v-if="canManageOffers"
        to="/dashboard"
      >
        Dashboard
      </RouterLink>

      <RouterLink
        v-if="canManageOffers"
        to="/candidatures"
      >
        Candidatures
      </RouterLink>

      <RouterLink
        v-if="canManageOffers"
        to="/rh"
      >
        Espace RH
      </RouterLink>

      <RouterLink
        v-if="isAdmin"
        to="/admin/utilisateurs"
      >
        Utilisateurs
      </RouterLink>
     </nav>
      <div class="account-area">
        <RouterLink
          v-if="!authStore.role"
          to="/login"
          class="login-button"
        >
          Connexion
        </RouterLink>

        <template v-else>
          <div class="user-avatar">
            {{ userInitial }}
          </div>

          <div class="user-information">
            <strong>
              {{ authStore.fullName }}
            </strong>

            <span>
              {{ authStore.role }}
            </span>
          </div>

          <button
            type="button"
            class="logout-button"
            @click="disconnect"
          >
            Déconnexion
          </button>
        </template>
      </div>
    </div>
  </header>

  <main
    v-if="showHomeContent"
    class="home-page"
  >
    <section class="hero">
      <div class="hero-content">
        <span class="hero-label">
          Plateforme RH
        </span>

        <h1>
          Gestion centralisée des stages
        </h1>

        <p>
          Gérez les candidatures, les stagiaires,
          les affectations et le suivi administratif
          depuis une seule plateforme.
        </p>

        <RouterLink
          v-if="!authStore.role"
          to="/login"
          class="primary-action"
        >
          Se connecter
        </RouterLink>

        <RouterLink
          v-else-if="canManageOffers"
          to="/candidatures"
          class="primary-action"
        >
          Voir les candidatures
        </RouterLink>
      </div>

      <div class="hero-visual">
        <div class="visual-icon">
          GS
        </div>

        <strong>GestionStages</strong>

        <span>
          Simple, rapide et centralisé
        </span>
      </div>
    </section>

    <section class="features">
      <article class="feature-card">
        <span class="feature-number">01</span>

        <h2>Offres de stage</h2>

        <p>
          Consultez les offres disponibles et
          gérez leur publication.
        </p>
      </article>

      <article
        v-if="canManageOffers"
        class="feature-card"
      >
        <span class="feature-number">02</span>

        <h2>Candidatures</h2>

        <p>
          Analysez les candidatures et créez les
          dossiers des stagiaires acceptés.
        </p>
      </article>

      <article
        v-if="canManageInterns"
        class="feature-card"
      >
        <span class="feature-number">03</span>

        <h2>Suivi des stagiaires</h2>

        <p>
          Suivez les périodes, les encadrants et
          les informations administratives.
        </p>
      </article>

      <article
        v-if="isAdmin"
        class="feature-card"
      >
        <span class="feature-number">04</span>

        <h2>Administration</h2>

        <p>
          Gérez les utilisateurs, les rôles et les
          paramètres de la plateforme.
        </p>
      </article>
    </section>
  </main>

  <RouterView />
</template>

<style scoped>
:global(*) {
  box-sizing: border-box;
}

:global(body) {
  margin: 0;
  min-width: 320px;
  background: #f7f9fc;
  color: #172033;
  font-family:
    Inter,
    -apple-system,
    BlinkMacSystemFont,
    'Segoe UI',
    sans-serif;
}

:global(#app) {
  min-height: 100vh;
}

.app-header {
  position: sticky;
  z-index: 100;
  top: 0;
  width: 100%;
  border-bottom: 1px solid #e4e9f1;
  background: rgb(255 255 255 / 94%);
  box-shadow: 0 4px 18px rgb(15 23 42 / 5%);
  backdrop-filter: blur(14px);
}

.navbar {
  display: flex;
  align-items: center;
  width: 100%;
  max-width: 1240px;
  min-height: 74px;
  margin: 0 auto;
  padding: 0 24px;
  gap: 34px;
}

.brand {
  display: flex;
  align-items: center;
  flex-shrink: 0;
  gap: 12px;
  color: #172033;
  text-decoration: none;
}

.brand-icon {
  display: grid;
  place-items: center;
  width: 42px;
  height: 42px;
  border-radius: 12px;
  background: linear-gradient(
    135deg,
    #2563eb,
    #1d4ed8
  );
  box-shadow: 0 7px 16px rgb(37 99 235 / 24%);
  color: #ffffff;
  font-size: 14px;
  font-weight: 800;
}

.brand-text {
  display: flex;
  flex-direction: column;
}

.brand-text strong {
  font-size: 16px;
  line-height: 1.2;
}

.brand-text small {
  margin-top: 3px;
  color: #667085;
  font-size: 11px;
}

.navigation {
  display: flex;
  align-items: center;
  flex: 1;
  gap: 6px;
}

.navigation a {
  padding: 10px 13px;
  border-radius: 9px;
  color: #475467;
  font-size: 14px;
  font-weight: 600;
  text-decoration: none;
  transition:
    color 0.2s ease,
    background 0.2s ease;
}

.navigation a:hover {
  background: #eff6ff;
  color: #1d4ed8;
}

.navigation a.router-link-active {
  background: #eff6ff;
  color: #1d4ed8;
}

.account-area {
  display: flex;
  align-items: center;
  flex-shrink: 0;
  gap: 11px;
}

.user-avatar {
  display: grid;
  place-items: center;
  width: 38px;
  height: 38px;
  border-radius: 50%;
  background: #dbeafe;
  color: #1d4ed8;
  font-size: 14px;
  font-weight: 800;
}

.user-information {
  display: flex;
  flex-direction: column;
  min-width: 90px;
}

.user-information strong {
  max-width: 150px;
  overflow: hidden;
  font-size: 13px;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.user-information span {
  margin-top: 3px;
  color: #667085;
  font-size: 12px;
}

.login-button,
.logout-button {
  min-height: 40px;
  padding: 9px 16px;
  border-radius: 9px;
  font-size: 13px;
  font-weight: 650;
  text-decoration: none;
  cursor: pointer;
}

.login-button {
  border: 1px solid #2563eb;
  background: #2563eb;
  color: #ffffff;
  box-shadow: 0 5px 12px rgb(37 99 235 / 20%);
}

.logout-button {
  border: 1px solid #d5dce7;
  background: #ffffff;
  color: #344054;
  box-shadow: none;
}

.logout-button:hover {
  border-color: #fca5a5;
  background: #fef2f2;
  color: #b42318;
}

.home-page {
  width: 100%;
  max-width: 1240px;
  margin: 0 auto;
  padding: 54px 24px 70px;
}

.hero {
  display: grid;
  grid-template-columns: 1.4fr 0.7fr;
  align-items: center;
  min-height: 370px;
  overflow: hidden;
  border-radius: 26px;
  background:
    radial-gradient(
      circle at 85% 20%,
      rgb(96 165 250 / 35%),
      transparent 35%
    ),
    linear-gradient(
      135deg,
      #172554,
      #1d4ed8
    );
  box-shadow: 0 24px 55px rgb(30 64 175 / 18%);
}

.hero-content {
  padding: 58px;
  color: #ffffff;
}

.hero-label {
  display: inline-block;
  padding: 7px 12px;
  border: 1px solid rgb(255 255 255 / 25%);
  border-radius: 999px;
  background: rgb(255 255 255 / 12%);
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 0.8px;
  text-transform: uppercase;
}

.hero h1 {
  max-width: 650px;
  margin: 22px 0 16px;
  color: #ffffff;
  font-size: clamp(36px, 5vw, 56px);
  line-height: 1.08;
  letter-spacing: -1.5px;
}

.hero p {
  max-width: 620px;
  margin: 0 0 30px;
  color: #dbeafe;
  font-size: 17px;
  line-height: 1.7;
}

.primary-action {
  display: inline-flex;
  align-items: center;
  min-height: 46px;
  padding: 12px 20px;
  border-radius: 10px;
  background: #ffffff;
  color: #1d4ed8;
  font-weight: 700;
  text-decoration: none;
  box-shadow: 0 8px 18px rgb(15 23 42 / 18%);
}

.hero-visual {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-direction: column;
  height: 100%;
  min-height: 300px;
  color: #ffffff;
  text-align: center;
}

.visual-icon {
  display: grid;
  place-items: center;
  width: 110px;
  height: 110px;
  margin-bottom: 22px;
  border: 1px solid rgb(255 255 255 / 35%);
  border-radius: 28px;
  background: rgb(255 255 255 / 15%);
  box-shadow: 0 22px 40px rgb(15 23 42 / 18%);
  font-size: 30px;
  font-weight: 850;
  backdrop-filter: blur(8px);
}

.hero-visual strong {
  font-size: 22px;
}

.hero-visual span {
  margin-top: 8px;
  color: #bfdbfe;
  font-size: 14px;
}

.features {
  display: grid;
  grid-template-columns:
    repeat(auto-fit, minmax(220px, 1fr));
  gap: 20px;
  margin-top: 30px;
}

.feature-card {
  position: relative;
  min-height: 190px;
  padding: 26px;
  overflow: hidden;
  border: 1px solid #e3e8f0;
  border-radius: 17px;
  background: #ffffff;
  box-shadow: 0 10px 28px rgb(15 23 42 / 6%);
}

.feature-number {
  display: block;
  margin-bottom: 26px;
  color: #2563eb;
  font-size: 13px;
  font-weight: 800;
}

.feature-card h2 {
  margin: 0 0 10px;
  color: #172033;
  font-size: 19px;
}

.feature-card p {
  margin: 0;
  color: #667085;
  font-size: 14px;
  line-height: 1.65;
}

@media (max-width: 900px) {
  .navbar {
    flex-wrap: wrap;
    padding-block: 14px;
    gap: 14px;
  }

  .navigation {
    order: 3;
    width: 100%;
    overflow-x: auto;
  }

  .account-area {
    margin-left: auto;
  }

  .hero {
    grid-template-columns: 1fr;
  }

  .hero-content {
    padding: 42px 30px;
  }

  .hero-visual {
    display: none;
  }
}

@media (max-width: 600px) {
  .navbar {
    padding-inline: 16px;
  }

  .brand-text small,
  .user-information {
    display: none;
  }

  .logout-button {
    padding-inline: 12px;
  }

  .home-page {
    padding: 30px 16px 50px;
  }

  .hero {
    border-radius: 18px;
  }

  .hero-content {
    padding: 34px 24px;
  }

  .hero h1 {
    font-size: 34px;
  }
}
</style>