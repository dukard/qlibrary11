using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using intra_library;
using System.Threading.Tasks;

namespace qlibrary11
{
    public class qfunciones11
    {
        public DataTable dt;
        public String error;

        public bool show_facebook(String marca, String agencia)
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from Talarmasemail with (nolock) where marc='" + marca + "' and agen='" + agencia + "' order by marc,agen"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool editar_facebook(int ids, String gg, String gv, String gs, String calidad, String e1, String e2)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update Talarmasemail set gg='" + gg + "',gv='" + gv + "',gs='" + gs + "',calidad='" + calidad + "',extra1='" + e1 + "',extra2='" + e2 + "' where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error editar Talarmasemail: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool show_facebook2(String marca, String agencia)
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from Talarmasemail2 with (nolock) where marc='" + marca + "' and agen='" + agencia + "' order by marc,agen"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool editar_facebook2(int ids, String gg, String gv, String gs, String calidad, String e1, String e2)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update Talarmasemail2 set gg='" + gg + "',gv='" + gv + "',gs='" + gs + "',calidad='" + calidad + "',extra1='" + e1 + "',extra2='" + e2 + "' where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error editar Talarmasemail2: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }









    }
}
