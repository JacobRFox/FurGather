import { useState, useEffect } from 'react'
import { getCurrentUser, logout, type User} from './api'
import { Navigate, Route, Routes } from 'react-router'
import LoginPage from './LoginPage'
import HomePage from './HomePage'
import './App.css'
import EventsPage from './EventsPage'

function App() {
  const [user, setUser] = useState<User | null | undefined>(undefined);

  useEffect(() => {
    getCurrentUser().then(setUser, () => setUser(null));
  }, []);

  if(user === undefined) { return <p>Loading</p>; }

  return (
    <Routes>
      <Route
        path="/"
        element={<HomePage user={user} onLogout={() => logout().then(() => setUser(null))} />}
      />
      <Route
        path="/login"
        element={
          user ? <Navigate to="/" replace />
          : <LoginPage onSignedIn={() => getCurrentUser().then(setUser)} />
        } />
        <Route 
          path='/events'
          element={
            <EventsPage/>
          }/>
    </Routes>
  )

}

export default App
