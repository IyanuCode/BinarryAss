using System;


namespace BinarryAss.RepositoryPattern
{
    public class BinaryClass
    {
        private readonly IBinary _binary;

        public BinaryClass(IBinary binary)
        {
            _binary = binary;
        }





        /* --------------------------------------------------SETUP TABLE-----------------------------------------------------*/
        public void SetUpTable()
        {
            string? tableName;
            while (true)
            {
                Console.Write("Enter table name (max 15 characters, no digits or special characters): ");
                tableName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(tableName) || tableName.Length > 15 || !tableName.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid table name. Table name must be non-empty, not more than 15 characters, and contain no digits or special characters.");
                }
                else
                {
                    _binary.CreateTable(tableName);
                    Console.WriteLine($"Table '{tableName}' created successfully.");
                    break;
                }

            }

        }

        /*---------------------------------------------------INSERT IMAGE TO DB------------------------------------------------- */
        public void SetUpImageInsertion()
        {
            _binary.InsertBinaryImgToDB();
            Console.WriteLine("Image inserted into table successfully");
        }

        /*---------------------------------------------------GET IMAGE BY ID------------------------------------------------- */
        public void SetUpGetImageById()
        {
            _binary.GetBinaryImgById();
            Console.WriteLine("Image retrieved from table successfully");
        }

        /*---------------------------------------------------DELETE IMAGE BY ID------------------------------------------------- */
        public void SetUpDeleteImageById()
        {
            _binary.DeleteBinaryImgById();
            Console.WriteLine("Image deleted from table successfully");
        }



    }
}