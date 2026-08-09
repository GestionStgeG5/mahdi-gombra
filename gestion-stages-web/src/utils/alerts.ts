import Swal from 'sweetalert2'
import 'sweetalert2/dist/sweetalert2.min.css'

export async function confirmAction(
  title: string,
  text: string,
  confirmButtonText = 'Confirmer',
) {
  const result = await Swal.fire({
    title,
    text,
    icon: 'warning',
    showCancelButton: true,

    confirmButtonText,
    cancelButtonText: 'Annuler',

    confirmButtonColor: '#dc2626',
    cancelButtonColor: '#64748b',

    reverseButtons: true,
  })

  return result.isConfirmed
}

export async function showSuccess(
  title: string,
  text?: string,
) {
  await Swal.fire({
    title,
    text,
    icon: 'success',

    confirmButtonText: 'OK',
    confirmButtonColor: '#2563eb',
  })
}

export async function showError(
  title = 'Erreur',
  text = 'Une erreur est survenue.',
) {
  await Swal.fire({
    title,
    text,
    icon: 'error',

    confirmButtonText: 'OK',
    confirmButtonColor: '#2563eb',
  })
}

export async function showInfo(
  title: string,
  text?: string,
) {
  await Swal.fire({
    title,
    text,
    icon: 'info',

    confirmButtonText: 'OK',
    confirmButtonColor: '#2563eb',
  })
}

export function showToast(
  message: string,
  type:
    | 'success'
    | 'error'
    | 'warning'
    | 'info' = 'info',
) {
  Swal.fire({
    toast: true,

    position: 'top-end',

    icon: type,

    title: message,

    showConfirmButton: false,

    timer: 3500,

    timerProgressBar: true,
  })
}