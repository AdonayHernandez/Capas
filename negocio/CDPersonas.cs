using System;

namespace negocio
{
    public class CDPersonas
    {
        
        public bool ValidarUsuario(string usuario, string clave)
        {
          
            return string.Equals(usuario, "admin", StringComparison.OrdinalIgnoreCase)
                   && clave == "123";
        }
    }

    public class CNPersonas
    {
        private readonly CDPersonas dal = new CDPersonas();

        public bool Login(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                return false;

            return dal.ValidarUsuario(usuario, clave);
        }
    }
}
