using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace BL
{
    public class Empleado
    {
        private readonly DL.ProyectoNominaContext _context;

        public Empleado(DL.ProyectoNominaContext context)
        {
            _context = context;
        }

        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                var query = _context.EmpleadoGetAllDTO.FromSqlRaw("EmpleadoGetAll").ToList();

                if (query != null)
                {
                    result.Objects = new List<object>();
                    foreach (var item in query)
                    {
                        ML.Empleado empleado = new ML.Empleado();
                        empleado.Departamento = new ML.Departamento();

                        empleado.IdEmpleado = item.IdEmpleado;
                        empleado.Nombre = item.Nombre;
                        empleado.ApellidoPaterno = item.ApellidoPaterno;
                        empleado.ApellidoMaterno = item.ApellidoMaterno;
                        empleado.FechaNacimiento = item.FechaNacimiento;
                        empleado.RFC = item.RFC;
                        empleado.NSS = item.NSS;
                        empleado.CURP = item.CURP;
                        empleado.FechaIngreso = item.FechaIngreso;
                        empleado.Departamento.IdDepartamento = item.IdDepartamento;
                        empleado.Departamento.Descripcion = item.Descripcion;
                        empleado.SalarioBase = item.SalarioBase;
                        empleado.NoFaltas = item.NoFaltas;
                        empleado.Imagen = item.Imagen;

                        result.Objects.Add(empleado);
                    }
                    result.Correct = true;
                }
            }

            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesaage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public ML.Result Add(ML.Empleado empleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                var query = _context.Database.ExecuteSqlRaw(@"EXEC EmpleadoAdd 
                @Nombre,
                @ApellidoPaterno,
                @ApellidoMaterno,
                @FechaNacimiento,
                @RFC,
                @NSS,
                @CURP,
                @FechaIngreso,
                @IdDepartamento,
                @SalarioBase,
                @NoFaltas,
                @Imagen",
                new SqlParameter("Nombre", empleado.Nombre),
                new SqlParameter("ApellidoPaterno", empleado.ApellidoPaterno),
                new SqlParameter("ApellidoMaterno", empleado.ApellidoMaterno),
                new SqlParameter("FechaNacimiento", empleado.FechaNacimiento),
                new SqlParameter("RFC", empleado.RFC),
                new SqlParameter("NSS", empleado.NSS),
                new SqlParameter("CURP", empleado.CURP),
                new SqlParameter("FechaIngreso", empleado.FechaIngreso),
                new SqlParameter("IdDepartamento", empleado.Departamento.IdDepartamento),
                new SqlParameter("SalarioBase", empleado.SalarioBase),
                new SqlParameter("NoFaltas", empleado.NoFaltas),
                new SqlParameter("Imagen", empleado.Imagen)
                );

                //_context.Database.ExecuteSqlRaw($"EXEC EmpleadoAdd @Nombre = {empleado.Nombre}, @ApellidoPaterno = {empleado.ApellidoPaterno}, @ApellidoMaterno = {empleado.ApellidoMaterno}, @FechaNacimiento = {empleado.FechaNacimiento}, @RFC = {empleado.RFC}, @NSS = {empleado.NSS}, @CURP = {empleado.CURP}, @FechaIngreso = {empleado.FechaIngreso}, @IdDepartamento = {empleado.Departamento.IdDepartamento}, @SalarioBase = {empleado.SalarioBase}, @NoFaltas = {empleado.NoFaltas}, @Imagen = {empleado.Imagen}");   

                if (query > 0)
                {
                    result.Correct = true;
                    result.Object = empleado;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMesaage = "No se insertó el empleado";

                }}
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesaage = ex.Message;
                result.Ex = ex;
            }

           return result;
        }

        public ML.Result GetById(int IdEmpleado)
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = (from empleadoDB in _context.Empleados
                             where empleadoDB.IdEmpleado == IdEmpleado
                             select empleadoDB).SingleOrDefault();
              
                if (query != null)
                {
                    ML.Empleado empledo = new ML.Empleado();
                    empledo.Departamento = new ML.Departamento();

                    empledo.Nombre = query.Nombre;
                    empledo.ApellidoPaterno = query.ApellidoPaterno;
                    empledo.ApellidoMaterno = query.ApellidoMaterno;
                    empledo.FechaNacimiento = query.FechaNacimiento.ToString();
                    empledo.RFC = query.Rfc;
                    empledo.NSS = Convert.ToInt32(query.Nss);
                    empledo.CURP = query.Curp;
                    empledo.FechaIngreso = query.FechaIngreso.ToString();
                    empledo.Departamento.IdDepartamento = Convert.ToInt32(query.IdDepartamento);
                    empledo.SalarioBase = Convert.ToDecimal(query.SalarioBase);
                    empledo.NoFaltas = Convert.ToInt32(query.NoFaltas);
                    empledo.Imagen = query.Imagen;
                    
                    result.Object = empledo;
                    result.Correct = true;


                }


            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesaage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public ML.Result Update(ML.Empleado empleado)
        {
            ML.Result result = new ML.Result();

            var query = (from empleadoDB in _context.Empleados
                         where empleadoDB.IdEmpleado == empleado.IdEmpleado
                         select empleadoDB).SingleOrDefault();

            if (query != null)
            {
                query.Nombre = empleado.Nombre;
                query.ApellidoPaterno = empleado.ApellidoPaterno;
                query.ApellidoMaterno = empleado.ApellidoMaterno;
                query.FechaNacimiento = DateOnly.TryParse(empleado.FechaNacimiento, out DateOnly fecha) ? fecha : default;
                query.Rfc = empleado.RFC;
                query.Nss = Convert.ToInt32(empleado.NSS);
                query.Curp = empleado.CURP;
                query.FechaIngreso = DateOnly.TryParse(empleado.FechaIngreso, out DateOnly fechai) ? fechai : default;
                query.IdDepartamento = empleado.Departamento.IdDepartamento;
                query.SalarioBase = Convert.ToDecimal(empleado.SalarioBase);
                query.NoFaltas = Convert.ToInt32(empleado.NoFaltas);
                query.Imagen = empleado.Imagen;

                int filasafectadas = _context.SaveChanges();
                if (filasafectadas > 0)
                {
                    result.Object = empleado;
                    result.Correct = true;

                }
            }
            else
            {
                result.Correct = false;
            }

            return result;
        }

        public ML.Result Delete(int IdEmpleado)
        {
            ML.Result result = new ML.Result();

            try
            {
                var var = (from usuaDB in _context.Usuarios
                           where usuaDB.IdEmpleado == IdEmpleado
                           select usuaDB).SingleOrDefault();
                if (var != null)
                {
                    _context.Usuarios.Remove(var);

                }
                var query = (from empleadoDB in _context.Empleados
                             where empleadoDB.IdEmpleado == IdEmpleado
                             select empleadoDB).SingleOrDefault();

                if (query != null)
                {
                    _context.Empleados.Remove(query);
                    int filasAfectadas = _context.SaveChanges();
                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMesaage = "No se pudo eliminar el registro";
                    }
                }

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMesaage = ex.Message;
            }


            return result;
        }
    }
}