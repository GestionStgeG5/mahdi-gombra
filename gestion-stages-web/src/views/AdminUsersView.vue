<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useAuthStore, type UserRole } from '../stores/auth'
import { API_URL as BASE_API_URL } from '../config/api'

interface AdminUser {
  id: number
  fullName: string
  email: string
  role: UserRole
  isActive: boolean
}

interface UserForm {
  fullName: string
  email: string
  role: UserRole
  password: string
  isActive: boolean
}

const API_URL = `${BASE_API_URL}/admin/utilisateurs`

const authStore = useAuthStore()

const users = ref<AdminUser[]>([])
const search = ref('')

const loading = ref(false)
const saving = ref(false)

const errorMessage = ref('')
const successMessage = ref('')

const showUserModal = ref(false)
const showDeleteModal = ref(false)
const showPasswordModal = ref(false)

const editingUserId = ref<number | null>(null)
const selectedUser = ref<AdminUser | null>(null)

const newPassword = ref('')

const form = ref<UserForm>({
  fullName: '',
  email: '',
  role: 'RH',
  password: '',
  isActive: true,
})

const isEditing = computed(
  () => editingUserId.value !== null,
)

function authorizationHeaders() {
  return {
    Authorization: `Bearer ${authStore.token}`,
  }
}

async function getErrorMessage(
  response: Response,
): Promise<string> {
  try {
    const data = await response.json()

    return (
      data.message ||
      'Une erreur est survenue.'
    )
  } catch {
    return 'Une erreur est survenue.'
  }
}

async function loadUsers() {
  loading.value = true
  errorMessage.value = ''

  try {
    const query = search.value.trim()

    const url = query
      ? `${API_URL}?search=${encodeURIComponent(query)}`
      : API_URL

    const response = await fetch(url, {
      headers: authorizationHeaders(),
    })

    if (!response.ok) {
      throw new Error(
        await getErrorMessage(response),
      )
    }

    users.value =
      (await response.json()) as AdminUser[]
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Impossible de charger les utilisateurs.'
  } finally {
    loading.value = false
  }
}

function resetMessages() {
  errorMessage.value = ''
  successMessage.value = ''
}

function resetForm() {
  form.value = {
    fullName: '',
    email: '',
    role: 'RH',
    password: '',
    isActive: true,
  }

  editingUserId.value = null
}

function openCreateModal() {
  resetMessages()
  resetForm()
  showUserModal.value = true
}

function openEditModal(user: AdminUser) {
  resetMessages()

  editingUserId.value = user.id

  form.value = {
    fullName: user.fullName,
    email: user.email,
    role: user.role,
    password: '',
    isActive: user.isActive,
  }

  showUserModal.value = true
}

function closeUserModal() {
  showUserModal.value = false
  resetForm()
}

async function saveUser() {
  resetMessages()

  if (
    !form.value.fullName.trim() ||
    !form.value.email.trim()
  ) {
    errorMessage.value =
      'Le nom et l’adresse email sont obligatoires.'

    return
  }

  if (
    !isEditing.value &&
    form.value.password &&
    form.value.password.length < 8
  ) {
    errorMessage.value =
      'Le mot de passe doit contenir au moins 8 caractères.'

    return
  }

  saving.value = true

  try {
    const response = await fetch(
      isEditing.value
        ? `${API_URL}/${editingUserId.value}`
        : API_URL,
      {
        method: isEditing.value
          ? 'PUT'
          : 'POST',

        headers: {
          ...authorizationHeaders(),
          'Content-Type': 'application/json',
        },

        body: JSON.stringify(
          isEditing.value
            ? {
                fullName: form.value.fullName.trim(),
                email: form.value.email.trim(),
                role: form.value.role,
                isActive: form.value.isActive,
              }
            : {
                fullName: form.value.fullName.trim(),
                email: form.value.email.trim(),
                role: form.value.role,
                password:
                  form.value.password.trim() || null,
              },
        ),
      },
    )

    if (!response.ok) {
      throw new Error(
        await getErrorMessage(response),
      )
    }

    const data = await response.json()

    successMessage.value = isEditing.value
      ? 'Utilisateur modifié avec succès.'
      : `Utilisateur créé avec succès. Mot de passe temporaire : ${
          data.temporaryPassword
        }`

    closeUserModal()
    await loadUsers()
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Impossible d’enregistrer l’utilisateur.'
  } finally {
    saving.value = false
  }
}

