using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class BackupController : BaseMainApiController
    {
        [HttpPost]
        public IActionResult BackupDatabase(string path)
        {
            //install this library: Microsoft.Data.SqlClient
            //install this library: Microsoft.SqlServer.Management.Smo
            try
            {
                // Generate a unique file name for the backup file
                string fileName = $"backup_{DateTime.Now:yyyyMMddHHmmss}.bac";

                // Combine the specified path with the file name
                string backupFilePath = Path.Combine(path, fileName);

                // Perform the backup process (replace with your actual backup logic)
                // For example, if you are using SQL Server, you can use the SQL Server Management Objects (SMO) library
                // Here's a simplified example using the SMO library:
                // using Microsoft.SqlServer.Management.Smo;
                // var server = new Server("<your server name>");
                //var backup = new Backup { Action = BackupActionType.Database, Database = "<your database name>" };
                // backup.Devices.AddDevice(backupFilePath, DeviceType.File);
                // backup.SqlBackup(server);

                // Simulating the backup process by creating a dummy file
                // Replace this with your actual backup logic
                using (var fileStream = new FileStream(backupFilePath, FileMode.CreateNew))
                {
                    byte[] data = new byte[] { 0x41, 0x53, 0x50, 0x2E, 0x4E, 0x45, 0x54, 0x20, 0x2D, 0x2D, 0x20, 0x44, 0x75, 0x6D, 0x6D, 0x79 }; // ASCII representation of "ASP.NET -- Dummy"
                    fileStream.Write(data, 0, data.Length);
                }

                // Return the backup file for download
                byte[] fileBytes = System.IO.File.ReadAllBytes(backupFilePath);
                return File(fileBytes, "application/octet-stream", fileName);


                //or
                // Generate a unique file name for the backup file
                //string fileName = $"backup_{DateTime.Now:yyyyMMddHHmmss}.bak";

                //// Combine the specified path with the file name
                //string backupFilePath = Path.Combine(path, fileName);

                //// Create a new SqlConnection using the provided connection string
                //using (var connection = new SqlConnection("server=DESKTOP-5C96VC9;database=testpls_Logix;Trusted_Connection=yes;TrustServerCertificate=True;"))
                //{
                //    // Connect to the SQL Server instance
                //    connection.Open();

                //    // Create a new Server object using the SqlConnection
                //    var server = new Server(new ServerConnection(connection));

                //    // Create a new Backup object
                //    var backup = new Backup
                //    {
                //        Action = BackupActionType.Database,
                //        Database = connection.Database,
                //        Initialize = true,
                //        Checksum = true
                //    };

                //    // Set the backup device type and file name
                //    backup.Devices.AddDevice(backupFilePath, DeviceType.File);

                //    // Perform the backup operation
                //    backup.SqlBackup(server);

                //    // Disconnect from the SQL Server instance
                //    connection.Close();
                //}

                //// Return the backup file for download
                //byte[] fileBytes = System.IO.File.ReadAllBytes(backupFilePath);
                //return File(fileBytes, "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur during the backup process
                return BadRequest($"Backup failed: {ex.Message}");
            }
        }
    }
}
