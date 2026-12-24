export function messageFor(cause) {
  return cause instanceof Error ? cause.message : 'Something went wrong. Please try again.'
}
