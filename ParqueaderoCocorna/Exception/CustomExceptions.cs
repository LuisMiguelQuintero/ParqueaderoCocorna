using System;

namespace ParqueaderoCocorna.Exception
{
    // Excepción base personalizada
    public class ParkingException : System.Exception
    {
        public string Code { get; set; }
        public object Data { get; set; }

        public ParkingException(string message)
            : base(message)
        {
            Code = "ERROR_GENERICO";
        }

        public ParkingException(string code, string message)
            : base(message)
        {
            Code = code;
        }

        public ParkingException(string code, string message, object data)
            : base(message)
        {
            Code = code;
            Data = data;
        }

        public override string ToString()
        {
            return $"[{Code}] {Message}";
        }
    }

    // Excepción: Placa ya existe
    public class PlateAlreadyExistsException : ParkingException
    {
        public PlateAlreadyExistsException(string plate)
            : base("PLATE_ALREADY_EXISTS",
                   $"La placa {plate} ya está registrada en el parqueadero",
                   plate)
        {
        }
    }

    // Excepción: Placa no encontrada
    public class PlateNotFoundException : ParkingException
    {
        public PlateNotFoundException(string plate)
            : base("PLATE_NOT_FOUND",
                   $"No existe registro de entrada para la placa: {plate}",
                   plate)
        {
        }
    }

    // Excepción: Credenciales inválidas
    public class InvalidCredentialsException : ParkingException
    {
        public InvalidCredentialsException(string email)
            : base("INVALID_CREDENTIALS",
                   "Correo o contraseña incorrectos",
                   email)
        {
        }
    }

    // Excepción: Acceso denegado
    public class AccessDeniedException : ParkingException
    {
        public AccessDeniedException(string user, string operation)
            : base("ACCESS_DENIED",
                   $"El usuario {user} no tiene permisos para {operation}")
        {
        }

        public AccessDeniedException(string message)
            : base("ACCESS_DENIED", message)
        {
        }
    }
}