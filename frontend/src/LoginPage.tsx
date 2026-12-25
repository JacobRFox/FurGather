import {useState} from 'react';
import {login, register} from './api'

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
    <main className="login">
      <h1>{isLogin ? 'Sign in to FurGather' : 'Create an account'}</h1>
      <form onSubmit={e => {e.preventDefault(); handleSubmit()}}>
        <label>
          <span>Email</span>
          <input type="email" 
                 value={email}
                 autoComplete="email"
                 required
                 onChange={e => setEmail(e.target.value)} 
                 disabled={busy}/>
        </label>
        <label>
          <span>Password</span>
          <input type="password" 
                 value={password}
                 autoComplete={isLogin ? 'current-password' : 'new-password'}
                 required
                 onChange={e => setPassword(e.target.value)} 
                 disabled={busy}/>
        </label>
        {error && <p className="error">{error}</p>}
        <button type="submit" disabled={busy}>{isLogin ? 'Sign in' : 'Create account'}</button>
        
      </form>
      <button type="button" className="link"
              onClick={() => setMode(isLogin ? 'register' : 'login')}
              disabled={busy}>
        {isLogin ? 'Create an account' : 'Already have an account? Sign in'}
        </button>
    </main>
  )
}
