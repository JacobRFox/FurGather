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
    <Container size="lg">
      
      <h1>Events Near //InsertHere//</h1>
      <SimpleGrid cols={4}>
           <Skeleton height={300} radius="md" animate={false} /> 
           <Skeleton height={300} radius="md" animate={false} />
           <Skeleton height={300} radius="md" animate={false} />
           <Skeleton height={300} radius="md" animate={false} />
      </SimpleGrid>
    </Container>
    </>
  )
}
