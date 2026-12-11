import Logo from "../components/Logo"

type WelcomeProps = {
    onLogin: () => void
    onRegister: () =>void
}

function Welcome({ onLogin, onRegister }: WelcomeProps)
{
    return(
        <main className="welcome-page">
            <section className="welcome-brand">
                <Logo size="large"/>

                <p className="welcome-slogan">
                    Every connection
                    <br />
                    is worth
                    <br />
                    <span>remembering.</span>
                </p>
            </section>

            <section className="welcome-actions">
                <button className="primary-button" onClick={onRegister}>
                    Create button
                </button>

                <button className="secondary-button dark-button" onClick={onLogin}>
                    Log in
                </button>
            </section>

        </main>
    )
}

export default Welcome