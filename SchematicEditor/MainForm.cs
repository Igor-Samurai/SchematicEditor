using SchematicEditor.Domain;
using SchematicEditor.DrawningControls;
using SchematicEditor.XML;
using System.Security.Cryptography;

namespace SchematicEditor
{
    public partial class MainForm : Form
    {
        private List<Block> _blocks;
        private MainDrawingControl _mainDrawingControl;
        private string _pathInFile;
        public MainForm()
        {
            InitializeComponent();
            _blocks = new List<Block>();
            _mainDrawingControl = new MainDrawingControl(_blocks);
            p_draw.Controls.Add(_mainDrawingControl);
            ContextMenuStrip = cms_mainMenu;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            BlockFactoryForm BFF = new BlockFactoryForm();
            BFF.ShowDialog();
            if (BFF.Block != null)
            {
                _blocks.Add(BFF.Block);
            }
            else
            {
                MessageBox.Show("Не удалось добавить блок");
            }
            UpdateListBox();
            _mainDrawingControl.UpdateDrawing();
        }

        private void TSMI_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (_blocks.Count > 0)
                {
                    Save();
                }
                else
                {
                    MessageBox.Show("Список элементов пуст, сохранять нечего");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TSMI_open_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML файлы (*.xml)|*.xml|Все файлы (*.*)|*.*";
                ofd.DefaultExt = "xml";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _pathInFile = ofd.FileName;

                    JobWithExcel JWE = new JobWithExcel(_pathInFile);
                    _blocks.Clear();
                    // Загружаем список блоков из выбранного файла
                    JWE.Deserialize(_blocks);

                    UpdateListBox();

                    _mainDrawingControl.UpdateDrawing();

                    MessageBox.Show($"Загружено {_blocks.Count} блоков из {ofd.FileName}");
                }
            }
        }

        private void Save()
        {
            if (_pathInFile == null)
            {
                SaveAs();
            }
            else
            {
                JobWithExcel JWE = new JobWithExcel(_pathInFile);
                JWE.Serialize(_blocks);
                MessageBox.Show("Сохранение выполнено");
            }
        }

        private void SaveAs()
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "XML файлы (*.xml)|*.xml|Все файлы (*.*)|*.*";
                    sfd.DefaultExt = "xml";
                    sfd.FileName = "blocks.xml";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        _pathInFile = sfd.FileName;
                        JobWithExcel JWE = new JobWithExcel(_pathInFile);
                        JWE.Serialize(_blocks);
                        MessageBox.Show($"Сохранено в {sfd.FileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (lb_listBloks.SelectedItem != null)
            {
                BlockFactoryForm BFF = new BlockFactoryForm(_blocks[lb_listBloks.SelectedIndex]);
                BFF.ShowDialog();
                if (BFF.Block != null)
                {
                    _blocks[lb_listBloks.SelectedIndex] = BFF.Block;
                }
                else
                {
                    MessageBox.Show("Не удалось редактировать блок");
                }
                UpdateListBox();
                _mainDrawingControl.UpdateDrawing();
            }
            else
            {
                MessageBox.Show("Не выбран элемент для редактирования");
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (lb_listBloks.SelectedItem != null)
            {
                _blocks.Remove((Block)lb_listBloks.SelectedItem);
                UpdateListBox();
                _mainDrawingControl.UpdateDrawing();
            }
            else
            {
                MessageBox.Show("Не выбран элемент для удаления");
            }
        }

        private void TSMI_saveAs_Click(object sender, EventArgs e)
        {
            try
            {
                if (_blocks.Count > 0)
                {
                    SaveAs();
                }
                else
                {
                    MessageBox.Show("Список элементов пуст, сохранять нечего");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TSMI_exit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void UpdateListBox()
        {
            lb_listBloks.DataSource = null;
            lb_listBloks.DataSource = _blocks;
            lb_listBloks.DisplayMember = "Name";
        }

        private void TSMI_create_Click(object sender, EventArgs e)
        {
            if (_blocks.Count > 0)
            {
                var result = MessageBox.Show(
                "Вы хотите сохранить изменения?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

                if (result == DialogResult.Yes)
                {
                    Save();
                }
            }
            _pathInFile = null;
            _blocks.Clear();
            UpdateListBox();
            _mainDrawingControl.UpdateDrawing();
        }
    }
}
