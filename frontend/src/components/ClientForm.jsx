import { useState } from 'react'

export default function ClientForm({ onSubmit }) {
  const [submitting, setSubmitting] = useState(false)

  async function submit(event) {
    event.preventDefault()
    const formElement = event.currentTarget
    const form = new FormData(formElement)
    setSubmitting(true)
    try {
      const succeeded = await onSubmit({
        fullName: String(form.get('fullName')),
        email: String(form.get('email')) || null,
        phone: String(form.get('phone')) || null,
        monthlyFee: Number(form.get('monthlyFee')),
      })
      if (succeeded) formElement.reset()
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form className="client-form" onSubmit={(event) => void submit(event)}>
      <label>
        Full name
        <input name="fullName" maxLength={200} required />
      </label>
      <label>
        Email <span className="optional">optional</span>
        <input name="email" type="email" maxLength={254} />
      </label>
      <label>
        Phone <span className="optional">optional</span>
        <input name="phone" type="tel" maxLength={30} />
      </label>
      <label>
        Monthly fee
        <span className="currency-input">
          <span>€</span>
          <input name="monthlyFee" type="number" min="0.01" max="9999" step="0.01" required />
        </span>
      </label>
      <button className="primary-button add-button" type="submit" disabled={submitting}>
        {submitting ? 'Adding…' : 'Add client'}
      </button>
    </form>
  )
}

