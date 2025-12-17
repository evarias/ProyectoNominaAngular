import { Component, OnInit } from '@angular/core';
import { Empleado } from '../../Model/empleado.model';
import { ActivatedRoute, Route } from '@angular/router';
import { EmpleadoService } from '../../services/empleado.service';
import { Result } from '../../Model/result.model';

@Component({
  selector: 'app-form',
  standalone: false,
  templateUrl: './form.component.html',
  styleUrl: './form.component.css'
})
export class FormComponent implements OnInit {

  empleado: Empleado | null = null;

  constructor(private route: ActivatedRoute, private empleadoService: EmpleadoService) { }

  ngOnInit() 
  {
    const idEmpleado = this.route.snapshot.paramMap.get('IdEmpleado');
    console.log(idEmpleado);

    if (idEmpleado && +idEmpleado > 0) {
      this.getEmpleadoById(+idEmpleado);
    }
    else {
      this.empleado = null;
    }
    
  }

  getEmpleadoById(IdEmpleado: number) {
    this.empleadoService.getEmpleadoById(IdEmpleado).subscribe({
      next: (res: Result) => {
        console.log(res);
        this.empleado = res.Object;
      }
    });
  }
   

}
