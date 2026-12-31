import { request, toError } from './client'

export type Profile = { 
  email: string,
  displayName: string,
  profilePictureUrl: string,
  city: string,
  state: string,
  country: string
}

export async function login(email: string, password: string) {
  const res = await request('/auth/login?useCookies=true', {
    method: 'POST',
    body: JSON.stringify({email, password}),
  })
  if(!res.ok){
    throw new Error(res.status === 401 ? 'Invalid email or password.' : 'Login failed')
  }
}

export async function register(email: string, password: string){
  const res = await request('/auth/register', {
    method: 'POST',
    body: JSON.stringify({email, password}),
  })
  if(!res.ok){ throw await toError(res, 'Registration Failed') }
}

export async function getCurrentUser(): Promise<Profile | null>{
  const res = await request('/auth/profile')
  if(res.status === 401) { return null }
  if(!res.ok) { throw new Error('Failed to fetch user info') }
  return res.json()
}

export async function updateProfile(profile: Profile){
  const res = await request('/auth/profile', {
    method: 'PUT',
    body: JSON.stringify(profile)
  })
  if(!res.ok){ throw await toError(res, 'Failed to update profile') }
}

export async function logout(){
  await request('/auth/logout', {method: 'POST'})
}

export async function uploadAvatar(file: File){
  const body = new FormData()
  body.append('file', file)
  // Not request(): the browser must set the multipart Content-Type itself
  const res = await fetch('/api/avatars', { method: 'POST', body })
  if(!res.ok) {
    throw new Error('Failed to upload photo:' + (await res.text()))
  }
}
