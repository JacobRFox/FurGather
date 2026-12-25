import { useState, useEffect } from 'react'
import { getCurrentUser, logout, type User} from './api'
import LoginPage from './LoginPage'
import './App.css'

function App() {
  const [user, setUser] = useState<User | null | undefined>(undefined);

  useEffect(() => {
    getCurrentUser().then(setUser, () => setUser(null));
  }, []);

  if(user === undefined) { return <p>Loading</p>; }
  if(!user) { return <LoginPage onSignedIn={() => getCurrentUser().then(setUser)} />; }

  return (
    <main>
      <h1>Welcome, {user.email} </h1>
      <button onClick={() => logout().then(() => setUser(null))}>Logout</button>
    </main>
  )

}

export default App
