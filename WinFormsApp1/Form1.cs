using System.IO;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Web.WebView2.WinForms;

namespace WinFormsApp1
{ 
    public partial class Form1 : Form
    {
        private SplitContainer container;
        private PictureBox picture;
        private RichTextBox textBox;
        private WebView2 pdfview;

        public Form1()
        {

            InitializeComponent();
            container = new SplitContainer()
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 300
        };
        this.Controls.Add(container);

        TreeView tree = new TreeView();
        tree.Dock = DockStyle.Fill;
        container.Panel1.Controls.Add(tree);

        picture = new PictureBox()
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false
        };
        container.Panel2.Controls.Add(picture);
            textBox = new RichTextBox()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = true,
                Visible = false
            };
            container.Panel2.Controls.Add(textBox);

            pdfview = new WebView2()
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            container.Panel2.Controls.Add(pdfview);

            foreach (var drive in DriveInfo.GetDrives())
            {
                TreeNode drivenode = new TreeNode(drive.Name) { Tag = drive.RootDirectory };
                drivenode.Nodes.Add("...");
                tree.Nodes.Add(drivenode);
            }
            tree.BeforeExpand += Tree_BeforeExpand;
        tree.AfterSelect += Tree_AfterSelect;
        }

        private async void Tree_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is FileInfo file)
            {
                string ext = file.Extension.ToLower();
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif")
                    try
                    {
                        picture.Image = System.Drawing.Image.FromFile(file.FullName);
                        picture.Visible = true;
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка загрузки изображения");
                    }

                else
                {
                    if (ext == ".txt" || ext == ".rtf" || ext == ".cs" || ext == ".json" || ext == ".log")
                        try
                        {
                            textBox.Text = File.ReadAllText(file.FullName);
                            textBox.Visible = true;
                        }
                        catch
                        {
                            MessageBox.Show("Ошибка загрузки изображения");
                        }
                    else
                    {
                        if (ext == ".pdf")
                            try
                            {
                                await pdfview.EnsureCoreWebView2Async();
                                pdfview.Source = new Uri(file.FullName);
                                pdfview.Visible = true;
                            }
                            catch
                            {
                                MessageBox.Show("Ошибка загрузки изображения");
                            }
                    }
                }
            }
        }

    private void Tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;

            if ((node.Nodes[0].Text == "...") && (node.Nodes.Count == 1))
            {
                node.Nodes.Clear();
                DirectoryInfo dir = null;

                try
                {
                    dir = (DirectoryInfo)node.Tag;
                }
                catch { return; }

                foreach (var sdir in dir.GetDirectories())
                {
                    try
                    {
                        TreeNode dnode = new TreeNode(sdir.Name) { Tag = sdir };
                        if (sdir.GetDirectories().Length > 0)
                            dnode.Nodes.Add("...");
                        node.Nodes.Add(dnode);
                    }

                    catch (UnauthorizedAccessException)
                    {
                        node.Nodes.Add(new TreeNode("Доступ запрещен"));
                    }
                }
            }
        }
    }
}
        
