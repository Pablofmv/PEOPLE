import { useState } from 'react'
import Welcome from './pages/Welcome'
import Login from './pages/Login'
import Register from './pages/Register'

type Page = 'welcome' | 'login' | 'register'

function App() {
  const [page, setPage] = useState<Page>('welcome')

  if (page === 'login') {
    return (
      <Login 
        onRegister={() => setPage('register')}
      />
    )
  }

  if (page === 'register') {
    return (
      <Register 
        onLogin = {() => setPage('login')}
      />
    )
  }

  return (
    <Welcome 
      onLogin={() => setPage('login')}
      onRegister={() => setPage('register')}
    />
  )



}

export default App