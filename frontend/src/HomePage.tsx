import { Grid, Container, Skeleton, SimpleGrid, } from '@mantine/core';
import { HeaderMegaMenu } from './components/MegaMenu';
import type { Profile } from './api/auth';
import { HeroContentLeft } from './components/HeroHeader';

type Props = { user: Profile | null; onLogout: () => void };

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