async function toggleStatus(user: AdminUser) {
  resetMessages()

  try {
    const response = await fetch(
      `${API_URL}/${user.id}/statut`,
      {
        method: 'PATCH',
        headers: authorizationHeaders(),
      },
    )

    if (!response.ok) {
      throw new Error(
        await getErrorMessage(response),
      )
    }

    successMessage.value = user.isActive
      ? 'Compte désactivé avec succès.'
      : 'Compte activé avec succès.'

    await loadUsers()
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Impossible de modifier le statut.'
  }
}

function openDeleteModal(user: AdminUser) {
  resetMessages()
  selectedUser.value = user
  showDeleteModal.value = true
}

function closeDeleteModal() {
  selectedUser.value = null
  showDeleteModal.value = false
}

async function deleteUser() {
  if (!selectedUser.value) {
    return
  }

  saving.value = true
  resetMessages()

  try {
    const response = await fetch(
      `${API_URL}/${selectedUser.value.id}`,
      {
        method: 'DELETE',
        headers: authorizationHeaders(),
      },
    )

    if (!response.ok) {
      throw new Error(
        await getErrorMessage(response),
      )
    }

    successMessage.value =
      'Utilisateur supprimé avec succès.'

    closeDeleteModal()
    await loadUsers()
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Impossible de supprimer l’utilisateur.'
  } finally {
    saving.value = false
  }
}

function openPasswordModal(user: AdminUser) {
  resetMessages()
  selectedUser.value = user
  newPassword.value = ''
  showPasswordModal.value = true
}

function closePasswordModal() {
  selectedUser.value = null
  newPassword.value = ''
  showPasswordModal.value = false
}

async function resetPassword() {
  if (!selectedUser.value) {
    return
  }

  if (newPassword.value.length < 8) {
    errorMessage.value =
      'Le mot de passe doit contenir au moins 8 caractères.'

    return
  }

  saving.value = true
  resetMessages()

  try {
    const response = await fetch(
      `${API_URL}/${selectedUser.value.id}/reset-password`,
      {
        method: 'PUT',

        headers: {
          ...authorizationHeaders(),
          'Content-Type': 'application/json',
        },

        body: JSON.stringify({
          newPassword: newPassword.value,
        }),
      },
    )

    if (!response.ok) {
      throw new Error(
        await getErrorMessage(response),
      )
    }

    successMessage.value =
      'Mot de passe réinitialisé avec succès.'

    closePasswordModal()
  } catch (error) {
    errorMessage.value =
      error instanceof Error
        ? error.message
        : 'Impossible de réinitialiser le mot de passe.'
  } finally {
    saving.value = false
  }
}

onMounted(loadUsers)
</script>

