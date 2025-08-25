using System;
using dbAssignmnet;
using Npgsql;


namespace BinarryAss.RepositoryPattern
{
    /* 
    ASSIGNMENT
    Create an application that store a file in db in binary format, using memory stream, convert the file to binary data and store it in the db.
    */

    public class Binary : IBinary
    {
        /* --------------------------------------------------CREATE TABLE-----------------------------------------------------*/

        public string CreateTable(string TableName)
        {
            try
            {
                string sql = $@"CREATE TABLE IF NOT EXISTS {TableName}(
            Id SERIAL PRIMARY KEY,
            FileName VARCHAR,
            FileByte BYTEA,
            FileString VARCHAR
            )";
                var conn = Configuration.ConMethod();
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                return $"Creating Table Error: {ex.Message}";
            }

            string msg = $"Table {TableName} created successfully";
            return msg;
        }

        /* --------------------------------------------------InsertBinaryImgToDB-----------------------------------------------------*/
        public string InsertBinaryImgToDB()
        {
            string? tableName;
            string file = "imgOne.avif";
            byte[] fileBytes = File.ReadAllBytes(file);
            string fileName = Path.GetFileName(file);
            string fileString = Convert.ToBase64String(fileBytes); //this is for the string file that emphasis was laid on


            //checking if file exist
            if (File.Exists(file))
            {

                //tableName
                while (true)
                {
                    Console.Write("Enter table name (max 15 characters, no digits or special characters): ");
                    tableName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(tableName) || tableName.Length > 15 || !tableName.All(char.IsLetter))
                    {
                        Console.WriteLine("Invalid table name! Table name must be non-empty, not more than 15 characters, and contain no digits or special characters.");
                    }
                    else
                    {
                        break;
                    }

                }





                try
                {
                    //putting the file into the memory stream accordign to my assignment requirement
                    using (MemoryStream ms = new MemoryStream(fileBytes))
                    {
                        string insertSql = $@" INSERT INTO ""{tableName}"" (FileName, FileByte, FileString) VALUES (@fileName, @fileByte, @fileString)  ";

                        using (var conn = Configuration.ConMethod())
                        {
                            using (var cmd = new NpgsqlCommand(insertSql, conn))
                            {
                                cmd.Parameters.AddWithValue("fileName", fileName);
                                cmd.Parameters.AddWithValue("fileByte", ms.ToArray());
                                cmd.Parameters.AddWithValue("fileString", fileString);
                                cmd.ExecuteNonQuery();
                            }
                        }


                    }
                }
                catch (Exception ex)
                {

                    return $"Insert Binary Image Error: {ex.Message}";
                }
            }
            else
            {
                Console.WriteLine("File to be written to db not found");
                return "Failed: file not found";
            }

            string msg = "Image binary inserted into DB successfully";
            return msg;
        }

        /* --------------------------------------------------GetBinaryImgById-----------------------------------------------------*/
        public string GetBinaryImgById()
        {
            string? tableName;
            int parsedId;
            string? Id;

            // ID
            while (true)
            {
                Console.Write("Enter Id of Record to be retrieved: ");
                Id = Console.ReadLine();
                if (int.TryParse(Id, out parsedId))
                    break;
                Console.WriteLine("Invalid Id: Id must be a number");
            }

            // TABLE NAME
            while (true)
            {
                Console.Write("Enter table name (max 15 characters, no digits or special characters): ");
                tableName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(tableName) || tableName.Length > 15 || !tableName.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid table name! Table name must be non-empty, not more than 15 characters, and contain no digits or special characters.");
                }
                else
                {
                    break;
                }

            }



            var conn = Configuration.ConMethod();
            string getSql = $@"SELECT * FROM ""{tableName}"" WHERE Id = @id";
            var cmd = new NpgsqlCommand(getSql, conn);
            cmd.Parameters.AddWithValue("id", parsedId);

            var reader = cmd.ExecuteReader();

            try
            {
                if (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string fileName = reader.GetString(1);
                    byte[] fileBytes = (byte[])reader["FileByte"];
                    string fileString = reader.GetString(3);

                    // Using MemoryStream to reconstruct the file
                    using (MemoryStream ms = new MemoryStream(fileBytes))
                    {
                        File.WriteAllBytes(fileName, ms.ToArray());
                    }
                    Console.WriteLine($"ID: {id}, FileName: {fileName}, FileString: {fileString} were retrieved successfully from the database.");
                    conn.Close();

                    return $"ID: {id}, with FileName: {fileName}, were retrieved successfully from the database.";
                }
                else
                {
                    Console.WriteLine("No record found with the specified ID.");
                    return "No record found with the specified ID.";
                }
            }
            catch (Exception ex)
            {

                return $" 'GetBinaryImgById Error'- Unable to retrieve binary image by ID: {ex.Message}";
            }
        }


        /* --------------------------------------------------DeleteBinaryImgById-----------------------------------------------------*/
        public string DeleteBinaryImgById()
        {
            string? tableName;
            string? Id;
            int parsedId;

            // TABLE NAME
            while (true)
            {
                Console.Write("Enter table name (max 15 characters, no digits or special characters): ");
                tableName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(tableName) || tableName.Length > 15 || !tableName.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid table name! Table name must be non-empty, not more than 15 characters, and contain no digits or special characters.");
                }
                else
                {
                    break;
                }
            }
            //Id
            while (true)
            {
                Console.Write("Enter Id of Record to be deleted: ");
                Id = Console.ReadLine();
                if (int.TryParse(Id, out parsedId))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Id: Id must be a number");
                }
            }

            try
            {
                string deleteSql = $@"DELETE FROM ""{tableName}"" WHERE Id = @id";
                var conn = Configuration.ConMethod();
                var cmd = new NpgsqlCommand(deleteSql, conn);
                cmd.Parameters.AddWithValue("id", parsedId);
                cmd.ExecuteNonQuery();
                conn.Close();
                return $"Record with Id {parsedId} deleted successfully from table {tableName}.";
            }
            catch (Exception ex)
            {

                return $"Delete Binary Image Error: {ex.Message}";
            }
           
        }

        /* --------------------------------------------------GetAll-----------------------------------------------------*/
      

        /* --------------------------------------------------UpdateBinaryImgById-----------------------------------------------------*/

    }
}