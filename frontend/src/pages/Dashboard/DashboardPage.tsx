import { useQuery } from '@tanstack/react-query'
import { AreaChart, Area, XAxis, YAxis, Tooltip, ResponsiveContainer, BarChart, Bar } from 'recharts'
import { TrendingUp, TrendingDown, ShoppingBag, Users, AlertTriangle, DollarSign } from 'lucide-react'
import { obtenerDashboard, obtenerVentasDia } from '../../services/api'
import { useAuthStore } from '../../stores/authStore'

export function DashboardPage() {
  const { usuario } = useAuthStore()
  const sucursalId = usuario?.sucursalId ?? ''

  const { data: dashboard, isLoading } = useQuery({
    queryKey: ['dashboard', sucursalId],
    queryFn: () => obtenerDashboard(sucursalId),
    refetchInterval: 30_000,  // refresca cada 30 seg (R40)
    enabled: !!sucursalId
  })

  const { data: ventasDia } = useQuery({
    queryKey: ['ventas-dia', sucursalId],
    queryFn: () => obtenerVentasDia(sucursalId),
    refetchInterval: 60_000,
    enabled: !!sucursalId
  })

  if (isLoading) return (
    <div className="flex items-center justify-center h-full">
      <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin" />
    </div>
  )

  const d = dashboard!
  const crecioPositivo = d?.crecimientoMes >= 0

  return (
    <div className="p-6 space-y-6 bg-gray-50 dark:bg-gray-900 min-h-full">
      <h1 className="text-2xl font-bold text-gray-900 dark:text-white">
        Dashboard — {usuario?.sucursalNombre}
      </h1>

      {/* KPIs principales */}
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <KpiCard
          titulo="Ventas hoy"
          valor={`S/ ${d?.ventasHoy.toFixed(2)}`}
          subtitulo={`${d?.transaccionesHoy} transacciones`}
          icono={<DollarSign />}
          color="blue"
        />
        <KpiCard
          titulo="Ticket promedio"
          valor={`S/ ${d?.ticketPromedio.toFixed(2)}`}
          subtitulo="por venta"
          icono={<ShoppingBag />}
          color="indigo"
        />
        <KpiCard
          titulo="Ventas del mes"
          valor={`S/ ${d?.ventasMes.toFixed(2)}`}
          subtitulo={
            <span className={crecioPositivo ? 'text-green-600' : 'text-red-500'}>
              {crecioPositivo ? <TrendingUp size={12} className="inline" /> : <TrendingDown size={12} className="inline" />}
              {' '}{Math.abs(d?.crecimientoMes)}% vs mes anterior
            </span>
          }
          icono={crecioPositivo ? <TrendingUp /> : <TrendingDown />}
          color={crecioPositivo ? 'green' : 'red'}
        />
        <KpiCard
          titulo="Clientes nuevos"
          valor={String(d?.clientesNuevosHoy)}
          subtitulo={
            d?.productosBajoStock > 0
              ? <span className="text-orange-500 flex items-center gap-1">
                  <AlertTriangle size={12} /> {d.productosBajoStock} variantes con stock bajo
                </span>
              : 'hoy'
          }
          icono={<Users />}
          color="purple"
        />
      </div>

      {/* Gráfico ventas por hora */}
      <div className="bg-white dark:bg-gray-800 rounded-xl shadow p-5">
        <h2 className="text-base font-semibold text-gray-800 dark:text-white mb-4">Ventas por hora (hoy)</h2>
        <ResponsiveContainer width="100%" height={220}>
          <AreaChart data={d?.ventasPorHora ?? []}>
            <XAxis dataKey="hora" tickFormatter={h => `${h}:00`} tick={{ fontSize: 11 }} />
            <YAxis tick={{ fontSize: 11 }} tickFormatter={v => `S/${v}`} />
            <Tooltip
              formatter={(v: number) => [`S/ ${v.toFixed(2)}`, 'Ventas']}
              labelFormatter={h => `${h}:00 hrs`}
            />
            <Area type="monotone" dataKey="total" stroke="#3b82f6" fill="#bfdbfe" />
          </AreaChart>
        </ResponsiveContainer>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Top productos del mes */}
        <div className="bg-white dark:bg-gray-800 rounded-xl shadow p-5">
          <h2 className="text-base font-semibold text-gray-800 dark:text-white mb-4">Top 5 productos (mes)</h2>
          <div className="space-y-3">
            {d?.topProductos.map((p, i) => (
              <div key={i} className="flex items-center gap-3">
                <span className="w-6 text-xs font-bold text-gray-400">#{i + 1}</span>
                <div className="flex-1 min-w-0">
                  <p className="text-sm font-medium text-gray-900 dark:text-white truncate">{p.nombre}</p>
                  <p className="text-xs text-gray-500">{p.talla} · {p.color}</p>
                </div>
                <div className="text-right">
                  <p className="text-sm font-semibold text-gray-900 dark:text-white">{p.vendidos} uds</p>
                  <p className="text-xs text-blue-600">S/ {p.total.toFixed(0)}</p>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Pagos del día por método */}
        {ventasDia && (
          <div className="bg-white dark:bg-gray-800 rounded-xl shadow p-5">
            <h2 className="text-base font-semibold text-gray-800 dark:text-white mb-4">Pagos por método (hoy)</h2>
            <ResponsiveContainer width="100%" height={200}>
              <BarChart data={[
                { name: 'Efectivo', monto: ventasDia.totalEfectivo },
                { name: 'Yape', monto: ventasDia.totalYape },
                { name: 'Plin', monto: ventasDia.totalPlin },
                { name: 'Tarjeta', monto: ventasDia.totalTarjeta },
                { name: 'Transfer.', monto: ventasDia.totalTransferencia },
              ]}>
                <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                <YAxis tick={{ fontSize: 11 }} tickFormatter={v => `S/${v}`} />
                <Tooltip formatter={(v: number) => [`S/ ${v.toFixed(2)}`, '']} />
                <Bar dataKey="monto" fill="#3b82f6" radius={[4, 4, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        )}
      </div>
    </div>
  )
}

function KpiCard({ titulo, valor, subtitulo, icono, color }: {
  titulo: string
  valor: string
  subtitulo: React.ReactNode
  icono: React.ReactNode
  color: string
}) {
  const colors: Record<string, string> = {
    blue: 'bg-blue-500', indigo: 'bg-indigo-500',
    green: 'bg-green-500', red: 'bg-red-500', purple: 'bg-purple-500'
  }
  return (
    <div className="bg-white dark:bg-gray-800 rounded-xl shadow p-4 flex items-start gap-3">
      <div className={`${colors[color] ?? 'bg-blue-500'} text-white p-2.5 rounded-lg`}>
        {icono}
      </div>
      <div>
        <p className="text-xs text-gray-500 dark:text-gray-400">{titulo}</p>
        <p className="text-xl font-bold text-gray-900 dark:text-white">{valor}</p>
        <p className="text-xs text-gray-500 dark:text-gray-400">{subtitulo}</p>
      </div>
    </div>
  )
}
