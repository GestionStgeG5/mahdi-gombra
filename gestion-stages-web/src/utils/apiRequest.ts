import { getApiErrorMessage } from './apiError'

export async function apiRequest(
  url: string,
  options: RequestInit = {},
  fallbackMessage = 'Une erreur est survenue.',
): Promise<Response> {
  try {
    const response = await fetch(
      url,
      options,
    )

    if (!response.ok) {
      const message =
        await getApiErrorMessage(
          response,
          fallbackMessage,
        )

      throw new Error(message)
    }

    return response
  } catch (error) {
    if (error instanceof Error) {
      if (
        error.message ===
        'Failed to fetch'
      ) {
        throw new Error(
          'Impossible de contacter le serveur.',
        )
      }

      throw error
    }

    throw new Error(
      fallbackMessage,
    )
  }
}