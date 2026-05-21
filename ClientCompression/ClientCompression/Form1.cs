using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClientCompression
{
    public partial class Form1 : Form
    {
        TcpClient client = new TcpClient();
        NetworkStream stream;
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog =
                  new OpenFileDialog();

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string filePath = dialog.FileName;

                richTextBox1.Text += "Reading file\n";
                byte[] fileBytes = File.ReadAllBytes(filePath);
                byte[] sizeBytes = BitConverter.GetBytes(fileBytes.Length);

                await stream.WriteAsync(sizeBytes, 0, sizeBytes.Length);

                richTextBox1.Text += "Sending file\n";

                await stream.WriteAsync(fileBytes, 0, fileBytes.Length);



                 // Receving

                byte[] compressedSizeBuffer =new byte[4];

                await stream.ReadAsync(compressedSizeBuffer,0,compressedSizeBuffer.Length);

                int compressedSize =BitConverter.ToInt32(compressedSizeBuffer,0);

                
                byte[] compressedBytes =new byte[compressedSize];

                int totalRead = 0;

                    richTextBox1.Text += "Receiving compressed file\n";

                while (totalRead < compressedSize)
                {
                    int read =
                        await stream.ReadAsync(compressedBytes,totalRead,(compressedSize - totalRead));

                    if (read == 0)
                        break;

                    totalRead += read;

                }

                string savePath = Path.Combine(Path.GetDirectoryName(filePath),"compressed.gz");

                 File.WriteAllBytes(savePath,compressedBytes);

                
                   richTextBox1.Text += "Compressed file received\n";
            }
            catch (Exception ex) 
            { 
                richTextBox1.Text += ex.Message;            
            }


        }

        private async void button2_Click(object sender, EventArgs e)
        {
            try
            {
                await client.ConnectAsync(IPAddress.Parse("127.0.0.1"), 5000);
                stream = client.GetStream();
                richTextBox1.Text += "Connected Successfuly\n";
            }
            catch {
                richTextBox1.Text += "Connection Error \n";
            }
        }
    }
}
