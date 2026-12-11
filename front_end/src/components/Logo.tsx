type LogoProps = {
    size?: "small" | "large"
}

function Logo({ size = "small"} : LogoProps)
{
    return (
        <span className={size === "large" ? "logo logo-large" : "logo"}>
            people
            <span className="logo-dot" aria-hidden="true" />
        </span>
    )
}

export default Logo