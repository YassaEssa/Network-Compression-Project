using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServerCompression
{
    public partial class Form1 : Form
    {
        TcpListener server;

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            server = new TcpListener(IPAddress.Any, 5000);

            server.Start();
            while (true)
            {
                TcpClient client =await server.AcceptTcpClientAsync();

                _ = HandleClientAsync(client);
            }
        }
        async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();

                
                byte[] sizeBuffer = new byte[4];

                int totalRead = 0;

                while (totalRead < sizeBuffer.Length)
                {
                    int read = await stream.ReadAsync(sizeBuffer,totalRead,sizeBuffer.Length - totalRead);

                    if (read == 0) throw new Exception("Disconnected");

                    totalRead += read;
                }

                long fileSize =BitConverter.ToInt32(sizeBuffer,0);

                
                byte[] fileBytes = new byte[fileSize];

                totalRead = 0;

                while (totalRead < fileSize)
                {
                    int read = await stream.ReadAsync( fileBytes, totalRead,(int)(fileSize - totalRead));

                    if (read == 0)
                        break;

                    totalRead += read;
                }

                

                
                byte[] compressedBytes;

                using (MemoryStream output = new MemoryStream())
                {
                    using (GZipStream gzip = new GZipStream(output,CompressionMode.Compress))
                    {
                        await gzip.WriteAsync(fileBytes,0,fileBytes.Length);
                    }

                    compressedBytes = output.ToArray();
                }

              

                
                byte[] compressedSize = BitConverter.GetBytes(compressedBytes.Length);

                await stream.WriteAsync(compressedSize,0,compressedSize.Length);

                
                await stream.WriteAsync(compressedBytes, 0, compressedBytes.Length);

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }
    }
}
