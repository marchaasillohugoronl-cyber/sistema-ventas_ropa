import axios from 'axios'
import type { Cliente, DashboardData, ProductoVariante, VentaResponse, VentasDia } from '../types'

// En desarrollo usa el proxy de Vite (/api → localhost:5000)
// En producción usa VITE_API_URL (ej: https://ventaropa-api.onrender.com)
const BASE = import.meta.env.VITE_API_URL ?? ''
const api = axios.create({ baseURL: `${BASE}/api` })

api.interceptors.request.use(cfg => {
  const token = localStorage.getItem('token')
  if (token) cfg.headers.Authorization = `Bearer ${token}`
  return cfg
})

api.interceptors.response.use(
  r => r,
  err => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

// Auth
export const login = (email: string, password: string) =>
  api.post('/auth/login', { email, password }).then(r => r.data)

// Productos
export const buscarProductos = (params: {
  codigoBarras?: string; talla?: string; color?: string
  nombre?: string; soloConStock?: boolean
}) => api.get<ProductoVariante[]>('/productos/buscar', { params }).then(r => r.data)

export const crearProducto = (data: unknown) =>
  api.post<string>('/productos', data).then(r => r.data)

export const agregarStock = (varianteId: string, cantidad: number, costoUnitario: number) =>
  api.post(`/productos/${varianteId}/stock`, { cantidad, costoUnitario })

// Clientes
export const buscarClientes = (termino: string) =>
  api.get<Cliente[]>('/clientes/buscar', { params: { termino } }).then(r => r.data)

export const registrarCliente = (data: unknown) =>
  api.post<string>('/clientes', data).then(r => r.data)

export const consultarDocumento = (tipo: 'ruc' | 'dni', numero: string) =>
  api.get('/clientes/consultar-documento', { params: { tipo, numero } }).then(r => r.data)

// Ventas
export const registrarVenta = (data: unknown) =>
  api.post<VentaResponse>('/ventas', data).then(r => r.data)

export const anularVenta = (id: string, motivo: string) =>
  api.delete(`/ventas/${id}`, { data: { motivo } })

export const obtenerVentasDia = (sucursalId: string, fecha?: string) =>
  api.get<VentasDia>('/ventas/dia', { params: { sucursalId, fecha } }).then(r => r.data)

// Reportes
export const obtenerDashboard = (sucursalId: string) =>
  api.get<DashboardData>(`/reportes/dashboard/${sucursalId}`).then(r => r.data)

export default api