<template>
  <div class="admin-page">
    <header class="page-header">
      <div>
        <p class="eyebrow">
          Administration
        </p>

        <h1>
          Gestion des utilisateurs
        </h1>

        <p class="subtitle">
          Gérez les comptes, les rôles et les accès
          à la plateforme.
        </p>
      </div>

      <button
        class="primary-button"
        type="button"
        @click="openCreateModal"
      >
        + Ajouter un utilisateur
      </button>
    </header>

    <div
      v-if="successMessage"
      class="message success"
    >
      {{ successMessage }}
    </div>

    <div
      v-if="errorMessage"
      class="message error"
    >
      {{ errorMessage }}
    </div>

    <section class="users-card">
      <div class="toolbar">
        <div class="search-wrapper">
          <input
            v-model="search"
            type="search"
            placeholder="Rechercher par nom ou email..."
            @keyup.enter="loadUsers"
          />

          <button
            type="button"
            class="search-button"
            @click="loadUsers"
          >
            Rechercher
          </button>
        </div>

        <span class="user-count">
          {{ users.length }} utilisateur(s)
        </span>
      </div>

      <div
        v-if="loading"
        class="loading-state"
      >
        Chargement des utilisateurs...
      </div>

      <div
        v-else-if="users.length === 0"
        class="empty-state"
      >
        Aucun utilisateur trouvé.
      </div>

      <div
        v-else
        class="table-wrapper"
      >
        <table>
          <thead>
            <tr>
              <th>Utilisateur</th>
              <th>Email</th>
              <th>Rôle</th>
              <th>Statut</th>
              <th class="actions-header">
                Actions
              </th>
            </tr>
          </thead>

          <tbody>
            <tr
              v-for="user in users"
              :key="user.id"
            >
              <td>
                <div class="user-cell">
                  <div class="avatar">
                    {{
                      user.fullName
                        .charAt(0)
                        .toUpperCase()
                    }}
                  </div>

                  <div>
                    <strong>
                      {{ user.fullName }}
                    </strong>

                    <small>
                      ID : {{ user.id }}
                    </small>
                  </div>
                </div>
              </td>

              <td>
                {{ user.email }}
              </td>

              <td>
                <span
                  class="role-badge"
                  :class="user.role.toLowerCase()"
                >
                  {{ user.role }}
                </span>
              </td>

              <td>
                <span
                  class="status-badge"
                  :class="{
                    active: user.isActive,
                    inactive: !user.isActive,
                  }"
                >
                  {{
                    user.isActive
                      ? 'Actif'
                      : 'Désactivé'
                  }}
                </span>
              </td>

              <td>
                <div class="actions">
                  <button
                    type="button"
                    class="action-button edit"
                    @click="openEditModal(user)"
                  >
                    Modifier
                  </button>

                  <button
                    type="button"
                    class="action-button password"
                    @click="openPasswordModal(user)"
                  >
                    Mot de passe
                  </button>

                  <button
                    type="button"
                    class="action-button status"
                    @click="toggleStatus(user)"
                  >
                    {{
                      user.isActive
                        ? 'Désactiver'
                        : 'Activer'
                    }}
                  </button>

                  <button
                    type="button"
                    class="action-button delete"
                    @click="openDeleteModal(user)"
                  >
                    Supprimer
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </section>

    <div
      v-if="showUserModal"
      class="modal-overlay"
      @click.self="closeUserModal"
    >
      <div class="modal">
        <div class="modal-header">
          <div>
            <p class="eyebrow">
              Utilisateur
            </p>

            <h2>
              {{
                isEditing
                  ? 'Modifier l’utilisateur'
                  : 'Ajouter un utilisateur'
              }}
            </h2>
          </div>

          <button
            type="button"
            class="close-button"
            @click="closeUserModal"
          >
            ×
          </button>
        </div>

        <form
          class="user-form"
          @submit.prevent="saveUser"
        >
          <label>
            Nom complet

            <input
              v-model="form.fullName"
              type="text"
              required
              minlength="2"
              placeholder="Nom complet"
            />
          </label>

          <label>
            Adresse email

            <input
              v-model="form.email"
              type="email"
              required
              placeholder="utilisateur@example.com"
            />
          </label>

          <label>
            Rôle

            <select
              v-model="form.role"
              required
            >
              <option value="Admin">
                Admin
              </option>

              <option value="RH">
                RH
              </option>

              <option value="Encadrant">
                Encadrant
              </option>
            </select>
          </label>

          <label v-if="!isEditing">
            Mot de passe

            <input
              v-model="form.password"
              type="password"
              minlength="8"
              placeholder="Laisser vide pour un mot de passe temporaire"
            />

            <small>
              Mot de passe temporaire par défaut :
              ChangeMe123!
            </small>
          </label>

          <label
            v-if="isEditing"
            class="checkbox-label"
          >
            <input
              v-model="form.isActive"
              type="checkbox"
            />

            Compte actif
          </label>

          <div class="modal-actions">
            <button
              type="button"
              class="secondary-button"
              @click="closeUserModal"
            >
              Annuler
            </button>

            <button
              type="submit"
              class="primary-button"
              :disabled="saving"
            >
              {{
                saving
                  ? 'Enregistrement...'
                  : 'Enregistrer'
              }}
            </button>
          </div>
        </form>
      </div>
    </div>

    <div
      v-if="showDeleteModal"
      class="modal-overlay"
      @click.self="closeDeleteModal"
    >
      <div class="modal small-modal">
        <h2>
          Confirmer la suppression
        </h2>

        <p>
          Voulez-vous vraiment supprimer
          <strong>
            {{ selectedUser?.fullName }}
          </strong>
          ?
        </p>

        <p class="warning-text">
          Cette action est irréversible.
        </p>

        <div class="modal-actions">
          <button
            type="button"
            class="secondary-button"
            @click="closeDeleteModal"
          >
            Annuler
          </button>

          <button
            type="button"
            class="danger-button"
            :disabled="saving"
            @click="deleteUser"
          >
            {{
              saving
                ? 'Suppression...'
                : 'Supprimer'
            }}
          </button>
        </div>
      </div>
    </div>

    <div
      v-if="showPasswordModal"
      class="modal-overlay"
      @click.self="closePasswordModal"
    >
      <div class="modal small-modal">
        <h2>
          Réinitialiser le mot de passe
        </h2>

        <p>
          Utilisateur :
          <strong>
            {{ selectedUser?.fullName }}
          </strong>
        </p>

        <label>
          Nouveau mot de passe

          <input
            v-model="newPassword"
            type="password"
            minlength="8"
            placeholder="Minimum 8 caractères"
          />
        </label>

        <div class="modal-actions">
          <button
            type="button"
            class="secondary-button"
            @click="closePasswordModal"
          >
            Annuler
          </button>

          <button
            type="button"
            class="primary-button"
            :disabled="saving"
            @click="resetPassword"
          >
            {{
              saving
                ? 'Réinitialisation...'
                : 'Réinitialiser'
            }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.admin-page {
  width: min(1180px, calc(100% - 40px));
  margin: 36px auto 70px;
}

.page-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 24px;
  margin-bottom: 26px;
}

