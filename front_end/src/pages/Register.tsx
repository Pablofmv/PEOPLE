import { useState } from 'react'
import type { FormEvent } from 'react'
import PageHeader from '../components/PageHeader'

type RegisterProps = {
  onLogin: () => void
}

function Register({ onLogin }: RegisterProps) {
  const [message, setMessage] = useState('')

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    setMessage('Registration API is not connected yet.')
  }

  return (
    <main className="auth-page">

      <PageHeader title="Welcome to people" />

      <section className="auth-content">

        <h2>Create account</h2>

        <p className="auth-description">
          Start building your personal network.
        </p>

        <form className="auth-form" onSubmit={handleSubmit}>

          <input
            className="form-input"
            type="text"
            name="name"
            placeholder="Enter your name"
            aria-label="Name"
            autoComplete="name"
            required
          />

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
            placeholder="Create your password"
            aria-label="Password"
            autoComplete="new-password"
            minLength={8}
            maxLength={20}
            required
          />

          <button
            className="primary-button"
            type="submit"
          >
            Create account
          </button>

          {message && (
            <p className="form-message" role="status">
              {message}
            </p>
          )}

        </form>

        <p className="auth-switch">
          Already have an account?{' '}

          <button
            className="text-button"
            type="button"
            onClick={onLogin}
          >
            Log in
          </button>
        </p>

      </section>

    </main>
  )
}

export default Register