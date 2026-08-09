interface ApiErrorResponse {
  message?: string
  title?: string
  detail?: string
}

export async function getApiErrorMessage(
  response: Response,
  fallback = 'Une erreur est survenue.',
): Promise<string> {
  try {
    const data =
      (await response.json()) as ApiErrorResponse

    if (data.message) {
      return data.message
    }

    if (data.detail) {
      return data.detail
    }

    if (data.title) {
      return data.title
    }
  } catch {
    // Response body is not JSON.
  }

  switch (response.status) {
    case 400:
      return 'Les données envoyées sont invalides.'

    case 401:
      return 'Votre session est invalide ou expirée.'

    case 403:
      return 'Vous n’avez pas l’autorisation d’effectuer cette action.'

    case 404:
      return 'La ressource demandée est introuvable.'

    case 500:
      return 'Une erreur interne du serveur est survenue.'

    default:
      return fallback
  }
}