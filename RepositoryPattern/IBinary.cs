using System;

namespace BinarryAss.RepositoryPattern
{
/* 
    ASSIGNMENT
    Create an application that store a file in db in binary format, using memory stream, convert the file to binary data and store it in the db.
*/
    public interface IBinary
    {
        string CreateTable(string TableName);
        string InsertBinaryImgToDB();
        string DeleteBinaryImgById();
        string GetBinaryImgById();
    }
}