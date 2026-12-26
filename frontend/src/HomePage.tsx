import { Button, Stack, Grid, Container, Group, Skeleton, Text, Title, SimpleGrid, } from '@mantine/core';
import { Link } from 'react-router';
import { HeaderMegaMenu } from './components/MegaMenu';
import type { User } from './api';
import { HeroContentLeft } from './components/HeroHeader';

type Props = { user: User | null; onLogout: () => void };

export default function HomePage({ user, onLogout }: Props) {
  return (
    <>
    <HeaderMegaMenu user={user} onLogOut={onLogout} onLogIn={() => {}} onSignUp={() => {} }/>
    <HeroContentLeft/>
    <Container size="md">
      <SimpleGrid>
        <Grid pt={30}>
          <Grid.Col span={6}>
            <h1>Host an event!</h1>
            <Skeleton height={100}></Skeleton>
          </Grid.Col> 
          <Grid.Col span={6}>
            <Skeleton height={100}></Skeleton>
          </Grid.Col>
        </Grid>
      </SimpleGrid>
    </Container>
    </>
  )
}
