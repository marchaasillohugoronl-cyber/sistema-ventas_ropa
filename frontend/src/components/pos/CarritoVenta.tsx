import { Trash2, Minus, Plus, Tag } from 'lucide-react'
import { useCartStore } from '../../stores/cartStore'

export function CarritoVenta() {
  const {
    items, descuentoGeneral, subtotal, total,
    quitarItem, actualizarCantidad, aplicarDescuentoItem, setDescuentoGeneral
  } = useCartStore()

  if (items.length === 0) {
    return (
      <div className="flex-1 flex flex-col items-center justify-center text-gray-400 dark:text-gray-600 gap-3">
        <Tag size={48} strokeWidth={1} />
        <p className="text-sm">Escanea o busca un producto para comenzar</p>
      </div>
    )
  }

  return (
    <div className="flex flex-col h-full">
      {/* Lista de productos */}
      <div className="flex-1 overflow-y-auto divide-y divide-gray-100 dark:divide-gray-700">
        {items.map(item => (
          <div key={item.variante.id} className="py-3 px-1">
            <div className="flex items-start gap-2">
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium text-gray-900 dark:text-white truncate">
                  {item.variante.productoNombre}
                </p>
                <p className="text-xs text-gray-500 dark:text-gray-400">
                  {item.variante.talla} · {item.variante.color}
                </p>
              </div>
              <button onClick={() => quitarItem(item.variante.id)}
                className="text-red-400 hover:text-red-600 p-1">
                <Trash2 size={14} />
              </button>
            </div>

            <div className="flex items-center justify-between mt-2">
              {/* Cantidad */}
              <div className="flex items-center gap-2 bg-gray-100 dark:bg-gray-700 rounded-lg">
                <button
                  onClick={() => item.cantidad > 1 && actualizarCantidad(item.variante.id, item.cantidad - 1)}
                  className="p-1.5 text-gray-600 dark:text-gray-300 hover:text-blue-600"
                >
                  <Minus size={14} />
                </button>
                <span className="w-8 text-center text-sm font-semibold dark:text-white">
                  {item.cantidad}
                </span>
                <button
                  onClick={() => actualizarCantidad(item.variante.id, item.cantidad + 1)}
                  className="p-1.5 text-gray-600 dark:text-gray-300 hover:text-blue-600"
                >
                  <Plus size={14} />
                </button>
              </div>

              {/* Precio unitario */}
              <span className="text-xs text-gray-500 dark:text-gray-400">
                S/ {item.precioUnitario.toFixed(2)} c/u
              </span>

              {/* Subtotal */}
              <span className="font-semibold text-sm text-gray-900 dark:text-white">
                S/ {item.subtotal.toFixed(2)}
              </span>
            </div>
          </div>
        ))}
      </div>

      {/* Totales */}
      <div className="border-t border-gray-200 dark:border-gray-700 pt-3 space-y-2">
        <div className="flex justify-between text-sm text-gray-600 dark:text-gray-400">
          <span>Subtotal</span>
          <span>S/ {subtotal().toFixed(2)}</span>
        </div>

        {/* Descuento general */}
        <div className="flex items-center gap-2">
          <span className="text-sm text-gray-600 dark:text-gray-400">Descuento</span>
          <div className="flex-1 relative">
            <span className="absolute left-2 top-1/2 -translate-y-1/2 text-xs text-gray-500">S/</span>
            <input
              type="number"
              min={0}
              max={subtotal()}
              step={0.50}
              value={descuentoGeneral || ''}
              onChange={e => setDescuentoGeneral(parseFloat(e.target.value) || 0)}
              className="w-full pl-7 pr-2 py-1 text-sm border border-gray-300 dark:border-gray-600 rounded bg-white dark:bg-gray-800 dark:text-white text-right"
              placeholder="0.00"
            />
          </div>
        </div>

        <div className="flex justify-between font-bold text-lg text-gray-900 dark:text-white border-t dark:border-gray-700 pt-2">
          <span>TOTAL</span>
          <span className="text-blue-600 dark:text-blue-400">S/ {total().toFixed(2)}</span>
        </div>
      </div>
    </div>
  )
}
