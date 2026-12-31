import { request, toError } from './client'

// Dates are ISO strings in both directions
export type EventSummary = {
  id: number,
  title: string,
  description: string,
  startTimeUtc: string | null,
  endTimeUtc: string | null,
  venueName: string | null,
  address: string | null,
  capacity: number | null, // null = unlimited
  minimumAge: number | null // null = no minimum
}

// Mirrors the backend's CreateEvent DTO
export type CreateEventRequest = {
  title: string,
  description: string,
  startTime: string,
  endTime: string,
  venueName: string,
  address?: string,
  capacity?: number,
  minimumAge?: number
}

export async function getEvents(): Promise<EventSummary[]>{
  const res = await request('/events')
  if(!res.ok){ throw new Error('Failed to fetch events') }
  return res.json()
}

export async function createEvent(event: CreateEventRequest){
  const res = await request('/events', {
    method: 'POST',
    body: JSON.stringify(event)
  })
  if(!res.ok){ throw await toError(res, 'Failed to create event') }
}
