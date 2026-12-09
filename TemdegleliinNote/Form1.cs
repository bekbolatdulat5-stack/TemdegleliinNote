using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TemdegleliinNote
{
    public partial class Form1 : Form
    {
        private int tabCounter = 1;
        private bool isDarkMode = false;
        private string currentLanguage = "mn"; // "mn" = Монгол, "en" = English

        public Form1()
        {
            InitializeComponent();
            InitializeLanguageMenu();
            CreateNewTab("windows1", GetLocalizedText("default_text"));
            ApplyLanguage("mn");
        }

        // Цэсэнд "Хэл (Language)" цэс нэмэх
        private void InitializeLanguageMenu()
        {
            if (menuStrip1 == null) return;

            ToolStripMenuItem langMenu = new ToolStripMenuItem("Хэл / Language");
            ToolStripMenuItem mnItem = new ToolStripMenuItem("Монгол") { Checked = true, CheckOnClick = true };
            ToolStripMenuItem enItem = new ToolStripMenuItem("English") { Checked = false, CheckOnClick = true };

            mnItem.Click += (s, e) =>
            {
                mnItem.Checked = true;
                enItem.Checked = false;
                ApplyLanguage("mn");
            };

            enItem.Click += (s, e) =>
            {
                enItem.Checked = true;
                mnItem.Checked = false;
                ApplyLanguage("en");
            };

            langMenu.DropDownItems.Add(mnItem);
            langMenu.DropDownItems.Add(enItem);
            menuStrip1.Items.Add(langMenu);
        }

        // Орчуулгын толь
        private string GetLocalizedText(string key)
        {
            if (currentLanguage == "en")
            {
                switch (key)
                {
                    case "app_title": return "Notepad";
                    case "default_text": return "Type your text here";
                    case "new_tab_prefix": return "Note";
                    case "new_tab_status": return "New tab opened";
                    case "opened_prefix": return "Opened";
                    case "open_error_prefix": return "Error opening file: ";
                    case "error_title": return "Error";
                    case "saved_status": return "Saved successfully";
                    case "saved_as_prefix": return "Saved";
                    case "dark_on": return "Dark mode enabled";
                    case "dark_off": return "Light mode enabled";
                    case "line": return "Line";
                    case "col": return "Col";
                    case "total_lines": return "Total lines";
                    case "stats_msg": return "Total characters: {0}\nTotal words: {1}";
                    case "stats_title": return "Statistics";
                    case "about_title": return "About - Program Info";
                    case "about_header": return "📝 Notepad";
                    case "about_info":
                        return "Year:          2026  SE-3 (MSUE)\n\n" +
                                              "Student:       B.Dulat\n\n" +
                                              "Student ID:    M.SW24D065";
                    default: return key;
                }
            }
            else
            {
                switch (key)
                {
                    case "app_title": return "Тэмдэглэлийн дэвтэр";
                    case "default_text": return "Энд текстээ бичнэ";
                    case "new_tab_prefix": return "Тэмдэглэл";
                    case "new_tab_status": return "Шинэ цонх нээгдлээ";
                    case "opened_prefix": return "Нээсэн";
                    case "open_error_prefix": return "Файл нээхэд алдаа гарлаа: ";
                    case "error_title": return "Алдаа";
                    case "saved_status": return "Амжилттай хадгалагдлаа";
                    case "saved_as_prefix": return "Хадгалагдлаа";
                    case "dark_on": return "Харанхуй горим идэвхжлээ";
                    case "dark_off": return "Энгийн горим идэвхжлээ";
                    case "line": return "Мөр";
                    case "col": return "Багана";
                    case "total_lines": return "Нийт мөр";
                    case "stats_msg": return "Нийт тэмдэгт: {0}\nНийт үг: {1}";
                    case "stats_title": return "Статистик";
                    case "about_title": return "About - Програмын тухай";
                    case "about_header": return "📝 Тэмдэглэлийн дэвтэр";
                    case "about_info":
                        return "Хийсэн он:    2026  ПХ-3 (МУБИС)\n\n" +
                                              "Оюутан:        Б.Дулат\n\n" +
                                              "Оюутны код:  M.SW24D065";
                    default: return key;
                }
            }
        }

        // Хэл солих үед UI-ийн гол элементүүдийг шинэчлэх
        private void ApplyLanguage(string lang)
        {
            currentLanguage = lang;
            UpdateWindowTitle();
            UpdateStatusBar(GetActiveEditor());
            lblStatus.Text = lang == "en" ? "Ready" : "Бэлэн";
        }

        private void CreateNewTab(string title, string content = "", string filePath = null)
        {
            TabPage tabPage = new TabPage(title);
            tabPage.Tag = filePath;

            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 12F, FontStyle.Regular),
                Text = content,
                AcceptsTab = true,
                WordWrap = true,
                BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White,
                ForeColor = isDarkMode ? Color.WhiteSmoke : Color.Black
            };

            rtb.TextChanged += (s, e) =>
            {
                if (!tabPage.Text.EndsWith("*"))
                    tabPage.Text += "*";
                UpdateStatusBar(rtb);
            };
            rtb.SelectionChanged += (s, e) => UpdateStatusBar(rtb);
            rtb.KeyUp += (s, e) => UpdateStatusBar(rtb);
            rtb.MouseClick += (s, e) => UpdateStatusBar(rtb);

            tabPage.Controls.Add(rtb);
            tabControl1.TabPages.Add(tabPage);
            tabControl1.SelectedTab = tabPage;

            UpdateWindowTitle();
            UpdateStatusBar(rtb);
            rtb.Focus();
        }

        private RichTextBox GetActiveEditor()
        {
            if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Controls.Count > 0)
            {
                return tabControl1.SelectedTab.Controls[0] as RichTextBox;
            }
            return null;
        }

        private void UpdateWindowTitle()
        {
            string baseTitle = GetLocalizedText("app_title");
            if (tabControl1.SelectedTab != null)
            {
                string cleanTitle = tabControl1.SelectedTab.Text.TrimEnd('*');
                this.Text = $"{baseTitle} [ {cleanTitle} ]";
            }
            else
            {
                this.Text = baseTitle;
            }
        }

        private void UpdateStatusBar(RichTextBox rtb)
        {
            if (rtb == null) return;

            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index) + 1;
            int firstCharIndex = rtb.GetFirstCharIndexOfCurrentLine();
            int col = index - firstCharIndex + 1;
            int totalLines = rtb.Lines.Length == 0 ? 1 : rtb.Lines.Length;

            lblLine.Text = $" {GetLocalizedText("line")}: {line} ";
            lblCol.Text = $" {GetLocalizedText("col")}: {col} ";
            lblTotalLines.Text = $" {GetLocalizedText("total_lines")}: {totalLines} ";
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateWindowTitle();
            UpdateStatusBar(GetActiveEditor());
        }

        private void NewTab_Click(object sender, EventArgs e)
        {
            tabCounter++;
            CreateNewTab($"{GetLocalizedText("new_tab_prefix")} {tabCounter}");
            lblStatus.Text = GetLocalizedText("new_tab_status");
        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog1.FileName;
                    string content = File.ReadAllText(filePath);
                    string fileName = Path.GetFileName(filePath);
                    CreateNewTab(fileName, content, filePath);
                    lblStatus.Text = $"{GetLocalizedText("opened_prefix")}: {fileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        GetLocalizedText("open_error_prefix") + ex.Message,
                        GetLocalizedText("error_title"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile_Click(object sender, EventArgs e)
        {
            TabPage currentTab = tabControl1.SelectedTab;
            RichTextBox rtb = GetActiveEditor();
            if (currentTab == null || rtb == null) return;

            string filePath = currentTab.Tag as string;
            if (string.IsNullOrEmpty(filePath))
            {
                SaveAsFile_Click(sender, e);
            }
            else
            {
                File.WriteAllText(filePath, rtb.Text);
                currentTab.Text = Path.GetFileName(filePath);
                UpdateWindowTitle();
                lblStatus.Text = GetLocalizedText("saved_status");
            }
        }

        private void SaveAsFile_Click(object sender, EventArgs e)
        {
            TabPage currentTab = tabControl1.SelectedTab;
            RichTextBox rtb = GetActiveEditor();
            if (currentTab == null || rtb == null) return;

            saveFileDialog1.FileName = currentTab.Text.TrimEnd('*');
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog1.FileName;
                File.WriteAllText(filePath, rtb.Text);
                currentTab.Tag = filePath;
                currentTab.Text = Path.GetFileName(filePath);
                UpdateWindowTitle();
                lblStatus.Text = $"{GetLocalizedText("saved_as_prefix")}: " + Path.GetFileName(filePath);
            }
        }

        private void Print_Click(object sender, EventArgs e)
        {
            if (GetActiveEditor() == null) return;
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void PrintDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            if (rtb != null)
            {
                e.Graphics.DrawString(rtb.Text, rtb.Font, Brushes.Black, new RectangleF(50, 50, e.MarginBounds.Width, e.MarginBounds.Height));
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Undo_Click(object sender, EventArgs e) => GetActiveEditor()?.Undo();
        private void Cut_Click(object sender, EventArgs e) => GetActiveEditor()?.Cut();
        private void Copy_Click(object sender, EventArgs e) => GetActiveEditor()?.Copy();
        private void Paste_Click(object sender, EventArgs e) => GetActiveEditor()?.Paste();
        private void SelectAll_Click(object sender, EventArgs e) => GetActiveEditor()?.SelectAll();

        private void Font_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            if (rtb == null) return;
            fontDialog1.Font = rtb.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb.Font = fontDialog1.Font;
            }
        }

        private void Color_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            if (rtb == null) return;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb.ForeColor = colorDialog1.Color;
            }
        }

        private void DarkMode_Click(object sender, EventArgs e)
        {
            isDarkMode = darkModeToolStripMenuItem.Checked;
            foreach (TabPage tab in tabControl1.TabPages)
            {
                if (tab.Controls[0] is RichTextBox rtb)
                {
                    rtb.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White;
                    rtb.ForeColor = isDarkMode ? Color.WhiteSmoke : Color.Black;
                }
            }
            lblStatus.Text = isDarkMode ? GetLocalizedText("dark_on") : GetLocalizedText("dark_off");
        }

        private void GoogleSearch_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            string query = (rtb != null && !string.IsNullOrWhiteSpace(rtb.SelectedText)) ? rtb.SelectedText : "";
            string url = "https://www.google.com/search?q=" + Uri.EscapeDataString(query);
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void CloseTab_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab != null)
            {
                tabControl1.TabPages.Remove(tabControl1.SelectedTab);
                UpdateWindowTitle();
            }
        }

        private void CloseAllTabs_Click(object sender, EventArgs e)
        {
            tabControl1.TabPages.Clear();
            UpdateWindowTitle();
        }

        private void About_Click(object sender, EventArgs e)
        {
            using (AboutForm about = new AboutForm(
                GetLocalizedText("about_title"),
                GetLocalizedText("about_header"),
                GetLocalizedText("about_info")))
            {
                about.ShowDialog(this);
            }
        }

        private void InsertDateTime_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            if (rtb != null)
            {
                rtb.SelectedText = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        private void WordCount_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();
            if (rtb == null) return;

            string text = rtb.Text;
            int charCount = text.Length;
            int wordCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

            string msg = string.Format(GetLocalizedText("stats_msg"), charCount, wordCount);
            MessageBox.Show(msg, GetLocalizedText("stats_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public class AboutForm : Form
    {
        public AboutForm(string titleText, string headerText, string infoText)
        {
            this.Text = titleText;
            this.Size = new Size(440, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(255, 94, 98)
            };

            Label lblTitle = new Label
            {
                Text = headerText,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 18)
            };

            Label lblVersion = new Label
            {
                Text = "Version 1.0  •  All rights reserved",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.WhiteSmoke,
                AutoSize = true,
                Location = new Point(26, 52)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblVersion);

            Label lblInfo = new Label
            {
                Text = infoText,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(45, 52, 54),
                AutoSize = true,
                Location = new Point(30, 105)
            };

            Button btnOk = new Button
            {
                Text = "OK",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 94, 98),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 36),
                Location = new Point(150, 225),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => this.Close();

            this.Controls.Add(headerPanel);
            this.Controls.Add(lblInfo);
            this.Controls.Add(btnOk);
            this.AcceptButton = btnOk;
        }
    }
}