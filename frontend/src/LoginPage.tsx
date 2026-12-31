import {useState} from 'react';
import {login, register} from './api/auth'
import {Container, Anchor, Alert, Stack, Paper, Button, PasswordInput, TextInput, Title} from '@mantine/core';

export default function LoginPage({onSignedIn}: {onSignedIn: () => void}) {
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function handleSubmit(){
    setError(null);
    setBusy(true);
    try{
      if( mode === 'register') await register(email, password);
      await login(email, password);
      onSignedIn();
    } catch(err){
      setError(err instanceof Error? err.message : 'Something went wrong.');
    } finally {
      setBusy(false);
    }
  }

  const isLogin = mode === 'login';

  return (
    <Container size={420} py="xl">
      <Title order={1} ta="center" mb="lg">
        {isLogin ? 'Sign in to FurGather' : 'Create an account'}
      </Title>
    
      <Paper withBorder shadow="md" p="lg" radius="md">
        <Stack>
          <TextInput 
            label="Email"
            type="email"
            autoComplete="email"
            required
            value={email}
            onChange={e => setEmail(e.target.value)}
            disabled={busy}
            />
          <PasswordInput
            label="Password"
            autoComplete={isLogin ? 'current-password' : 'new-password'}
            required
            value={password}
            onChange={e => setPassword(e.target.value)}
            disabled={busy}
            />
            {
              error && (
                <Alert color="red" style={{ whiteSpace: 'pre-line' }}>{error}</Alert>
              )
            }
            <Button type="submit" loading={busy} fullWidth onClick={handleSubmit}>
              {isLogin ? 'Sign in' : 'Create account'}
            </Button>
        </Stack>
      </Paper>
      
      <Stack align="center" gap="xs" mt="md">
        <Anchor 
          component="button"
          type="button"
          color="dimmed"
          onClick={() => setMode(isLogin ? 'register' : 'login')}
          disabled={busy}
          >
            {isLogin ? "Don't have an account? Create one" : "Already have an account? Sign in"}
        </Anchor>
      </Stack>

      </Container>
  )
}
