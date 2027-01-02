import { useEffect, useRef } from 'react'
import { useMapsLibrary } from '@vis.gl/react-google-maps'

type Props = {
  placeholder?: string
  onSelect: (place: google.maps.places.Place) => void
}

export function PlaceAutocomplete({ placeholder, onSelect }: Props) {
  const containerRef = useRef<HTMLDivElement>(null)
  const onSelectRef = useRef(onSelect)
  const places = useMapsLibrary('places')

  // Always call the latest onSelect without recreating the input
  useEffect(() => { onSelectRef.current = onSelect }, [onSelect])

  useEffect(() => {
    if (!places || !containerRef.current) return

    const input = new places.PlaceAutocompleteElement({ placeholder })
    input.addEventListener('gmp-select', (e) => {
      onSelectRef.current(e.placePrediction.toPlace())
    })
    containerRef.current.append(input)

    return () => input.remove()
  }, [places, placeholder])

  return <div ref={containerRef} />
}
