using System.Net.Sockets;

namespace practicaltask
{
    public partial class Form1 : Form
    {
        private string selectedFilePath = "";
        private string serverIP = "127.0.0.1";
        private int serverPort = 5000;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select a file to compress";
            openFileDialog.Filter = "All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog.FileName;
                txtFilePath.Text = selectedFilePath;
                lblStatus.Text = "Status: File selected";
                Log("File selected: " + selectedFilePath);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (selectedFilePath == "")
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            try
            {
                btnSend.Enabled = false;
                lblStatus.Text = "Status: Connecting to server...";
                Log("Connecting to server...");

                byte[] fileData = File.ReadAllBytes(selectedFilePath);
                Log($"File size: {fileData.Length} bytes");

                TcpClient client = new TcpClient();
                await client.ConnectAsync(serverIP, serverPort);
                NetworkStream stream = client.GetStream();

                lblStatus.Text = "Status: Sending file...";
                Log("Sending file to server...");

                // ≈—”«· ÕÃ„ «·„·›
                byte[] sizeBytes = BitConverter.GetBytes((long)fileData.Length);
                await stream.WriteAsync(sizeBytes, 0, 8);

                // ≈—”«· «·„·›
                await stream.WriteAsync(fileData, 0, fileData.Length);
                Log("File sent successfully");

                lblStatus.Text = "Status: Waiting for compressed file...";

                // «” ﬁ»«· ÕÃ„ «·„·› «·„÷€Êÿ
                byte[] compSizeBuffer = new byte[8];
                await stream.ReadAsync(compSizeBuffer, 0, 8);
                long compressedSize = BitConverter.ToInt64(compSizeBuffer, 0);
                Log($"Compressed size: {compressedSize} bytes");

                // «” ﬁ»«· «·„·› «·„÷€Êÿ
                byte[] compressedData = new byte[compressedSize];
                int totalRead = 0;
                while (totalRead < compressedSize)
                {
                    int read = await stream.ReadAsync(compressedData, totalRead, (int)(compressedSize - totalRead));
                    if (read == 0) break;
                    totalRead += read;
                }

                // Õ›Ÿ «·„·› «·„÷€Êÿ
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "Save compressed file";
                saveFileDialog.FileName = Path.GetFileName(selectedFilePath) + ".gz";
                saveFileDialog.Filter = "GZ Files (*.gz)|*.gz";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, compressedData);
                    lblStatus.Text = "Status: File saved successfully!";
                    Log("Compressed file saved: " + saveFileDialog.FileName);
                    MessageBox.Show("File compressed and saved successfully!");
                }

                client.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Error!";
                Log("Error: " + ex.Message);
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private void Log(string message)
        {
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            rtbLog.ScrollToCaret();
        }

        private void btnBrowse_Click_1(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select a file to compress";
            openFileDialog.Filter = "All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog.FileName;
                txtFilePath.Text = selectedFilePath;
                lblStatus.Text = "Status: File selected";
                Log("File selected: " + selectedFilePath);
            }

        }

        private async void btnSend_Click_1(object sender, EventArgs e)
        {
            if (selectedFilePath == "")
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            try
            {
                btnSend.Enabled = false;
                lblStatus.Text = "Status: Connecting to server...";
                Log("Connecting to server...");

                byte[] fileData = File.ReadAllBytes(selectedFilePath);
                Log($"File size: {fileData.Length} bytes");

                TcpClient client = new TcpClient();
                await client.ConnectAsync(serverIP, serverPort);
                NetworkStream stream = client.GetStream();

                lblStatus.Text = "Status: Sending file...";
                Log("Sending file to server...");

                byte[] sizeBytes = BitConverter.GetBytes((long)fileData.Length);
                await stream.WriteAsync(sizeBytes, 0, 8);

                await stream.WriteAsync(fileData, 0, fileData.Length);
                Log("File sent successfully");

                lblStatus.Text = "Status: Waiting for compressed file...";

                byte[] compSizeBuffer = new byte[8];
                await stream.ReadAsync(compSizeBuffer, 0, 8);
                long compressedSize = BitConverter.ToInt64(compSizeBuffer, 0);
                Log($"Compressed size: {compressedSize} bytes");

                byte[] compressedData = new byte[compressedSize];
                int totalRead = 0;
                while (totalRead < compressedSize)
                {
                    int read = await stream.ReadAsync(compressedData, totalRead, (int)(compressedSize - totalRead));
                    if (read == 0) break;
                    totalRead += read;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "Save compressed file";
                saveFileDialog.FileName = Path.GetFileName(selectedFilePath) + ".gz";
                saveFileDialog.Filter = "GZ Files (*.gz)|*.gz";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, compressedData);
                    lblStatus.Text = "Status: File saved successfully!";
                    Log("Compressed file saved: " + saveFileDialog.FileName);
                    MessageBox.Show("File compressed and saved successfully!");
                }

                client.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Error!";
                Log("Error: " + ex.Message);
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
    }
}
