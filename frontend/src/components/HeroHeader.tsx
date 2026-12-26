import { Button, Container, Overlay, Text, Title } from '@mantine/core';
import classes from './HeroContentLeft.module.css';
import { Link } from 'react-router';

export function HeroContentLeft() {
  return (
    <div className={classes.hero}>
      <Overlay
        gradient="linear-gradient(180deg, rgba(0, 0, 0, 0.25) 0%, rgba(0, 0, 0, .65) 40%)"
        opacity={1}
        zIndex={0}
      />
      <Container className={classes.container} size="md">
        <Title className={classes.title}>Find furry gatherings near you!</Title>
        <Text className={classes.description} size="xl" mt="xl">
          Browse and RSVP to local furry meetups, conventions, and other events! Connect with fellow furries in your area and make new friends!
        </Text>

        <Button component={Link} to="/events"  variant="gradient" size="xl" radius="xl" className={classes.control}>
          Browse Events
        </Button>
      </Container>
    </div>
  );
}
