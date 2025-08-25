using System;
using System.ComponentModel.DataAnnotations;

/* 
    ASSIGNMENT
    Create an application that store a file in db in binary format, using memory stream, convert the file to binary data and store it in the db.
*/

namespace BinarryAss.RepositoryPattern
{
    public class BinaryModel
    {
        public int Id { get; set; }
        public string? FileName { get; set; }
        public byte[]? FileByte { get; set; }
        public string? FileString{ get; set; }
    }
}