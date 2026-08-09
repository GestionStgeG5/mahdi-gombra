import { createApp } from 'vue'
import { createPinia } from 'pinia'

import App from './App.vue'
import router from './router'

import {
  getApiErrorMessage,
} from './utils/apiError'

import {
  showToast,
} from './utils/alerts'

const originalFetch =
  window.fetch.bind(window)

window.fetch = async (
  input: RequestInfo | URL,
  init?: RequestInit,
): Promise<Response> => {
  try {
    const response =
      await originalFetch(
        input,
        init,
      )

    if (!response.ok) {
      const message =
        await getApiErrorMessage(
          response.clone(),
          'Une erreur est survenue.',
        )

      showToast(
        message,
        'error',
      )
    }

    return response
  } catch (error) {
    showToast(
      'Impossible de contacter le serveur.',
      'error',
    )

    throw error
  }
}

const app = createApp(App)

app.use(createPinia())
app.use(router)

app.mount('#app')