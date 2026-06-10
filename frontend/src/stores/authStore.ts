import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { Usuario } from '../types'

interface AuthState {
  token: string | null
  usuario: Usuario | null
  setAuth: (token: string, usuario: Usuario) => void
  logout: () => void
}

export const useAuthStore = create<AuthState>()(
  persist(
    set => ({
      token: null,
      usuario: null,
      setAuth: (token, usuario) => {
        localStorage.setItem('token', token)
        set({ token, usuario })
      },
      logout: () => {
        localStorage.removeItem('token')
        set({ token: null, usuario: null })
      }
    }),
    { name: 'ventaropa-auth' }
  )
)
