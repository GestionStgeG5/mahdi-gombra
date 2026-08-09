<template>
  <section class="page-shell">
    <div class="page-container">
      <div class="hero-card">
        <div class="hero-content">
          <p class="eyebrow">ESPACE RH</p>
          <h1 class="page-title">Gestion RH</h1>
          <p class="page-subtitle">
            Accédez rapidement aux candidatures, au suivi des stagiaires et aux outils de gestion.
          </p>

          <div class="hero-actions">
            <RouterLink to="/candidatures" class="primary-btn">
              Voir les candidatures
            </RouterLink>
            <RouterLink to="/" class="secondary-btn">
              Retour à l’accueil
            </RouterLink>
          </div>
        </div>

        <div class="hero-badge">
          <span class="hero-badge-title">Espace métier</span>
          <strong>RH</strong>
        </div>
      </div>

      <div class="cards-grid">
        <RouterLink to="/candidatures" class="feature-card">
          <div class="feature-icon blue">📄</div>
          <h3>Gestion des candidatures</h3>
          <p>
            Consultez les profils, suivez les statuts et créez un dossier stagiaire
            à partir des candidatures acceptées.
          </p>
          <span class="card-link">Accéder →</span>
        </RouterLink>

        <RouterLink to="/stagiaires/1" class="feature-card">
          <div class="feature-icon green">🧑‍🎓</div>
          <h3>Suivi des stagiaires</h3>
          <p>
            Gérez les affectations, les informations administratives et les documents
            liés aux stagiaires.
          </p>
          <span class="card-link">Accéder →</span>
        </RouterLink>

        <RouterLink to="/admin/utilisateurs" class="feature-card">
          <div class="feature-icon purple">👥</div>
          <h3>Administration utilisateurs</h3>
          <p>
            Gérez les comptes, les rôles et les accès à la plateforme depuis
            l’espace d’administration.
          </p>
          <span class="card-link">Accéder →</span>
        </RouterLink>
      </div>

      <div class="info-panel">
        <div class="info-left">
          <h2>Vue d’ensemble</h2>
          <p>
            Cet espace centralise les principales actions RH de la plateforme
            pour simplifier le suivi du recrutement et de la gestion des stages.
          </p>
        </div>

        <div class="info-list">
          <div class="mini-stat">
            <span class="mini-dot blue"></span>
            <span>Suivi des candidatures</span>
          </div>
          <div class="mini-stat">
            <span class="mini-dot green"></span>
            <span>Création de dossiers stagiaires</span>
          </div>
          <div class="mini-stat">
            <span class="mini-dot purple"></span>
            <span>Accès rapide aux modules RH</span>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
// No script needed for now
</script>

<style scoped>
.page-shell {
  min-height: calc(100vh - 80px);
  background: #f5f7fb;
  padding: 32px 20px 48px;
}

.page-container {
  max-width: 1180px;
  margin: 0 auto;
}

.hero-card {
  background: linear-gradient(135deg, #ffffff 0%, #f4f8ff 100%);
  border: 1px solid #e4ebf7;
  border-radius: 28px;
  padding: 32px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 24px;
  box-shadow: 0 14px 36px rgba(15, 34, 71, 0.07);
  margin-bottom: 26px;
}

.hero-content {
  max-width: 720px;
}

.eyebrow {
  margin: 0 0 10px;
  color: #2f66f3;
  font-size: 13px;
  font-weight: 800;
  letter-spacing: 1px;
}

.page-title {
  margin: 0;
  color: #0f2247;
  font-size: 46px;
  font-weight: 800;
}

.page-subtitle {
  margin: 12px 0 0;
  color: #6a7890;
  font-size: 18px;
  line-height: 1.6;
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 14px;
  margin-top: 24px;
}

.primary-btn,
.secondary-btn {
  text-decoration: none;
  border-radius: 14px;
  padding: 13px 20px;
  font-weight: 800;
  font-size: 14px;
  transition: 0.2s ease;
}

.primary-btn {
  background: linear-gradient(135deg, #2f66f3, #2455d7);
  color: #fff;
  box-shadow: 0 10px 24px rgba(47, 102, 243, 0.22);
}

.secondary-btn {
  background: #fff;
  color: #26477d;
  border: 1px solid #d7e0f0;
}

.hero-badge {
  min-width: 180px;
  padding: 26px;
  border-radius: 22px;
  background: linear-gradient(135deg, #2f66f3, #173d9f);
  color: #fff;
  text-align: center;
  box-shadow: 0 18px 34px rgba(47, 102, 243, 0.28);
}

.hero-badge-title {
  display: block;
  font-size: 13px;
  opacity: 0.9;
  margin-bottom: 8px;
  letter-spacing: 1px;
  text-transform: uppercase;
}

.hero-badge strong {
  font-size: 38px;
  font-weight: 800;
}

.cards-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(290px, 1fr));
  gap: 20px;
  margin-bottom: 26px;
}

.feature-card {
  text-decoration: none;
  background: #fff;
  border: 1px solid #e6ebf5;
  border-radius: 24px;
  padding: 24px;
  box-shadow: 0 10px 28px rgba(15, 34, 71, 0.06);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.feature-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 16px 36px rgba(15, 34, 71, 0.1);
}

.feature-icon {
  width: 56px;
  height: 56px;
  border-radius: 18px;
  display: grid;
  place-items: center;
  font-size: 26px;
  margin-bottom: 16px;
}

.feature-icon.blue {
  background: #e7efff;
}

.feature-icon.green {
  background: #e5f8eb;
}

.feature-icon.purple {
  background: #efe9ff;
}

.feature-card h3 {
  margin: 0 0 10px;
  color: #12264b;
  font-size: 22px;
  font-weight: 800;
}

.feature-card p {
  margin: 0;
  color: #6f7c92;
  line-height: 1.6;
  font-size: 15px;
}

.card-link {
  display: inline-block;
  margin-top: 18px;
  color: #2f66f3;
  font-weight: 800;
}

.info-panel {
  background: #fff;
  border: 1px solid #e6ebf5;
  border-radius: 24px;
  padding: 26px;
  box-shadow: 0 10px 28px rgba(15, 34, 71, 0.05);
  display: flex;
  justify-content: space-between;
  gap: 24px;
  flex-wrap: wrap;
}

.info-left {
  max-width: 700px;
}

.info-left h2 {
  margin: 0 0 10px;
  color: #102448;
  font-size: 28px;
  font-weight: 800;
}

.info-left p {
  margin: 0;
  color: #6c7890;
  line-height: 1.7;
}

.info-list {
  display: grid;
  gap: 14px;
  min-width: 280px;
}

.mini-stat {
  display: flex;
  align-items: center;
  gap: 10px;
  color: #223454;
  font-weight: 700;
  background: #f8faff;
  border: 1px solid #e9eef8;
  border-radius: 14px;
  padding: 12px 14px;
}

.mini-dot {
  width: 12px;
  height: 12px;
  border-radius: 999px;
  display: inline-block;
}

.mini-dot.blue {
  background: #2f66f3;
}

.mini-dot.green {
  background: #2fb36d;
}

.mini-dot.purple {
  background: #7b5cff;
}

@media (max-width: 900px) {
  .hero-card {
    flex-direction: column;
    align-items: flex-start;
  }

  .page-title {
    font-size: 38px;
  }

  .hero-badge {
    width: 100%;
  }
}
</style>