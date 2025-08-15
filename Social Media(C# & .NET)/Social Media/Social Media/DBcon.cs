using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Drawing;

namespace Social_Media
{
    class DBcon
    {

        private static string ConString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Rahi\OneDrive\Documents\projectDB.mdf;Integrated Security=True;Connect Timeout=30";
        


       public static String SetData(String Query)
        {
            try
            {
                SqlConnection con = new SqlConnection(ConString);
                con.Open();



                SqlCommand cmd = new SqlCommand(Query, con);

                

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return "Database Updated Succesfully";
                }
                else
                {
                    return "Data  not saved.";
                }



                

            }

            catch(Exception ex)
            {
                return "Error Occuerde while setting data in Databse";
            }
            


        }

        public static DataTable GetData(String Query)
        {
           try
            {
                SqlConnection con = new SqlConnection(ConString);
                con.Open();



                SqlCommand cmd = new SqlCommand(Query, con);


                SqlDataAdapter sda = new SqlDataAdapter(cmd);


                DataSet ds = new DataSet();

                sda.Fill(ds);

                DataTable dt = ds.Tables[0];


                return dt;

            }

            catch (Exception ex)
            {
                
                return null;
            }

        }


        public static String SetImage(byte [] image, string filePath, int UserId)
        {
            try
            {
                SqlConnection con = new SqlConnection(ConString);
                con.Open();


                string Query = "INSERT INTO ImageInfo (Image_Path, Image_Data, User_Id) VALUES (@ImagePath, @ImageData, @UserId);";

                SqlCommand cmd = new SqlCommand(Query, con);

                cmd.Parameters.AddWithValue("@ImagePath", filePath);
                cmd.Parameters.AddWithValue("@ImageData", image);
                cmd.Parameters.AddWithValue("@UserId", UserId);


              
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return "Database Updated Succesfully";
                }
                else
                {
                    return "Image not saved.";
                }
            }

            catch(Exception w)
            {
                return "Error happend while Setting Image";
            }
        }


        public static Image GetImage(int UserId)
        {

            Image image;


            try
            {
                SqlConnection con = new SqlConnection(ConString);
                
                    con.Open();

                    
                    string query = "SELECT Image_Data FROM ImageInfo WHERE User_Id = @UserId";
                    SqlCommand cmd = new SqlCommand(query, con);

                    
                        cmd.Parameters.AddWithValue("@UserId", UserId);

                        
                        byte[] imageData = (byte[])cmd.ExecuteScalar();

                        
                        if (imageData != null && imageData.Length > 0)
                        {

                                MemoryStream ms = new MemoryStream(imageData);

                                 image = Image.FromStream(ms);



                                 return image;
                            
                        }
                        else
                        {
                            return null;
                        }
                    
                
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public static String GetImagePath(int UserId)
        {

            String Query = "Select * from Imageinfo Where User_Id = " + UserId + ";";

            DataTable dt = GetData(Query);

            if(dt.Rows.Count == 0)
            {
                return null;
            }

            else
            {
                String imagePath = Convert.ToString(dt.Rows[0]["Image_Path"]);

                return imagePath;
            }
            



        }

    }
}
