import { create } from 'zustand'
import type { Cliente, ItemCarrito, PagoVenta, ProductoVariante } from '../types'
import { MetodoPago, TipoComprobante } from '../types'

interface CartState {
  items: ItemCarrito[]
  cliente: Cliente | null
  descuentoGeneral: number
  tipoComprobante: TipoComprobante
  pagos: PagoVenta[]

  agregarItem: (variante: ProductoVariante, cantidad?: number) => void
  quitarItem: (varianteId: string) => void
  actualizarCantidad: (varianteId: string, cantidad: number) => void
  aplicarDescuentoItem: (varianteId: string, descuento: number) => void
  setCliente: (cliente: Cliente | null) => void
  setDescuentoGeneral: (d: number) => void
  setTipoComprobante: (t: TipoComprobante) => void
  agregarPago: (pago: PagoVenta) => void
  quitarPago: (metodo: MetodoPago) => void
  limpiar: () => void

  subtotal: () => number
  total: () => number
  totalPagado: () => number
  vuelto: () => number
}

export const useCartStore = create<CartState>((set, get) => ({
  items: [],
  cliente: null,
  descuentoGeneral: 0,
  tipoComprobante: TipoComprobante.Boleta,
  pagos: [],

  agregarItem: (variante, cantidad = 1) => {
    const items = get().items
    const existe = items.find(i => i.variante.id === variante.id)
    if (existe) {
      set({
        items: items.map(i =>
          i.variante.id === variante.id
            ? { ...i, cantidad: i.cantidad + cantidad, subtotal: (i.cantidad + cantidad) * i.precioUnitario - i.descuento }
            : i
        )
      })
    } else {
      set({
        items: [...items, {
          variante,
          cantidad,
          precioUnitario: variante.precioVenta,
          descuento: 0,
          subtotal: variante.precioVenta * cantidad
        }]
      })
    }
  },

  quitarItem: varianteId =>
    set({ items: get().items.filter(i => i.variante.id !== varianteId) }),

  actualizarCantidad: (varianteId, cantidad) =>
    set({
      items: get().items.map(i =>
        i.variante.id === varianteId
          ? { ...i, cantidad, subtotal: cantidad * i.precioUnitario - i.descuento }
          : i
      )
    }),

  aplicarDescuentoItem: (varianteId, descuento) =>
    set({
      items: get().items.map(i =>
        i.variante.id === varianteId
          ? { ...i, descuento, subtotal: i.cantidad * i.precioUnitario - descuento }
          : i
      )
    }),

  setCliente: cliente => set({ cliente }),
  setDescuentoGeneral: descuentoGeneral => set({ descuentoGeneral }),
  setTipoComprobante: tipoComprobante => set({ tipoComprobante }),

  agregarPago: pago =>
    set({ pagos: [...get().pagos.filter(p => p.metodo !== pago.metodo), pago] }),

  quitarPago: metodo =>
    set({ pagos: get().pagos.filter(p => p.metodo !== metodo) }),

  limpiar: () => set({
    items: [], cliente: null, descuentoGeneral: 0,
    tipoComprobante: TipoComprobante.Boleta, pagos: []
  }),

  subtotal: () => get().items.reduce((s, i) => s + i.subtotal, 0),
  total: () => Math.max(0, get().subtotal() - get().descuentoGeneral),
  totalPagado: () => get().pagos.reduce((s, p) => s + p.monto, 0),
  vuelto: () => Math.max(0, get().totalPagado() - get().total())
}))
