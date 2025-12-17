import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { GetallComponent } from './empleado/getall/getall.component'
import { FormComponent } from './empleado/form/form.component'

const routes: Routes = [
  { path: 'empleado', component: GetallComponent },
  { path: 'forms/:idempleado', component: FormComponent },
  { path: 'forms', component: FormComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
