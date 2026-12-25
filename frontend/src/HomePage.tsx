import { Button, Container, Group, Text, Title, } from '@mantine/core';
import { Link } from 'react-router';
import { HeaderMegaMenu } from './components/MegaMenu';
import type { User } from './api';

type Props = { user: User | null; onLogout: () => void };

export default function HomePage({ user, onLogout }: Props) {
  return (
    <>
    <HeaderMegaMenu user={user} onLogOut={onLogout} onLogIn={() => {}} onSignUp={() => {} }/>
    <Container size="md" py="xl">
      <Group justify="space-between">
        <Title order={1}>FurGather</Title>
      {
        user ? (
          <>
            <Text>Welcome, {user.email}</Text>  
            <Button variant="light" onClick={onLogout}>Logout</Button>
          </>
        ) : (
          <Button component={Link} to="/login">Sign in</Button>
        )
      }
      </Group>
    </Container>
    </>
  )
}
