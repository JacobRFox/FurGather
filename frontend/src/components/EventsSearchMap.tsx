import { useState } from "react";
import { APIProvider, Map, AdvancedMarker, InfoWindow, useAdvancedMarkerRef } from "@vis.gl/react-google-maps";
import { IconPaw } from "@tabler/icons-react";
import { Skeleton } from "@mantine/core";

export function EventsMap(){

  const [open, setOpen] = useState(false);
  const [markerRef, marker] = useAdvancedMarkerRef();

  return (
    <Map
      mapId="DEMO_MAP_ID"
      defaultCenter={{ lat: 37.7749, lng: -122.4194 }}
      defaultZoom={4}
      style={{height: 500}}>
      <AdvancedMarker
        position={{ lat: 37.7749, lng: -122.4194 }}
        title="Event Location"
        onClick={() => setOpen(true)}
      >
        <IconPaw size={24} color="white" />
      </AdvancedMarker>
      {open && (
      <InfoWindow
        ref={markerRef}
        position={{lat: 37.7749, lng: -122.4194}}
        content={<div>Event Info</div>}
        onClose={() => setOpen(false)}
      >
        <Skeleton height={100} width={200} />
      </InfoWindow>
      )}
    </Map>
   )
}

