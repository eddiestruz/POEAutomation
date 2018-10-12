using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace POEAutomation
{
    public class MovementMapForm : Form
    {
        TextBox URL;
        RichTextBox ITEMCopy;

        public MovementMapForm()
        {
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "Select Options";
            this.Text = "Select Options";

            //AddButton("Start Program", 106, 35, 26, 18);   //StartProgram
            //AddButton("Start Moded Program", 106, 35, 148, 18); //"Start Moded Program"
            //AddLabel(26, 60, "Check Item");   //PM Poeple From URL
            //ITEMCopy = AddRichTextBox(230, 35, 26, 80);
            //AddButton("Get Item Stats", 230, 25, 26, 120);
            //AddButton("Send Item To Searches", 230, 25, 26, 150);
            //AddLabel(26, 190, "Do Action on URL");   //PM Poeple From URL
            //URL = AddTextBox(230, 35, 26, 210);
            //AddButton("PM Poeple From URL", 230, 25, 26, 230);   //PM Poeple From URL
            //AddButton("Get Average Price From URL", 230, 25, 26, 260);   //Get Average Price From URL
            //AddButton("Get ModsList from Web", 106, 35, 26, 310);  //"Get ModsList from Web"
            //AddButton("URL\'s List", 106, 35, 148, 310); //StartUrls 
            //AddButton("Test App", 106, 35, 80, 350);   //StartProgram

            AddChart(26, 60, "Check Item");

        }
        private TextBox AddTextBox(int Width, int Height, int LocationX, int LocationY)
        {

            //didnt verified if working
            TextBox TxtBox = new TextBox();
            TxtBox.Size = new Size(Width, Height);
            TxtBox.Location = new Point(LocationX, LocationY);
            this.Controls.Add(TxtBox);
            return TxtBox;
        }
        private RichTextBox AddRichTextBox(int Width, int Height, int LocationX, int LocationY)
        {

            //didnt verified if working
            RichTextBox TxtBox = new RichTextBox();
            TxtBox.Size = new Size(Width, Height);
            TxtBox.Location = new Point(LocationX, LocationY);
            this.Controls.Add(TxtBox);
            return TxtBox;
        }
        private void AddButton(string BtnText, int Width, int Height, int LocationX, int LocationY)
        {
            Button button1;
            button1 = new Button();
            button1.Size = new Size(Width, Height);
            button1.Location = new Point(LocationX, LocationY);
            button1.Text = BtnText;
            this.Controls.Add(button1);
            button1.Click += new EventHandler(Button_Click);
        }
        private Label AddLabel(int RowLocation, int ColLocation, string LabelText)
        {
            Label Label1 = new Label();
            Label1.Size = new Size(190, 20);
            Label1.Location = new Point(RowLocation, ColLocation);
            Label1.Text = LabelText;
            this.Controls.Add(Label1);
            return Label1;
        }
        private Chart AddChart(int RowLocation, int ColLocation, string LabelText)
        {
            Chart chart1 = new Chart();

            chart1.Size = new Size(900, 600);
            chart1.Location = new Point(0, 0);
            chart1.Text = LabelText;

            chart1.Series.Add(new Series());
            chart1.ChartAreas.Add(new ChartArea());

            chart1.Series.Add(new Series());
            chart1.ChartAreas.Add(new ChartArea());

            chart1.Series[0].ChartType = SeriesChartType.Point;
            chart1.Series[0].MarkerStyle = MarkerStyle.Diamond;
            chart1.Series[0].MarkerSize = 10;

            chart1.Series[1].ChartType = SeriesChartType.Point;
            chart1.Series[1].MarkerStyle = MarkerStyle.Cross;
            chart1.Series[1].Color = Color.Black;
            chart1.Series[1].MarkerSize = 5;

            foreach (var Border in Program.LocationBorders)
            {
                chart1.Series[0].Points.Add(new DataPoint(Border.X, Border.Y));
            }
            foreach (var Location in Program.LocationHisory)
            {
                chart1.Series[1].Points.Add(new DataPoint(Location.X, Location.Y));
            }
            //for (int i = 1; i <= 3000; i++)
            //{
            //    chart1.Series[0].Points.Add(new DataPoint(i, 0));
            //    chart1.Series[0].Points.Add(new DataPoint(0, i));

            //    chart1.Series[1].Points.Add(new DataPoint(i, i));
            //}

            this.Controls.Add(chart1);
            return chart1;
        }    
        private void RadioBtnAdd(int RowLocation, int ColLocation, string Name)
        {
            RadioButton RadioBtn = new RadioButton();
            RadioBtn.Size = new Size(65, 20);
            RadioBtn.Location = new Point(RowLocation, ColLocation);
            RadioBtn.Text = Name;
            this.Controls.Add(RadioBtn);
            RadioBtn.Click += new EventHandler(Switch_Click);
        }

        private void Switch_Click(object sender, EventArgs e)
        {
           // MainTest.Params.defaultdriver = (sender as RadioButton).Text;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button Btn = sender as Button;
            switch (Btn.Text)
            {
                case "Start Program":
                    Console.WriteLine("program started");
                    break;
                default:
                    break;
            }
        }
        public static bool CheckifInputValid(string Input)
        {
            int res;
            bool isNumeric = int.TryParse(Input, out res);
            return isNumeric;
        }
        public static void DisplayResultMessage(string TestNum, bool IsTestPassed)
        {
            if (IsTestPassed == true)
                MessageBox.Show("Test " + TestNum + " Finnished\nTest " + TestNum + " Passed!");
            else
                MessageBox.Show("Test " + TestNum + " Finnished\nTest " + TestNum + " Faild!");
        }

    }
}
