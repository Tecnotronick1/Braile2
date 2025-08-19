using System.IO.Ports;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;


namespace ImpresoraBraille
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort;
        private List<(double X, double Y)> braillePoints;
        public Form1()
        {
            InitializeComponent();

            string[] ports = SerialPort.GetPortNames();
            comPortComboBox.Items.AddRange(ports);

            serialPort = new SerialPort
            {
                BaudRate = 115200,
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                Encoding = Encoding.ASCII
            };

            braillePoints = new List<(double X, double Y)>();
            comPortComboBox.SelectedIndexChanged += ComPortComboBox_SelectedIndexChanged;

        }

        private async void ComPortComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }

            string selectedPort = comPortComboBox.SelectedItem.ToString();
            serialPort.PortName = selectedPort;

            try
            {
                serialPort.Open();
                serialPort.DiscardInBuffer();
                statusLabel.Text = "Conectando al puerto...";

                await Task.Delay(3000);

                if (await SendCommandWithOkResponse("?"))
                {
                    statusLabel.Text = "Verificando estado inicial...";

                    if (labelResponse.Text.Contains("Alarm"))
                    {
                        statusLabel.Text = "Alarm detectado. Realizando homing...";
                        if (!await SendCommandWithOkResponse("$H"))
                        {
                            statusLabel.Text = "Error al realizar homing.";
                            return;
                        }

                        if (!await SendCommandWithOkResponse("G10 P0 L20 Y0;"))
                        {
                            statusLabel.Text = "Error al reiniciar el sistema de coordenadas Y.";
                            return;
                        }
                    }

                    statusLabel.Text = "Desbloqueando...";
                    if (await SendCommandWithOkResponse("$X"))
                    {
                        statusLabel.Text = "Conexión establecida y lista.";
                    }
                    else
                    {
                        statusLabel.Text = "Error al desbloquear después de homing.";
                    }
                }
                else
                {
                    statusLabel.Text = "Error al obtener el estado inicial.";
                }
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error al conectar: " + ex.Message;
            }
        }

        private async Task<bool> SendCommandWithOkResponse(string command, int timeoutMs = 5000)
        {
            var tcs = new TaskCompletionSource<bool>();
            bool isOkReceived = false;
            var responseBuilder = new StringBuilder();

            labelResponse.Invoke((MethodInvoker)(() => labelResponse.Text = string.Empty));

            void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
            {
                try
                {
                    string response = serialPort.ReadExisting();
                    if (!string.IsNullOrEmpty(response))
                    {
                        responseBuilder.Append(response);
                        labelResponse.Invoke((MethodInvoker)(() => labelResponse.Text += response + Environment.NewLine));

                        if (responseBuilder.ToString().Contains("ok", StringComparison.OrdinalIgnoreCase))
                        {
                            isOkReceived = true;
                            tcs.TrySetResult(true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    tcs.TrySetResult(false);
                    statusLabel.Invoke((MethodInvoker)(() => statusLabel.Text = "Error en recepción: " + ex.Message));
                }
            }

            serialPort.DataReceived += DataReceivedHandler;

            try
            {
                serialPort.WriteLine(command);

                int elapsed = 0;
                while (elapsed < timeoutMs)
                {
                    if (tcs.Task.IsCompleted)
                    {
                        return isOkReceived;
                    }

                    await Task.Delay(150);
                    elapsed += 100;
                }

                statusLabel.Invoke((MethodInvoker)(() => statusLabel.Text = "Tiempo de espera agotado para la respuesta."));
                return false;
            }
            finally
            {
                serialPort.DataReceived -= DataReceivedHandler;
            }
        }


        private void DisplayBraille(string textToSend)
        {
            braillePanel.Controls.Clear();
            braillePoints.Clear();

            double xOffset = 10.0;
            double yOffset = 10.0;
            double increment = 8.0;
            double xIncrementWord = 20.0;
            double yIncrementRow = 25.0;
            int limitWordRow = 29;

            int[] mayor = { 0, 1, 0, 0, 0, 1 };
            int[] number = { 0, 1, 0, 1, 1, 1 };

            int sheetsNeeded = CalculateSheets(textToSend);
            pageCounter.Text = sheetsNeeded.ToString();

            using (Graphics g = braillePanel.CreateGraphics())
            {
                foreach (char character in textToSend)
                {
                    if (char.IsUpper(character))
                    {
                        DrawBrailleMatrix(g, mayor, ref xOffset, ref yOffset, increment, xIncrementWord, ref limitWordRow, yIncrementRow);

                        if (BrailleDictionary.BrailleChars.TryGetValue(char.ToLower(character), out var brailleMatrix))
                        {
                            DrawBrailleMatrix(g, brailleMatrix, ref xOffset, ref yOffset, increment, xIncrementWord, ref limitWordRow, yIncrementRow);
                        }
                    }
                    else if (char.IsDigit(character))
                    {
                        DrawBrailleMatrix(g, number, ref xOffset, ref yOffset, increment, xIncrementWord, ref limitWordRow, yIncrementRow);

                        if (BrailleDictionary.BrailleChars.TryGetValue(char.ToLower(character), out var brailleMatrix))
                        {
                            DrawBrailleMatrix(g, brailleMatrix, ref xOffset, ref yOffset, increment, xIncrementWord, ref limitWordRow, yIncrementRow);
                        }
                    }
                    else
                    {
                        if (BrailleDictionary.BrailleChars.TryGetValue(character, out var brailleMatrix))
                        {
                            DrawBrailleMatrix(g, brailleMatrix, ref xOffset, ref yOffset, increment, xIncrementWord, ref limitWordRow, yIncrementRow);
                        }
                    }
                }
            }
        }

        private int CalculateSheets(string textToSend)
        {
            const int maxCharsPerRow = 29;
            const int rowsPerSheet = 11;

            int totalChars = textToSend.Length;

            int totalRows = (int)Math.Ceiling((double)totalChars / maxCharsPerRow);

            int totalSheets = (int)Math.Ceiling((double)totalRows / rowsPerSheet);

            return totalSheets;
        }

        private void DrawBrailleMatrix(Graphics g, int[] brailleMatrix, ref double xOffset, ref double yOffset, double increment, double xIncrementWord, ref int limitWordRow, double yIncrementRow)
        {
            for (int index = 0; index < brailleMatrix.Length; index++)
            {
                if (brailleMatrix[index] == 1)
                {
                    double finalX, finalY;
                    switch (index)
                    {
                        case 0: finalX = xOffset; finalY = yOffset; break;
                        case 1: finalX = xOffset + increment; finalY = yOffset; break;
                        case 2: finalX = xOffset; finalY = yOffset + increment; break;
                        case 3: finalX = xOffset + increment; finalY = yOffset + increment; break;
                        case 4: finalX = xOffset; finalY = yOffset + increment * 2; break;
                        case 5: finalX = xOffset + increment; finalY = yOffset + increment * 2; break;
                        default: continue;
                    }

                    g.FillEllipse(Brushes.Black, (float)finalX, (float)finalY, 5, 5);
                    braillePoints.Add((finalX, finalY));
                }
            }

            xOffset += xIncrementWord;
            limitWordRow--;

            if (limitWordRow == 0)
            {
                yOffset += yIncrementRow;
                xOffset = 10.0;
                limitWordRow = 29;
            }
        }

        private async void sendButton_Click(object sender, EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                statusLabel.Text = "El puerto serial no está abierto.";
                return;
            }

            string textToSend = inputTextBox.Text.ToString();
            string gcodeToSend = GCodeGenerator.GeneratorGCode(textToSend);
            DisplayBraille(textToSend);

            try
            {
                statusLabel.Text = "Realizando homing...";
                if (!await SendCommandWithOkResponse("$H"))
                {
                    statusLabel.Text = "Error al realizar homing.";
                    return;
                }

                if (!await SendCommandWithOkResponse("G10 P0 L20 X0 Y0 Z0"))
                {
                    statusLabel.Text = "Error al reiniciar el sistema de coordenadas.";
                    return;
                }

                double currentZ = 0.0;
                double maxZ = 2.0; // change line 1.8 to 2.0
                double stepZ = 0.2;
                bool paperDetected = false;

                if (!await SendCommandWithOkResponse($"G0 Z{maxZ:F2}"))
                {
                    statusLabel.Text = $"Error al mover el eje Z a {maxZ:F2}.";
                    return;
                }

                if (!await SendCommandWithOkResponse("G0 Y116;"))
                {
                    statusLabel.Text = "Error al mover el eje Y a 116.";
                    return;
                }

                if (!await SendCommandWithOkResponse("G10 P0 L20 Y0;"))
                {
                    statusLabel.Text = "Error al reiniciar el sistema de coordenadas Y.";

                }

                if (!await SendCommandWithOkResponse("G0 Z0;"))
                {
                    statusLabel.Text = "Error al mover el eje Z a 0.";
                    return;
                }

                if (!await SendCommandWithOkResponse("G0 Y60;"))
                {
                    statusLabel.Text = "Error al mover el eje Y a 60.";
                    return;
                }

                if (!await SendCommandWithOkResponse("G10 P0 L20 Y0;"))
                {
                    statusLabel.Text = "Error al reiniciar el sistema de coordenadas Y.";

                }

                statusLabel.Text = "Hoja de papel posicionada. Iniciando impresión...";

                string[] lines = gcodeToSend.Split('\n');
                int pointIndex = 0;

                foreach (string line in lines)
                {
                    if (await SendCommandWithOkResponse(line))
                    {
                        if (pointIndex < braillePoints.Count)
                        {
                            using (Graphics g = braillePanel.CreateGraphics())
                            {
                                g.FillEllipse(Brushes.Red, (float)braillePoints[pointIndex].X, (float)braillePoints[pointIndex].Y, 5, 5);
                            }
                            pointIndex++;
                        }
                    }
                    else
                    {
                        statusLabel.Text = $"Error: No se recibió 'ok' para la línea: {line}";
                        break;
                    }
                }

                statusLabel.Text = "Impresión terminada.";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error: " + ex.Message;
            }
            finally
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Word Documents (*.doc;*.docx)|*.doc;*.docx";
                openFileDialog.Title = "Selecciona un archivo de Word sin imagenes";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    try
                    {
                        string fileContent = ReadWordFile(filePath);
                        inputTextBox.Text = fileContent;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al leer el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string ReadWordFile(string filePath)
        {
            Microsoft.Office.Interop.Word.Application wordApp = null;
            Microsoft.Office.Interop.Word.Document wordDoc = null;

            try
            {
                wordApp = new Microsoft.Office.Interop.Word.Application();
                wordDoc = wordApp.Documents.Open(filePath, ReadOnly: true);
                string text = wordDoc.Content.Text;
                return text;
            }
            finally
            {
                if (wordDoc != null)
                {
                    wordDoc.Close(false);
                    Marshal.ReleaseComObject(wordDoc);
                }

                if (wordApp != null)
                {
                    wordApp.Quit(false);
                    Marshal.ReleaseComObject(wordApp);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void braillePanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
