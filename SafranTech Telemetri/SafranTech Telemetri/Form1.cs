using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO.Ports;
using ClosedXML.Excel;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SafranTech_Telemetri
{
    public partial class Form1 : Form
    {
        private string data;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            label3.BackColor = Color.Transparent;
            label7.BackColor = Color.Transparent;
            label8.BackColor = Color.Transparent;
            label11.BackColor = Color.Transparent;

            button1.Enabled = true;
            button2.Enabled = false;

            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                comboBox1.Items.Add(port);
            }

            serialPort1.DataReceived += new SerialDataReceivedEventHandler(SerialPort1_DataReceived);
        }

        private void SerialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            data = serialPort1.ReadLine();
            this.Invoke(new EventHandler(displayData_event));
        }

        private void displayData_event(object sender, EventArgs e)
        {
            listBox2.Items.Add(data);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.Text != "")
                {
                    serialPort1.PortName = comboBox1.Text;
                    if (comboBox2.Text != "")
                    {
                        serialPort1.BaudRate = Convert.ToInt16(comboBox2.Text);
                        serialPort1.Open();
                        timer1.Enabled = true;
                        button1.Enabled = false;
                        button2.Enabled = true;
                        button3.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Lütfen İletişim Hızını Seçiniz!");
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen Port Seçiniz!");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            serialPort1.Close();
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable { TableName = "Log" };
            table.Columns.Add("Zaman", typeof(string));
            table.Columns.Add("Hız", typeof(string));
            table.Columns.Add("Batarya Sıcaklığı", typeof(string));
            table.Columns.Add("1.Motor Sıcaklığı", typeof(string));
            table.Columns.Add("2.Motor Sıcaklığı", typeof(string));
            table.Columns.Add("Gerilim", typeof(string));
            table.Columns.Add("Şarj Durumu", typeof(string));
            table.Columns.Add("Tahmini Ömrü", typeof(string));
            table.Columns.Add("Uyarı", typeof(string));

            
            for (int i = 0;i < listBox1.Items.Count;i++)
            {
                DataRow dr1 = table.NewRow();
                dr1["Zaman"] = listBox1.Items[i].ToString();
                dr1["Hız"] = listBox2.Items[i].ToString();
                dr1["Batarya Sıcaklığı"] = listBox3.Items[i].ToString();
                dr1["1.Motor Sıcaklığı"] = listBox7.Items[i].ToString();
                dr1["2.Motor Sıcaklığı"] = listBox8.Items[i].ToString();
                dr1["Gerilim"] = listBox4.Items[i].ToString();
                dr1["Şarj Durumu"] = listBox5.Items[i].ToString();
                dr1["Tahmini Ömrü"] = listBox9.Items[i].ToString();
                dr1["Uyarı"] = listBox6.Items[i].ToString();
                table.Rows.Add(dr1);
            }


            List<DataTable> dts = new List<DataTable> { table };

            var dlg = new SaveFileDialog();
            dlg.Filter = "Excel Files (*.xlsx)|*.xlsx";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string path = Path.GetFullPath(dlg.FileName);
                
                using (XLWorkbook wb = new XLWorkbook())
                {
                    for (int i = 0; i < dts.Count; i++)
                    {
                        wb.Worksheets.Add(dts[i], dts[i].TableName);
                    }
                    wb.SaveAs(path);
                }
            }

            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            listBox6.Items.Clear();
            listBox7.Items.Clear();
            listBox8.Items.Clear();
            listBox9.Items.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            serialPort1.Write("b");
            string data = serialPort1.ReadLine();
            var lst = data.Split(',').ToList();
            foreach (var item in lst)
            {
                if (item.Trim().StartsWith("H"))//hız
                {
                    listBox2.Items.Add($"{item.Remove(0, 2)}");
                }
                else if (item.Trim().StartsWith("B"))//batarya sıcaklığı
                {
                    listBox3.Items.Add($"{item.Remove(0, 2)}");
                }
                else if (item.Trim().StartsWith("M"))//1.motor sıcaklığı
                {
                    listBox7.Items.Add($"{item.Remove(0, 2)}");
                }
                else if (item.Trim().StartsWith("N"))//2.motor sıcaklığı
                {
                    listBox8.Items.Add($"{item.Remove(0, 2)}");
                }
                else if (item.Trim().StartsWith("G"))//gerilim
                {
                    listBox4.Items.Add($"{item.Remove(0, 2)}");
                }
                else if (item.Trim().StartsWith("S"))//şarj durumu
                {
                    listBox5.Items.Add($"{item.Remove(0, 2)}");
                }

            }
        }
    }
}
