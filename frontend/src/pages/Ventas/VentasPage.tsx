import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { format } from 'date-fns'
import { es } from 'date-fns/locale'
import { FileText, ReceiptText, Search, XCircle, RefreshCw, Printer } from 'lucide-react'
import toast from 'react-hot-toast'
import { obtenerVentasDia, anularVenta } from '../../services/api'
import { useAuthStore } from '../../stores/authStore'
import type { ResumenVenta } from '../../types'

const BASE = import.meta.env.VITE_API_URL ?? ''

const ESTADO_LABEL: Record<number, { text: string; cls: string }> = {
  1: { text: 'Pendiente', cls: 'bg-yellow-100 text-yellow-800' },
  2: { text: 'Confirmada', cls: 'bg-green-100 text-green-800 dark:bg-green-900/30 dark:text-green-400' },
  3: { text: 'Anulada', cls: 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-400' },
  4: { text: 'Devuelta', cls: 'bg-gray-100 text-gray-700' },
}

export function VentasPage() {
  const { usuario } = useAuthStore()
  const sucursalId = usuario?.sucursalId ?? ''
  const [fecha, setFecha] = useState(format(new Date(), 'yyyy-MM-dd'))
  const [busqueda, setBusqueda] = useState('')
  const [anulando, setAnulando] = useState<string | null>(null)
  const [motivoAnulacion, setMotivoAnulacion] = useState('')
  const [ventaSeleccionada, setVentaSeleccionada] = useState<string | null>(null)

  const { data, isLoading, refetch } = useQuery({
    queryKey: ['ventas-dia', sucursalId, fecha],
    queryFn: () => obtenerVentasDia(sucursalId, fecha),
    enabled: !!sucursalId
  })

  const ventas = (data?.ventas ?? []).filter(v =>
    !busqueda ||
    v.numeroVenta.toLowerCase().includes(busqueda.toLowerCase()) ||
    v.clienteNombre?.toLowerCase().includes(busqueda.toLowerCase()) ||
    v.numeroComprobante?.toLowerCase().includes(busqueda.toLowerCase())
  )

  const handleAnular = async (v: ResumenVenta) => {
    if (!motivoAnulacion.trim()) { toast.error('Ingresa el motivo de anulación'); return }
    try {
      await anularVenta(v.id, motivoAnulacion)
      toast.success(`Venta ${v.numeroVenta} anulada`)
      setAnulando(null)
      setMotivoAnulacion('')
      refetch()
    } catch {
      toast.error('No se pudo anular la venta')
    }
  }

  const imprimirComprobante = (comprobanteId: string) => {
    window.open(`${BASE}/api/archivos/comprobante/${comprobanteId}/pdf`, '_blank')
  }

  return (
    <div className="p-6 space-y-5 bg-gray-50 dark:bg-gray-900 min-h-full">
      <div className="flex items-center justify-between flex-wrap gap-3">
        <h1 className="text-2xl font-bold text-gray-900 dark:text-white flex items-center gap-2">
          <ReceiptText size={24} /> Ventas
        </h1>
        <button onClick={() => refetch()}
          className="flex items-center gap-2 text-sm text-gray-500 hover:text-blue-600">
          <RefreshCw size={15} /> Actualizar
        </button>
      </div>

      {/* Filtros */}
      <div className="flex flex-wrap gap-3">
        <input
          type="date"
          value={fecha}
          onChange={e => setFecha(e.target.value)}
          className="border border-gray-300 dark:border-gray-600 rounded-lg px-3 py-2 text-sm bg-white dark:bg-gray-800 dark:text-white"
        />
        <div className="flex items-center gap-2 border border-gray-300 dark:border-gray-600 rounded-lg px-3 py-2 bg-white dark:bg-gray-800 flex-1 min-w-48">
          <Search size={15} className="text-gray-400" />
          <input
            type="text"
            placeholder="Buscar por número, cliente o comprobante..."
            value={busqueda}
            onChange={e => setBusqueda(e.target.value)}
            className="flex-1 outline-none text-sm bg-transparent dark:text-white"
          />
        </div>
      </div>

      {/* Resumen del día */}
      {data && (
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
          {[
            { label: 'Total ventas', valor: `S/ ${data.totalVentas.toFixed(2)}`, color: 'text-blue-600' },
            { label: 'Transacciones', valor: data.numeroTransacciones, color: 'text-green-600' },
            { label: 'Ticket promedio', valor: `S/ ${data.ticketPromedio.toFixed(2)}`, color: 'text-purple-600' },
            { label: 'Efectivo', valor: `S/ ${data.totalEfectivo.toFixed(2)}`, color: 'text-orange-600' },
          ].map(k => (
            <div key={k.label} className="bg-white dark:bg-gray-800 rounded-xl p-4 shadow">
              <p className="text-xs text-gray-500 dark:text-gray-400">{k.label}</p>
              <p className={`text-xl font-bold ${k.color}`}>{k.valor}</p>
            </div>
          ))}
        </div>
      )}

      {/* Tabla */}
      <div className="bg-white dark:bg-gray-800 rounded-xl shadow overflow-hidden">
        {isLoading ? (
          <div className="flex items-center justify-center py-16">
            <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin" />
          </div>
        ) : ventas.length === 0 ? (
          <div className="text-center py-16 text-gray-400 dark:text-gray-600">
            <FileText size={40} className="mx-auto mb-2" strokeWidth={1} />
            <p>No hay ventas para este día</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 dark:bg-gray-700 text-xs uppercase tracking-wider text-gray-500 dark:text-gray-400">
                <tr>
                  {['Número', 'Hora', 'Cliente', 'Comprobante', 'Total', 'Estado', 'Acciones'].map(h => (
                    <th key={h} className="px-4 py-3 text-left font-medium">{h}</th>
                  ))}
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100 dark:divide-gray-700">
                {ventas.map(v => {
                  const estado = ESTADO_LABEL[v.estado] ?? ESTADO_LABEL[1]
                  const hora = format(new Date(v.fechaVenta), 'HH:mm', { locale: es })
                  return (
                    <tr key={v.id}
                      className="hover:bg-gray-50 dark:hover:bg-gray-750 cursor-pointer"
                      onClick={() => setVentaSeleccionada(v.id === ventaSeleccionada ? null : v.id)}
                    >
                      <td className="px-4 py-3 font-mono font-semibold text-gray-900 dark:text-white">
                        {v.numeroVenta}
                      </td>
                      <td className="px-4 py-3 text-gray-500 dark:text-gray-400">{hora}</td>
                      <td className="px-4 py-3 text-gray-700 dark:text-gray-300">
                        {v.clienteNombre ?? <span className="text-gray-400 italic text-xs">Sin cliente</span>}
                      </td>
                      <td className="px-4 py-3 font-mono text-xs text-gray-600 dark:text-gray-400">
                        {v.numeroComprobante ?? '—'}
                      </td>
                      <td className="px-4 py-3 font-bold text-gray-900 dark:text-white">
                        S/ {v.total.toFixed(2)}
                      </td>
                      <td className="px-4 py-3">
                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${estado.cls}`}>
                          {estado.text}
                        </span>
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex items-center gap-2" onClick={e => e.stopPropagation()}>
                          {v.numeroComprobante && (
                            <button
                              onClick={() => imprimirComprobante(v.id)}
                              title="Ver comprobante"
                              className="text-blue-500 hover:text-blue-700 p-1"
                            >
                              <Printer size={15} />
                            </button>
                          )}
                          {v.estado === 2 && (
                            <button
                              onClick={() => setAnulando(v.id)}
                              title="Anular venta"
                              className="text-red-400 hover:text-red-600 p-1"
                            >
                              <XCircle size={15} />
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Modal anular */}
      {anulando && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white dark:bg-gray-800 rounded-xl shadow-2xl p-6 w-full max-w-md">
            <h3 className="text-lg font-bold text-gray-900 dark:text-white mb-4">
              Anular venta
            </h3>
            <textarea
              value={motivoAnulacion}
              onChange={e => setMotivoAnulacion(e.target.value)}
              placeholder="Motivo de anulación (requerido)..."
              rows={3}
              className="w-full border border-gray-300 dark:border-gray-600 rounded-lg px-3 py-2 text-sm
                bg-white dark:bg-gray-700 dark:text-white focus:outline-none focus:ring-2 focus:ring-red-500 mb-4"
            />
            <div className="flex gap-3">
              <button
                onClick={() => { setAnulando(null); setMotivoAnulacion('') }}
                className="flex-1 py-2 border border-gray-300 dark:border-gray-600 rounded-lg text-sm
                  text-gray-700 dark:text-gray-300 hover:bg-gray-50 dark:hover:bg-gray-700"
              >
                Cancelar
              </button>
              <button
                onClick={() => {
                  const v = ventas.find(x => x.id === anulando)
                  if (v) handleAnular(v)
                }}
                className="flex-1 py-2 bg-red-600 hover:bg-red-700 text-white rounded-lg text-sm font-semibold"
              >
                Confirmar anulación
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
