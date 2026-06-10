import { NavLink, Outlet } from 'react-router-dom'
import {
  ShoppingCart, LayoutDashboard, Package, Users,
  TruckIcon, LogOut, Moon, Sun, ReceiptText
} from 'lucide-react'
import { useState } from 'react'
import { useAuthStore } from '../stores/authStore'
import { useNavigate } from 'react-router-dom'

const NAV = [
  { to: '/pos', icon: ShoppingCart, label: 'POS' },
  { to: '/dashboard', icon: LayoutDashboard, label: 'Dashboard' },
  { to: '/ventas', icon: ReceiptText, label: 'Ventas' },
  { to: '/inventario', icon: Package, label: 'Inventario' },
  { to: '/clientes', icon: Users, label: 'Clientes' },
  { to: '/proveedores', icon: TruckIcon, label: 'Compras' },
]

export function Layout() {
  const [dark, setDark] = useState(() => document.documentElement.classList.contains('dark'))
  const { usuario, logout } = useAuthStore()
  const navigate = useNavigate()

  const toggleDark = () => {
    const next = !dark
    document.documentElement.classList.toggle('dark', next)
    setDark(next)
  }

  const salir = () => { logout(); navigate('/login') }

  return (
    <div className={`flex h-screen ${dark ? 'dark' : ''}`}>
      {/* Sidebar */}
      <aside className="w-16 lg:w-56 bg-gray-900 flex flex-col shrink-0">
        {/* Logo */}
        <div className="h-16 flex items-center justify-center lg:justify-start lg:px-4 border-b border-gray-700">
          <ShoppingCart className="text-blue-400" size={24} />
          <span className="hidden lg:block ml-2 text-white font-bold text-sm">VentaRopa</span>
        </div>

        {/* Navegación */}
        <nav className="flex-1 py-4 space-y-1 px-2">
          {NAV.map(({ to, icon: Icon, label }) => (
            <NavLink
              key={to}
              to={to}
              className={({ isActive }) =>
                `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors
                ${isActive
                  ? 'bg-blue-600 text-white'
                  : 'text-gray-400 hover:bg-gray-800 hover:text-white'
                }`
              }
            >
              <Icon size={18} />
              <span className="hidden lg:block">{label}</span>
            </NavLink>
          ))}
        </nav>

        {/* Footer */}
        <div className="p-2 border-t border-gray-700 space-y-1">
          <button onClick={toggleDark}
            className="flex items-center gap-3 w-full px-3 py-2 rounded-lg text-gray-400 hover:bg-gray-800 hover:text-white text-sm">
            {dark ? <Sun size={16} /> : <Moon size={16} />}
            <span className="hidden lg:block">{dark ? 'Modo claro' : 'Modo oscuro'}</span>
          </button>
          <div className="hidden lg:block px-3 py-2 text-xs text-gray-500">
            {usuario?.nombre}<br />
            <span className="text-gray-600">{usuario?.rol}</span>
          </div>
          <button onClick={salir}
            className="flex items-center gap-3 w-full px-3 py-2 rounded-lg text-gray-400 hover:bg-red-900/40 hover:text-red-400 text-sm">
            <LogOut size={16} />
            <span className="hidden lg:block">Salir</span>
          </button>
        </div>
      </aside>

      {/* Contenido */}
      <main className="flex-1 overflow-auto bg-gray-50 dark:bg-gray-900">
        <Outlet />
      </main>
    </div>
  )
}
