import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Empleado } from './../Model/empleado.model';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { Result } from '../Model/result.model';

@Injectable({
  providedIn: 'root'
})
export class EmpleadoService {

  private getallUrl = 'https://localhost:7192/api/Empleado/GetAll';
  /* private getById = 'https://localhost:7192/api/Empleado/GetById';*/
  private addUrl = 'https://localhost:7192/api/Empleado/Add';

  constructor(private http: HttpClient) { }

  getEmpleados(): Observable<Result> {
    const empleados = this.http.get<Result>(this.getallUrl);
    return empleados
  }

  addEmpleado(empleado: Empleado): Observable<Result> {
    const add = this.http.post<Result>(this.addUrl, empleado);
    return add
  }

  getEmpleadoById(IdEmpleado: number): Observable<any> {
    return this.http.get<Empleado>(`https://localhost:7192/api/Empleado/GetById/${IdEmpleado}`);
  }
}
