import Logo from './Logo'

type PageHeaderProps = {
    title: string
}

function PageHeader({ title }: PageHeaderProps) {
    return (
        <header className='page-header'>
            <Logo />

            <h1>
                {title}<span>.</span>
            </h1>

            <p>Every connection is worth remembering.</p>

        </header>
    )
}

export default PageHeader