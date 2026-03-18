using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.Cat
{
    internal class CategoryCRUD
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Myconnection"].ToString());
       public void Addcat(Category c)
        {
            con.Open();
            SqlCommand cmd=new SqlCommand("insert into categories values ('" +c.Name+ "')",con);
            cmd.ExecuteNonQuery();
            con.Close();    
        }
        public void Updatecat(Category c)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update categories set [name]='" + c.Name + "' where id ='" + c.Id + "'", con);
                cmd.ExecuteNonQuery();
                Console.WriteLine( "Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error", ex.Message);
            }
            finally
            {
                con.Close();
            }

        }
        public void Deletecat(Category c)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from categories where id= '" + c.Id + "'", con);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Success");
            }
            catch (Exception ex) { 
            Console.WriteLine ("Error", ex.Message);
            }
            finally
            {
                con.Close(); 
            }
        
        }
        public List<Category> Readcat()
        {
            SqlDataAdapter sd=new SqlDataAdapter("select * from categories",con);
            DataTable dt = new DataTable();

            sd.Fill(dt);
            List<Category> l = new List<Category>();
            foreach (DataRow dr in dt.Rows)
            {

                Category c = new Category();
                c.Id = int.Parse(dr["Id"].ToString());
                c.Name = dr["Name"].ToString();
                l.Add(c);
            }
            return l;
        }
    }
}
