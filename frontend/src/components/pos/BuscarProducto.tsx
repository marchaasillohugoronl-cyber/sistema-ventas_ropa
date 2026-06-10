import { useState, useRef } from 'react'
import { Search, Barcode } from 'lucide-react'
import { buscarProductos } from '../../services/api'
import { useCartStore } from '../../stores/cartStore'
import type { ProductoVariante } from '../../types'

export function BuscarProducto() {
  const [termino, setTermino] = useState('')
  const [resultados, setResultados] = useState<ProductoVariante[]>([])
  const [buscando, setBuscando] = useState(false)
  const inputRef = useRef<HTMLInputElement>(null)
  const agregarItem = useCartStore(s => s.agregarItem)

  const buscar = async (valor: string) => {
    setTermino(valor)
    if (valor.length < 2) { setResultados([]); return }
    setBuscando(true)
    try {
      const esCodigoBarras = /^\d{8,13}$/.test(valor)
      const data = await buscarProductos(
        esCodigoBarras ? { codigoBarras: valor } : { nombre: valor }
      )
      setResultados(data)
      // Si escáner devuelve 1 resultado exacto, agregar inmediatamente
      if (esCodigoBarras && data.length === 1) {
        agregarItem(data[0])
        setTermino('')
        setResultados([])
        inputRef.current?.focus()
      }
    } finally {
      setBuscando(false)
    }
  }

  const seleccionar = (v: ProductoVariante) => {
    agregarItem(v)
    setTermino('')
    setResultados([])
    inputRef.current?.focus()
  }

  return (
    <div className="relative">
      <div className="flex items-center gap-2 bg-white dark:bg-gray-800 border border-gray-300 dark:border-gray-600 rounded-lg px-3 py-2 shadow-sm">
        <Barcode className="text-gray-400" size={18} />
        <input
          ref={inputRef}
          type="text"
          value={termino}
          onChange={e => buscar(e.target.value)}
          placeholder="Código de barras, nombre o talla..."
          className="flex-1 outline-none bg-transparent text-sm dark:text-white"
          autoFocus
        />
        {buscando && <div className="w-4 h-4 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />}
        {!buscando && <Search className="text-gray-400" size={16} />}
      </div>

      {resultados.length > 0 && (
        <div className="absolute z-50 top-full left-0 right-0 mt-1 bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 rounded-lg shadow-xl max-h-72 overflow-y-auto">
          {resultados.map(v => (
            <button
              key={v.id}
              onClick={() => seleccionar(v)}
              className="w-full flex items-center gap-3 px-4 py-3 hover:bg-blue-50 dark:hover:bg-gray-700 text-left border-b border-gray-100 dark:border-gray-700 last:border-0"
            >
              {v.fotoUrl
                ? <img src={v.fotoUrl} alt={v.productoNombre} className="w-10 h-10 object-cover rounded" />
                : <div className="w-10 h-10 bg-gray-200 dark:bg-gray-600 rounded flex items-center justify-center text-xs text-gray-500">IMG</div>
              }
              <div className="flex-1 min-w-0">
                <p className="font-medium text-sm text-gray-900 dark:text-white truncate">{v.productoNombre}</p>
                <p className="text-xs text-gray-500 dark:text-gray-400">
                  Talla: <span className="font-semibold">{v.talla}</span>
                  &nbsp;· Color: <span className="font-semibold">{v.color}</span>
                  &nbsp;· Stock: <span className={v.bajoStockMinimo ? 'text-red-500 font-bold' : 'font-semibold'}>{v.stock}</span>
                </p>
              </div>
              <span className="text-blue-600 dark:text-blue-400 font-bold text-sm whitespace-nowrap">
                S/ {v.precioVenta.toFixed(2)}
              </span>
            </button>
          ))}
        </div>
      )}
    </div>
  )
}
