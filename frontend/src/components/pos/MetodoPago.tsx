import { useState } from 'react'
import { DollarSign, CreditCard, Smartphone, ArrowLeftRight } from 'lucide-react'
import { useCartStore } from '../../stores/cartStore'
import { MetodoPago as Metodo } from '../../types'

const METODOS = [
  { id: Metodo.Efectivo, label: 'Efectivo', icon: DollarSign, color: 'green' },
  { id: Metodo.Yape, label: 'Yape', icon: Smartphone, color: 'purple' },
  { id: Metodo.Plin, label: 'Plin', icon: Smartphone, color: 'teal' },
  { id: Metodo.TarjetaDebito, label: 'Tarjeta', icon: CreditCard, color: 'blue' },
  { id: Metodo.Transferencia, label: 'Transferencia', icon: ArrowLeftRight, color: 'orange' },
] as const

export function MetodoPagoPanel() {
  const { total, totalPagado, vuelto, pagos, agregarPago, quitarPago } = useCartStore()
  const [montoInput, setMontoInput] = useState<Record<number, string>>({})

  const faltante = Math.max(0, total() - totalPagado())

  return (
    <div className="space-y-3">
      <div className="grid grid-cols-3 gap-2">
        {METODOS.map(({ id, label, icon: Icon, color }) => {
          const pagoActual = pagos.find(p => p.metodo === id)
          const activo = !!pagoActual

          return (
            <button
              key={id}
              onClick={() => {
                if (activo) {
                  quitarPago(id)
                  setMontoInput(m => { const n = { ...m }; delete n[id]; return n })
                } else {
                  const monto = parseFloat(montoInput[id] || '0') || faltante
                  agregarPago({ metodo: id, monto })
                }
              }}
              className={`flex flex-col items-center gap-1 p-3 rounded-xl border-2 transition-all text-xs font-medium
                ${activo
                  ? `border-${color}-500 bg-${color}-50 dark:bg-${color}-900/20 text-${color}-700 dark:text-${color}-300`
                  : 'border-gray-200 dark:border-gray-700 text-gray-600 dark:text-gray-400 hover:border-gray-300'
                }`}
            >
              <Icon size={18} />
              <span>{label}</span>
              {activo && (
                <span className="font-bold">S/ {pagoActual.monto.toFixed(2)}</span>
              )}
            </button>
          )
        })}
      </div>

      {/* Montos por método si hay pago dividido */}
      {pagos.length > 0 && (
        <div className="space-y-1 text-sm">
          {pagos.map(p => (
            <div key={p.metodo} className="flex justify-between text-gray-700 dark:text-gray-300">
              <span>{METODOS.find(m => m.id === p.metodo)?.label}</span>
              <input
                type="number"
                value={p.monto}
                onChange={e => agregarPago({ ...p, monto: parseFloat(e.target.value) || 0 })}
                className="w-24 text-right border-b border-gray-300 dark:border-gray-600 bg-transparent focus:outline-none focus:border-blue-500"
              />
            </div>
          ))}
        </div>
      )}

      {/* Resumen cobro */}
      <div className="bg-gray-50 dark:bg-gray-800 rounded-lg p-3 space-y-1 text-sm">
        <div className="flex justify-between text-gray-600 dark:text-gray-400">
          <span>Total a cobrar</span>
          <span className="font-semibold">S/ {total().toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-gray-600 dark:text-gray-400">
          <span>Pagado</span>
          <span className="font-semibold">S/ {totalPagado().toFixed(2)}</span>
        </div>
        {faltante > 0.01 && (
          <div className="flex justify-between text-red-600 dark:text-red-400 font-bold">
            <span>Faltante</span>
            <span>S/ {faltante.toFixed(2)}</span>
          </div>
        )}
        {vuelto() > 0.01 && (
          <div className="flex justify-between text-green-600 dark:text-green-400 font-bold text-base border-t pt-1">
            <span>Vuelto</span>
            <span>S/ {vuelto().toFixed(2)}</span>
          </div>
        )}
      </div>
    </div>
  )
}
