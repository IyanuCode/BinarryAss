using System;
using BinarryAss.RepositoryPattern;


namespace BinarryAss
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BinaryClass binaryClass = new BinaryClass(new Binary());
            //binaryClass.SetUpTable();

            //binaryClass.SetUpImageInsertion();

            //binaryClass.SetUpGetImageById();

            binaryClass.SetUpDeleteImageById();


        }
    }
}