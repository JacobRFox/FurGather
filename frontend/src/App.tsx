import { useState, useEffect } from 'react'
import { getCurrentUser, logout, type Profile} from './api/auth'
import { Layout } from './components/Layout'
import { Navigate, Route, Routes } from 'react-router'
import LoginPage from './LoginPage'
import HomePage from './HomePage'
import './App.css'
import EventsPage from './EventsPage'
import ProfilePage from './ProfilePage'

function App() {
  const [user, setUser] = useState<Profile | null | undefined>(undefined);

  useEffect(() => {
    getCurrentUser().then(setUser, () => setUser(null));
  }, []);

  if(user === undefined) { return <p>Loading</p>; }

  return (
    <Routes>
      <Route element={<Layout />}>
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
        <Route
          path='/profile'
          element={
            <ProfilePage profile={user!} onSaved={()=> getCurrentUser().then(setUser)} />
          }/>
        </Route>
    </Routes>
  )

}

export default App
