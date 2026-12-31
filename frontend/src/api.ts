export type Profile = { 
  email: string,
  displayName: string,
  profilePictureUrl: string,
  city: string,
  state: string,
  country: string
}


function request(path: string, init?: RequestInit){
  return fetch(`/api/auth${path}`, {
    ...init,
    headers: {'Content-Type': 'application/json', ...init?.headers},
  })
}

export async function login(email: string, password: string) {
  const res = await request('/login?useCookies=true', {
    method: 'POST',
    body: JSON.stringify({email, password}),
  })
  if(!res.ok){
    throw new Error(res.status === 401 ? 'Invalid email or password.' : 'Login failed')
  }
}

export async function register(email: string, password: string){
  const res = await request('/register', {
    method: 'POST',
    body: JSON.stringify({email, password}),
  })
  if(!res.ok){
    const problem = await res.json().catch(() => null)
    const messages = problem?.error ? Object.values(problem.error).flat() : ['Registration Failed']
    throw new Error(messages.join('\n'))
  }
}

export async function getCurrentUser(): Promise<Profile | null>{
  const res = await request('/profile')
  if(res.status === 401) { return null }
  if(!res.ok) { throw new Error('Failed to fetch user info') }
  return res.json()
}

export async function updateProfile(profile: Profile){
  const res = await request('/profile', {
    method: 'PUT',
    body: JSON.stringify(profile)
  })
  if(!res.ok){
    const problem = await res.json().catch(() => null)
    const messages = problem?.errors ? 
      Object.values(problem.errors).flat() : ['Failed to update profile']
    throw new Error(messages.join('\n'))
  }
}

export async function logout(){
  await request('/logout', {method: 'POST'})
}

export async function uploadAvatar(file: File){
  const body = new FormData()
  body.append('file', file)
  const res = await fetch('/api/avatars', { method: 'POST', body })
  if(!res.ok) {
    throw new Error('Failed to upload photo:' + (await res.text()))
  }
}
