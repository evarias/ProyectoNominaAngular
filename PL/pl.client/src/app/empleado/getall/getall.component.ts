import { Component, OnInit } from '@angular/core';
import { EmpleadoService } from '../../services/empleado.service';

@Component({
  selector: 'app-getall',
  standalone: false,
  templateUrl: './getall.component.html',
  styleUrl: './getall.component.css'
})
export class GetallComponent implements OnInit {
  empleados: any[] = [];

  constructor(private empleadoService: EmpleadoService) { }
  ngOnInit() {
    this.getEmpleados();
  }

  getEmpleados() {
    this.empleadoService.getEmpleados().subscribe({
      next: (res: any) => {
        this.empleados = res.objects;
        console.log(this.empleados);
      }
    })
  }

}

