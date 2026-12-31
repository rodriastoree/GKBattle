import { getApiBaseUrl } from '../config/api'

export type HealthResponse = {
  application: 'GKBattle'
  status: 'ok'
}

const timeoutMs = 5000

function isHealthResponse(value: unknown): value is HealthResponse {
  if (typeof value !== 'object' || value === null || Array.isArray(value)) {
    return false
  }

  const response = value as Record<string, unknown>
  return response.application === 'GKBattle' && response.status === 'ok'
}

export async function getHealth(signal?: AbortSignal): Promise<HealthResponse> {
  const url = new URL('/api/health', getApiBaseUrl())
  const controller = new AbortController()
  const abort = () => controller.abort()
  const timeout = setTimeout(() => controller.abort(), timeoutMs)
  signal?.addEventListener('abort', abort, { once: true })

  if (signal?.aborted) {
    controller.abort()
  }

  try {
    const response = await fetch(url, {
      method: 'GET',
      signal: controller.signal,
    })

    if (response.status !== 200) {
      throw new Error(`La API respondió con HTTP ${response.status}.`)
    }

    if (response.headers.get('content-type')?.split(';')[0].trim().toLowerCase() !== 'application/json') {
      throw new Error('La API no devolvió contenido JSON.')
    }

    let body: unknown
    try {
      body = await response.json()
    } catch (error) {
      if (controller.signal.aborted) {
        throw error
      }
      throw new Error('La API devolvió JSON inválido.')
    }

    if (!isHealthResponse(body)) {
      throw new Error('La respuesta de salud de la API no tiene el formato esperado.')
    }

    return body
  } catch (error) {
    if (signal?.aborted) {
      throw error
    }
    if (controller.signal.aborted) {
      throw new Error('La consulta a la API excedió el tiempo de espera.')
    }
    if (error instanceof TypeError) {
      throw new Error('No se pudo comunicar con la API. Comprobá que esté iniciada y su dirección.')
    }
    throw error
  } finally {
    clearTimeout(timeout)
    signal?.removeEventListener('abort', abort)
  }
}
