export function getApiBaseUrl(): URL {
  const configured = import.meta.env.VITE_API_BASE_URL?.trim()

  if (!configured) {
    throw new Error('Falta configurar VITE_API_BASE_URL para conectar con la API.')
  }

  let url: URL
  try {
    url = new URL(configured)
  } catch {
    throw new Error('VITE_API_BASE_URL debe ser una dirección HTTP o HTTPS válida.')
  }

  if (
    !['http:', 'https:'].includes(url.protocol) ||
    !url.hostname ||
    url.username ||
    url.password ||
    url.pathname !== '/' ||
    url.search ||
    url.hash
  ) {
    throw new Error('VITE_API_BASE_URL debe contener solo el origen HTTP o HTTPS de la API.')
  }

  return url
}
