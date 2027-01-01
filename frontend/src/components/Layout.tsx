import { Box, Container, Flex, Text } from '@mantine/core';
import { Outlet } from 'react-router';

export function Layout(){
  return(
    <Flex direction="column" mih="100vh">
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
