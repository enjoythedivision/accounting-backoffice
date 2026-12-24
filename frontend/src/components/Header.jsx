export default function Header({ email, onLogout }) {
  return (
    <header className="topbar">
      <a className="brand" href="/" aria-label="Accounting Back Office home">
        <span className="brand-mark small" aria-hidden="true">A</span>
        <span>Accounting <strong>Back Office</strong></span>
      </a>
      <div className="user-menu">
        <span className="user-email">{email}</span>
        <button className="quiet-button" type="button" onClick={onLogout}>Sign out</button>
      </div>
    </header>
  )
}
