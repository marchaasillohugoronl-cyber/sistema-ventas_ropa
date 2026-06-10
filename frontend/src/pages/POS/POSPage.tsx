import { useState } from 'react'
import { ShoppingCart, User, ReceiptText, CheckCircle2, RefreshCw } from 'lucide-react'
import toast from 'react-hot-toast'
import { BuscarProducto } from '../../components/pos/BuscarProducto'
import { CarritoVenta } from '../../components/pos/CarritoVenta'
import { MetodoPagoPanel } from '../../components/pos/MetodoPago'
import { useCartStore } from '../../stores/cartStore'
import { useAuthStore } from '../../stores/authStore'
import { buscarClientes, registrarVenta } from '../../services/api'
import type { Cliente, VentaResponse } from '../../types'
import { TipoComprobante } from '../../types'

export function POSPage() {
  const { usuario } = useAuthStore()
  const { items, cliente, pagos, total, totalPagado, tipoComprobante,
    descuentoGeneral, setCliente, setTipoComprobante, limpiar } = useCartStore()

  const [busquedaCliente, setBusquedaCliente] = useState('')
  const [clientesSugeridos, setClientesSugeridos] = useState<Cliente[]>([])
  const [procesando, setProcesando] = useState(false)
  const [ultimaVenta, setUltimaVenta] = useState<VentaResponse | null>(null)

  const buscarCliente = async (t: string) => {
    setBusquedaCliente(t)
    if (t.length < 3) { setClientesSugeridos([]); return }
    const data = await buscarClientes(t)
    setClientesSugeridos(data)
  }

  const cobrar = async () => {
    if (items.length === 0) { toast.error('Agrega al menos un producto'); return }
    if (pagos.length === 0) { toast.error('Selecciona un método de pago'); return }
    if (totalPagado() < total()) { toast.error(`Falta S/ ${(total() - totalPagado()).toFixed(2)}`); return }

    setProcesando(true)
    try {
      const venta = await registrarVenta({
        sucursalId: usuario?.sucursalId,
        usuarioId: usuario?.id,
        clienteId: cliente?.id,
        tipoComprobante,
        descuentoGeneral,
        items: items.map(i => ({
          productoVarianteId: i.variante.id,
          cantidad: i.cantidad,
          precioUnitario: i.precioUnitario,
          descuento: i.descuento
        })),
        pagos
      })

      setUltimaVenta(venta)
      toast.success(`Venta ${venta.numeroVenta} registrada`)
      limpiar()
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar la venta'
      toast.error(msg)
    } finally {
      setProcesando(false)
    }
  }

  return (
    <div className="flex h-screen bg-gray-100 dark:bg-gray-900 overflow-hidden">
      {/* Panel izquierdo — búsqueda y carrito */}
      <div className="flex-1 flex flex-col p-4 gap-4 min-w-0">
        {/* Header del POS */}
        <div className="flex items-center justify-between">
          <h1 className="text-lg font-bold text-gray-900 dark:text-white flex items-center gap-2">
            <ShoppingCart size={22} />
            Punto de Venta
          </h1>
          <span className="text-sm text-gray-500 dark:text-gray-400">
            {usuario?.nombre} · {usuario?.sucursalNombre}
          </span>
        </div>

        {/* Búsqueda de producto (R09, R10) */}
        <BuscarProducto />

        {/* Tipo comprobante (F2 = boleta, F3 = factura) */}
        <div className="flex gap-2">
          {[TipoComprobante.Boleta, TipoComprobante.Factura].map(t => (
            <button
              key={t}
              onClick={() => setTipoComprobante(t)}
              className={`flex-1 py-2 rounded-lg text-sm font-medium border transition-all ${
                tipoComprobante === t
                  ? 'bg-blue-600 text-white border-blue-600'
                  : 'bg-white dark:bg-gray-800 text-gray-600 dark:text-gray-300 border-gray-300 dark:border-gray-600'
              }`}
            >
              <ReceiptText size={14} className="inline mr-1" />
              {t === TipoComprobante.Boleta ? 'Boleta' : 'Factura'}
            </button>
          ))}
        </div>

        {/* Carrito */}
        <div className="flex-1 bg-white dark:bg-gray-800 rounded-xl shadow p-4 flex flex-col overflow-hidden">
          <CarritoVenta />
        </div>
      </div>

      {/* Panel derecho — cliente y cobro */}
      <div className="w-80 bg-white dark:bg-gray-800 border-l border-gray-200 dark:border-gray-700 flex flex-col p-4 gap-4">

        {/* Búsqueda de cliente (R32, R39) */}
        <div className="relative">
          <div className="flex items-center gap-2 border border-gray-300 dark:border-gray-600 rounded-lg px-3 py-2">
            <User size={16} className="text-gray-400" />
            <input
              type="text"
              placeholder="Buscar cliente (nombre, DNI, QR)..."
              value={cliente ? cliente.nombreCompleto : busquedaCliente}
              onChange={e => { setCliente(null); buscarCliente(e.target.value) }}
              className="flex-1 outline-none text-sm bg-transparent dark:text-white"
            />
            {cliente && (
              <button onClick={() => setCliente(null)} className="text-gray-400 hover:text-red-500 text-xs">✕</button>
            )}
          </div>
          {clientesSugeridos.length > 0 && !cliente && (
            <div className="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 rounded-lg shadow-xl">
              {clientesSugeridos.map(c => (
                <button key={c.id} onClick={() => { setCliente(c); setClientesSugeridos([]) }}
                  className="w-full px-3 py-2 text-left text-sm hover:bg-blue-50 dark:hover:bg-gray-700">
                  <p className="font-medium dark:text-white">{c.nombreCompleto}</p>
                  <p className="text-xs text-gray-500">{c.numeroDocumento} · {c.puntosAcumulados} puntos</p>
                </button>
              ))}
            </div>
          )}
        </div>

        {/* Info cliente si está seleccionado */}
        {cliente && (
          <div className="bg-blue-50 dark:bg-blue-900/20 rounded-lg p-3 text-sm">
            <p className="font-semibold text-blue-800 dark:text-blue-300">{cliente.nombreCompleto}</p>
            <p className="text-blue-600 dark:text-blue-400">
              {cliente.puntosAcumulados} puntos · S/ {cliente.totalGastado.toFixed(2)} total
            </p>
            <p className="text-xs text-blue-500">{cliente.totalCompras} compras anteriores</p>
          </div>
        )}

        {/* Pagos */}
        <div className="flex-1">
          <h3 className="text-sm font-semibold text-gray-700 dark:text-gray-300 mb-2">Método de pago</h3>
          <MetodoPagoPanel />
        </div>

        {/* Botón cobrar */}
        <button
          onClick={cobrar}
          disabled={procesando || items.length === 0}
          className="w-full py-4 bg-blue-600 hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed
            text-white font-bold text-lg rounded-xl flex items-center justify-center gap-2 transition-colors shadow-lg"
        >
          {procesando
            ? <><RefreshCw size={20} className="animate-spin" /> Procesando...</>
            : <><CheckCircle2 size={20} /> COBRAR S/ {total().toFixed(2)}</>
          }
        </button>

        {/* Venta exitosa */}
        {ultimaVenta && (
          <div className="bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-700 rounded-lg p-3 text-sm text-green-800 dark:text-green-300">
            <p className="font-bold">✓ {ultimaVenta.numeroVenta}</p>
            <p>{ultimaVenta.numeroComprobante}</p>
            <p>Total: S/ {ultimaVenta.total.toFixed(2)}</p>
          </div>
        )}
      </div>
    </div>
  )
}
