import { Departamento } from './departamento.model'
export interface Empleado {
  idEmpleado: number
  nombre: string
  apellidoPaterno: string
  apellidoMaterno: string
  fechaNacimiento: string
  rfc: string
  nss: number
  curp: string
  fechaIngreso: string
  departamento: Departamento
  salarioBase: number
  noFaltas: number
  imagen: string
  empleados: any
}
