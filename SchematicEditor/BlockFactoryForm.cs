using SchematicEditor.Domain;
using SchematicEditor.Enums;
using SchematicEditor.Factories;

namespace SchematicEditor
{
    public partial class BlockFactoryForm : Form
    {
        public Block Block { get; private set; }
        public BlockFactoryForm(Block Block)
        {
            InitializeComponent();
            this.Block = Block;
            tb_name.Text = Block.Name;
            tb_x.Text = Block.X.ToString();
            tb_y.Text = Block.Y.ToString();
            cb_typeBlock.DataSource = Enum.GetValues(typeof(TypeBlock));
            cb_state.DataSource = Enum.GetValues(typeof(StateBlock));
            cb_state.SelectedItem = Block.State;
            cb_typeBlock.SelectedItem = Block.Type;
        }

        public BlockFactoryForm()
        {
            InitializeComponent();
            cb_typeBlock.DataSource = Enum.GetValues(typeof(TypeBlock));
            cb_state.DataSource = Enum.GetValues(typeof(StateBlock));
            cb_typeBlock.SelectedIndex = 0;
            cb_state.SelectedIndex = 0;
            cb_state.Enabled = false;
        }


        private void btn_saveBlock_Click(object sender, EventArgs e)
        {
            BlockFactory BF = new BlockFactory(tb_name.Text, tb_x.Text, tb_y.Text, cb_typeBlock.Text, cb_state.Text);
            Block = BF.Build();
            this.Close();
        }
    }
}
