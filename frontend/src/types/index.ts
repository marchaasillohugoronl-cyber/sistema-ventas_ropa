export interface ProductoVariante {
  id: string
  productoId: string
  productoNombre: string
  marca?: string
  temporada?: string
  talla: string
  color: string
  precioVenta: number
  costoPromedio: number
  stock: number
  codigoBarras?: string
  fotoUrl?: string
  bajoStockMinimo: boolean
}

export interface Cliente {
  id: string
  nombreCompleto: string
  numeroDocumento: string
  telefono?: string
  puntosAcumulados: number
  totalGastado: number
  totalCompras: number
  ultimaCompra?: string
  codigoQr: string
}

export interface ItemCarrito {
  variante: ProductoVariante
  cantidad: number
  precioUnitario: number
  descuento: number
  subtotal: number
}

export enum MetodoPago {
  Efectivo = 1,
  TarjetaCredito = 2,
  TarjetaDebito = 3,
  Yape = 4,
  Plin = 5,
  Transferencia = 6
}

export enum TipoComprobante {
  Boleta = 1,
  Factura = 2
}

export interface PagoVenta {
  metodo: MetodoPago
  monto: number
  referencia?: string
}

export interface VentaResponse {
  ventaId: string
  numeroVenta: string
  total: number
  igv: number
  numeroComprobante?: string
  comprobanteId?: string
}

export interface DashboardData {
  ventasHoy: number
  transaccionesHoy: number
  ticketPromedio: number
  ventasSemana: number
  ventasMes: number
  crecimientoMes: number
  productosBajoStock: number
  clientesNuevosHoy: number
  topProductos: TopProducto[]
  ventasPorHora: PorHora[]
}

export interface TopProducto {
  nombre: string
  talla: string
  color: string
  vendidos: number
  total: number
}

export interface PorHora {
  hora: number
  total: number
  transacciones: number
}

export interface ResumenVenta {
  id: string
  numeroVenta: string
  fechaVenta: string
  clienteNombre?: string
  total: number
  estado: number
  numeroComprobante?: string
}

export interface VentasDia {
  totalVentas: number
  numeroTransacciones: number
  ticketPromedio: number
  totalEfectivo: number
  totalYape: number
  totalPlin: number
  totalTarjeta: number
  totalTransferencia: number
  ventas: ResumenVenta[]
}

export interface Usuario {
  id: string
  nombre: string
  email: string
  rol: string
  sucursalId?: string
  sucursalNombre?: string
}
