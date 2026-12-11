import { useState } from 'react'
import type { FormEvent } from 'react'
import PageHeader from '../components/PageHeader'

type LoginProps = {
  onRegister: () => void
}

function Login({ onRegister }: LoginProps) {
  const [message, setMessage] = useState('')

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    setMessage('Login API is not connected yet.')
  }

  return (
    <main className="auth-page">

      <PageHeader title="Welcome back" />

      <section className="auth-content">

        <h2>Log in</h2>

        <p className="auth-description">
          Access your personal network.
        </p>

        <form className="auth-form" onSubmit={handleSubmit}>

          <input
            className="form-input"
            type="email"
            name="email"
            placeholder="Enter your email"
            aria-label="Email"
            autoComplete="email"
            maxLength={30}
            required
          />

          <input
            className="form-input"
            type="password"
            name="password"
            placeholder="Enter your password"
            aria-label="Password"
            autoComplete="current-password"
            maxLength={20}
            required
          />

          <button
            className="primary-button"
            type="submit"
          >
            Log in
          </button>

          {message && (
            <p className="form-message" role="status">
              {message}
            </p>
          )}

        </form>

        <p className="auth-switch">
          Don't have an account?{' '}

          <button
            className="text-button"
            type="button"
            onClick={onRegister}
          >
            Create account
          </button>
        </p>

      </section>

    </main>
  )
}

export default Login