.eyebrow {
  margin: 0 0 7px;
  color: #2563eb;
  font-size: 13px;
  font-weight: 800;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

h1,
h2,
p {
  margin-top: 0;
}

h1 {
  margin-bottom: 9px;
  color: #0f172a;
  font-size: clamp(28px, 4vw, 38px);
}

.subtitle {
  margin-bottom: 0;
  color: #64748b;
}

.users-card {
  overflow: hidden;
  border: 1px solid #e2e8f0;
  border-radius: 18px;
  background: white;
  box-shadow: 0 12px 35px rgb(15 23 42 / 7%);
}

.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 18px;
  padding: 20px;
  border-bottom: 1px solid #e2e8f0;
}

.search-wrapper {
  display: flex;
  width: min(100%, 560px);
}

.search-wrapper input {
  flex: 1;
  border-radius: 10px 0 0 10px;
}

.search-button {
  border: 0;
  border-radius: 0 10px 10px 0;
  padding: 0 19px;
  background: #0f172a;
  color: white;
  cursor: pointer;
}

.user-count {
  color: #64748b;
  font-size: 14px;
  font-weight: 700;
}

.table-wrapper {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th,
td {
  padding: 17px 18px;
  border-bottom: 1px solid #edf2f7;
  text-align: left;
  vertical-align: middle;
}

th {
  background: #f8fafc;
  color: #475569;
  font-size: 12px;
  letter-spacing: 0.05em;
  text-transform: uppercase;
}

tbody tr:hover {
  background: #f8fafc;
}

.user-cell {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 190px;
}

.user-cell small {
  display: block;
  margin-top: 3px;
  color: #94a3b8;
}

.avatar {
  display: grid;
  width: 42px;
  height: 42px;
  flex: 0 0 auto;
  place-items: center;
  border-radius: 12px;
  background: #dbeafe;
  color: #1d4ed8;
  font-weight: 800;
}

.role-badge,
.status-badge {
  display: inline-flex;
  align-items: center;
  border-radius: 999px;
  padding: 6px 11px;
  font-size: 12px;
  font-weight: 800;
}

.role-badge.admin {
  background: #ede9fe;
  color: #6d28d9;
}

.role-badge.rh {
  background: #dbeafe;
  color: #1d4ed8;
}

.role-badge.encadrant {
  background: #fef3c7;
  color: #92400e;
}

.status-badge.active {
  background: #dcfce7;
  color: #15803d;
}

.status-badge.inactive {
  background: #fee2e2;
  color: #b91c1c;
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: 7px;
  min-width: 320px;
}

.action-button {
  border: 1px solid transparent;
  border-radius: 8px;
  padding: 7px 10px;
  font-size: 12px;
  font-weight: 700;
  cursor: pointer;
}

.action-button.edit {
  background: #dbeafe;
  color: #1d4ed8;
}

.action-button.password {
  background: #f1f5f9;
  color: #334155;
}

.action-button.status {
  background: #fef3c7;
  color: #92400e;
}

.action-button.delete {
  background: #fee2e2;
  color: #b91c1c;
}

.primary-button,
.secondary-button,
.danger-button {
  border: 0;
  border-radius: 10px;
  padding: 11px 17px;
  font-weight: 800;
  cursor: pointer;
}

.primary-button {
  background: #2563eb;
  color: white;
}

.secondary-button {
  background: #e2e8f0;
  color: #334155;
}

.danger-button {
  background: #dc2626;
  color: white;
}

button:disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.message {
  margin-bottom: 18px;
  border-radius: 11px;
  padding: 13px 16px;
  font-weight: 700;
}

.message.success {
  background: #dcfce7;
  color: #166534;
}

.message.error {
  background: #fee2e2;
  color: #991b1b;
}

.loading-state,
.empty-state {
  padding: 50px 20px;
  color: #64748b;
  text-align: center;
}

.modal-overlay {
  position: fixed;
  z-index: 1000;
  inset: 0;
  display: grid;
  place-items: center;
  padding: 22px;
  background: rgb(15 23 42 / 55%);
}

.modal {
  width: min(100%, 560px);
  max-height: 90vh;
  overflow-y: auto;
  border-radius: 18px;
  padding: 25px;
  background: white;
  box-shadow: 0 28px 80px rgb(15 23 42 / 28%);
}

.small-modal {
  width: min(100%, 450px);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  gap: 20px;
  margin-bottom: 22px;
}

.close-button {
  width: 37px;
  height: 37px;
  border: 0;
  border-radius: 9px;
  background: #f1f5f9;
  color: #334155;
  font-size: 24px;
  cursor: pointer;
}

.user-form {
  display: grid;
  gap: 17px;
}

label {
  display: grid;
  gap: 7px;
  color: #334155;
  font-size: 14px;
  font-weight: 800;
}

input,
select {
  width: 100%;
  box-sizing: border-box;
  border: 1px solid #cbd5e1;
  border-radius: 10px;
  padding: 11px 13px;
  background: white;
  color: #0f172a;
  font: inherit;
  outline: none;
}

input:focus,
select:focus {
  border-color: #2563eb;
  box-shadow: 0 0 0 3px rgb(37 99 235 / 12%);
}

label small {
  color: #64748b;
  font-weight: 500;
}

.checkbox-label {
  display: flex;
  align-items: center;
  gap: 9px;
}

.checkbox-label input {
  width: auto;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 20px;
}

.warning-text {
  color: #b91c1c;
  font-weight: 800;
}

@media (max-width: 760px) {
  .admin-page {
    width: min(100% - 24px, 1180px);
    margin-top: 22px;
  }

  .page-header,
  .toolbar {
    align-items: stretch;
    flex-direction: column;
  }

  .search-wrapper {
    width: 100%;
  }

  .primary-button {
    width: 100%;
  }

  .modal-actions .primary-button,
  .modal-actions .secondary-button,
  .modal-actions .danger-button {
    width: auto;
  }
}
</style>