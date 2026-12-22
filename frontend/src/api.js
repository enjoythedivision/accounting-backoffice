let csrfToken

export async function getCsrfToken() {
  const result = await request('/api/auth/csrf')
  csrfToken = result.token
}

export async function getCurrentUser() {
  const response = await fetch('/api/auth/me', { credentials: 'include' })
  if (response.status === 401) return null
  return readResponse(response)
}

export async function login(email, password) {
  await request('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  })
}

export async function logout() {
  await request('/api/auth/logout', { method: 'POST' })
}

export async function getClients() {
  return request('/api/clients')
}

export async function createClient(client) {
  return request('/api/clients', {
    method: 'POST',
    body: JSON.stringify(client),
  })
}

export async function archiveClient(id) {
  await request(`/api/clients/${id}`, { method: 'DELETE' })
}

async function request(url, init = {}) {
  const headers = new Headers(init.headers)
  if (init.body) headers.set('Content-Type', 'application/json')
  if (init.method && init.method !== 'GET') {
    if (!csrfToken) await getCsrfToken()
    if (!csrfToken) throw new Error('Could not initialize a secure request.')
    headers.set('X-CSRF-TOKEN', csrfToken)
  }

  const response = await fetch(url, {
    ...init,
    headers,
    credentials: 'include',
  })
  return readResponse(response)
}

async function readResponse(response) {
  if (response.status === 204) return undefined

  const contentType = response.headers.get('content-type') ?? ''
  const body = contentType.includes('json') ? await response.json() : null
  if (!response.ok) {
    const message =
      typeof body === 'object' && body !== null && 'message' in body
        ? String(body.message)
        : typeof body === 'object' && body !== null && 'detail' in body
          ? String(body.detail)
          : `Request failed (${response.status}).`
    throw new Error(message)
  }
  return body
}
