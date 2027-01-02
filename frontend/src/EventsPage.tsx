import { createEvent, getEvents, type EventSummary } from './api/events'
import { useEffect, useState } from 'react'
import { EventsMap } from './components/EventsSearchMap'
import { APIProvider } from '@vis.gl/react-google-maps'
import { PlaceAutocomplete } from './components/PlaceAutoComplete'

export default function EventsPage() {

  const [ events, setEvents ] = useState<EventSummary[]>([])
  const [ error, setError ] = useState<string | null>(null)

  useEffect(() => {
    getEvents().then(setEvents, (err: Error ) => setError(err.message))
  }, [])

  async function handleCreateEvent(form: HTMLFormElement){
    const data = new FormData(form)
    const text = (name: string) => String(data.get(name) ?? '')
    const optionalNumber = (name: string) => text(name) ? Number(text(name)) : undefined

    try{
      setError(null)
      await createEvent({
        title: text('title'),
        description: text('description'),
        startTime: new Date(text('startTime')).toISOString(),
        endTime: new Date(text('endTime')).toISOString(),
        venueName: text('venueName'),
        address: text('address'),
        capacity: optionalNumber('capacity'),
        minimumAge: optionalNumber('minimumAge')
      })
      form.reset()
      setEvents(await getEvents())
    } catch (err) {
      setError((err as Error).message)  
    }

  }
  const [placeId, setPlaceId] = useState<string | null>(null);

  return ( <>
          <APIProvider apiKey={import.meta.env.VITE_GOOGLE_MAPS_KEY}>
            <EventsMap/>
            {error && <p role="alert">{error}</p>}
            {events.length === 0 && <p>No events found</p>}
            {  events.map((event) => (
               <div key={event.id}>
                   <h2>{event.title}</h2>
                   <p>{event.description}</p>
                   <p>{event.startTimeUtc}</p>
              </div> )
            )
            }
            <form onSubmit={(e) => {
              e.preventDefault()
              handleCreateEvent(e.currentTarget)
            }}>
              <input name="title" placeholder="Title" />
              <input name="description" placeholder="Description" />
              <input name="startTime" type="datetime-local" placeholder="Start Time" />
              <input name="endTime" type="datetime-local" placeholder="End Time" />
              <input name="venueName" placeholder="Venue Name" />
              <PlaceAutocomplete placeholder="Address" onSelect={(place) => { setPlaceId(place.id)}}/>
              <input name="address" placeholder="Address" />
              <input name="capacity" placeholder="Capacity" />
              <input name="minimumAge" placeholder="Minimum Age" />

              <button type="submit">Create Event</button>
          </form>
        </APIProvider>

  </>
       )
}
