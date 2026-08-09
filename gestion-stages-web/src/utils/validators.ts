export function isValidEmail(
  email: string,
): boolean {
  const pattern =
    /^[^\s@]+@[^\s@]+\.[^\s@]+$/

  return pattern.test(
    email.trim(),
  )
}

export function isRequired(
  value: string,
): boolean {
  return value.trim().length > 0
}

export function hasMinLength(
  value: string,
  minLength: number,
): boolean {
  return (
    value.trim().length >= minLength
  )
}

export function isValidPassword(
  password: string,
): boolean {
  return password.length >= 8
}

export function isPositiveNumber(
  value: number,
): boolean {
  return (
    Number.isFinite(value) &&
    value > 0
  )
}

export function isValidDateRange(
  startDate: string,
  endDate: string,
): boolean {
  if (!startDate || !endDate) {
    return false
  }

  return (
    new Date(endDate) >
    new Date(startDate)
  )
}