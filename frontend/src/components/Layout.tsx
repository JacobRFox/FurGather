import { Box, Container, Flex, Text } from '@mantine/core';
import { Outlet } from 'react-router';
import { HeaderMegaMenu } from './MegaMenu';
import type { Profile } from '../api/auth.ts';

type Props = { user: Profile | null; onLogout: () => void };

export function Layout({ user, onLogout }: Props) {
  return(
    <Flex direction="column" mih="100vh">  
      <HeaderMegaMenu user={user} onLogOut={onLogout} onLogIn={() => {}} onSignUp={() => {} }/>
      <Box component="main" flex={1}>
        <Outlet />
      </Box>
      <Box 
        component="footer" 
        mt="xl" 
        py="md"
        style={{ borderTop: '1px solid var(--mantine-color-default-border)' }}
      >
        <Container size="lg">
          <Text size="sm" c="dimmed">c {new Date().getFullYear()} Furgather</Text>
        </Container>
      </Box>
    </Flex>
  )
}
