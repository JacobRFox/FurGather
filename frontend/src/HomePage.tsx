import { Link } from 'react-router';
import type { User } from './api'

type Props = { user: User | null; onLogout: () => void };

export default function HomePage({ user, onLogout }: Props) {
  return (
    <main>
      <h1>FurGather</h1>
      {
        user ? (
          <>
            <p>Welcome, {user.email}</p>  
            <button onClick={onLogout}>Logout</button>
          </>
        ) : (
          <Link to="/login">Sign in</Link>
        )
      }
    </main>
  )
}
