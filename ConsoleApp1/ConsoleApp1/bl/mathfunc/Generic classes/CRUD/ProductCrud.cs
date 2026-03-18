using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.bl.mathfunc.Generic_classes.Cat;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.CRUD
{
    internal class ProductCrud
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Myconnection"].ToString());
        public string AddP(Product p)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into products values (@name,@catagid)", con);
                cmd.Parameters.AddWithValue("@name", p.Pname);
                cmd.Parameters.AddWithValue("@catagid", p.Catagid);
                cmd.ExecuteNonQuery();
                return "Added successfully";
            }
            catch (Exception ex) { return ex.Message; }
            finally { con.Close(); }
        }

        public Product UpdateP(Product p)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update products set name=@name,catagid=@catagid where pid=@pid",con);
                cmd.Parameters.AddWithValue("@name", p.Pname);
                cmd.Parameters.AddWithValue("@catagid", p.Catagid);
                cmd.Parameters.AddWithValue("@pid", p.Pid);
                cmd.ExecuteNonQuery();
                return p;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally { con.Close(); }    
        }
        public string DeleteP(Product p)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from products where pid=@pid", con);
                cmd.Parameters.AddWithValue("@pid",p.Pid);
                cmd.ExecuteNonQuery();
                return "DEleted successfully";
            }
            catch (Exception ex) { return ex.Message; }
            finally { con.Close(); }    
        }

        public List<Product> GetP()
        {
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("select * from products",con);
                DataTable d = new DataTable();

                da.Fill(d);
                List<Product> l = new List<Product>();
                foreach(DataRow dr in d.Rows)
                {
                    Product p = new Product();
                    p.Pid = int.Parse(dr["Pid"].ToString());
                    p.Pname = dr["Name"].ToString();
                    p.Catagid = int.Parse(dr["Catagid"].ToString());
                    l.Add(p);
                }
                return l;
            }
            catch(Exception e) { throw new Exception( e.Message); }
            finally { con.Close(); }
        }

    }
}
