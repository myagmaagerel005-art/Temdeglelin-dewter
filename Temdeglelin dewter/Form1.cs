using System;
using System.Drawing;
using System.Windows.Forms;

namespace Temdeglelindewter
{
    public partial class Form1 : Form
    {
        private int tabNumber = 0;
        private MenuStrip menu;
        private ToolStrip tool;
        private TabControl tab;
        private StatusStrip status;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Тэмдэглэлийн дэвтэр";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            MenuDesign();
            ToolDesign();
            TabDesign();
            StatusDesign();

            NewTab();
            NewTab();
        }

        // MENU DESIGN
        private void MenuDesign()
        {
            menu = new MenuStrip();

            string[] names =
            {
                "Файл", "Засвар", "Үзэх",
                "Вэб Апп", "Цонх", "Тусламж", "Бусад"
            };

            foreach (string name in names)
            {
                menu.Items.Add(new ToolStripMenuItem(name));
            }

            menu.Dock = DockStyle.Top;
            this.Controls.Add(menu);
        }

        // TOOLBAR DESIGN
        private void ToolDesign()
        {
            tool = new ToolStrip();

            string[] buttons =
            {
                "Шинэ", "Нээх", "Хадгалах",
                "Хэвлэх", "Хайчлах", "Хуулах",
                "Буулгах", "Буцаах", "Дахин хийх"
            };

            foreach (string name in buttons)
            {
                ToolStripButton button =
                    new ToolStripButton(name);

                tool.Items.Add(button);
            }

            tool.Dock = DockStyle.Top;
            this.Controls.Add(tool);
            // Миний мэдээлэл товч
            ToolStripButton aboutButton = new ToolStripButton("Бусад");

            aboutButton.Alignment = ToolStripItemAlignment.Right;

            // Товч дарахад About нээгдэнэ
            aboutButton.Click += (s, e) =>
            {
                ShowAbout();
            };

            tool.Items.Add(aboutButton);
        }

        // TAB DESIGN
        private void TabDesign()
        {
            tab = new TabControl();

            tab.Dock = DockStyle.Fill;
            this.Controls.Add(tab);
        }

        // STATUS BAR DESIGN
        private void StatusDesign()
        {
            status = new StatusStrip();

            ToolStripStatusLabel ready =
                new ToolStripStatusLabel("Ready");

            ToolStripStatusLabel space =
                new ToolStripStatusLabel();

            space.Spring = true;

            ToolStripStatusLabel position =
                new ToolStripStatusLabel(
                    "Мөр: 1   Багана: 1   Line: 1");

            status.Items.Add(ready);
            status.Items.Add(space);
            status.Items.Add(position);

            this.Controls.Add(status);
        }

        // NEW TAB

        private void NewTab()
        {
            tabNumber++;

            TabPage page =
                new TabPage("Тэмдэглэл" + tabNumber + ".txt");

            RichTextBox editor = new RichTextBox();

            editor.Dock = DockStyle.Fill;
            editor.Font = new Font("Arial", 12);
            editor.BorderStyle = BorderStyle.None;

            page.Controls.Add(editor);

            tab.TabPages.Add(page);
            tab.SelectedTab = page;
        }
        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
        }
            private void ShowAbout()
        {
            Form about = new Form();

            about.Text = "About";
            about.Size = new Size(460, 370);
            about.StartPosition = FormStartPosition.CenterParent;
            about.FormBorderStyle = FormBorderStyle.FixedSingle;
            about.MaximizeBox = false;
            about.BackColor = Color.Teal;

            Label title = new Label();
            title.Text = "Тэмдэглэлийн дэвтэр";
            title.Location = new Point(27, 25);
            title.Font = new Font("Arial", 18);
            title.ForeColor = Color.White;
            title.AutoSize = true;

            Label version = new Label();
            version.Text = "Version 1.0";
            version.Location = new Point(27, 75);
            version.Font = new Font("Arial", 16);
            version.ForeColor = Color.White;
            version.AutoSize = true;

            Label copyright = new Label();
            copyright.Text = "Copyright : © 2019 МЗБ-3 (МУБИС)";
            copyright.Location = new Point(27, 120);
            copyright.Font = new Font("Arial", 14);
            copyright.ForeColor = Color.White;
            copyright.AutoSize = true;

            Label rights = new Label();
            rights.Text = "All rights reserved";
            rights.Location = new Point(27, 165);
            rights.Font = new Font("Arial", 14);
            rights.ForeColor = Color.White;
            rights.AutoSize = true;

            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(347, 290);
            ok.Click += (s, e) => about.Close();
            // Оюутны нэр
            Label studentName = new Label();
            studentName.Text = "Оюутны нэр: М.Гэрэлмаа";
            studentName.Location = new Point(27, 210);
            studentName.Font = new Font("Arial", 14);
            studentName.ForeColor = Color.White;
            studentName.AutoSize = true;

            // Оюутны код
            Label studentCode = new Label();
            studentCode.Text = "Оюутны код: M.SW24D035";
            studentCode.Location = new Point(27, 250);
            studentCode.Font = new Font("Arial", 14);
            studentCode.ForeColor = Color.White;
            studentCode.AutoSize = true;

            about.Controls.Add(title);
            about.Controls.Add(version);
            about.Controls.Add(copyright);
            about.Controls.Add(rights);
            about.Controls.Add(studentName);
            about.Controls.Add(studentCode);
            about.Controls.Add(ok);


            about.ShowDialog();
        }
    }
    }