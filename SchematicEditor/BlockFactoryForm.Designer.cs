namespace SchematicEditor
{
    partial class BlockFactoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tb_name = new TextBox();
            cb_typeBlock = new ComboBox();
            l_typeBlock = new Label();
            l_name = new Label();
            l_x = new Label();
            tb_x = new TextBox();
            l_y = new Label();
            tb_y = new TextBox();
            btn_saveBlock = new Button();
            cb_state = new ComboBox();
            l_state = new Label();
            SuspendLayout();
            // 
            // tb_name
            // 
            tb_name.Location = new Point(12, 76);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(229, 23);
            tb_name.TabIndex = 3;
            // 
            // cb_typeBlock
            // 
            cb_typeBlock.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_typeBlock.FormattingEnabled = true;
            cb_typeBlock.Items.AddRange(new object[] { "Окружность", "Ромб", "Квадрат" });
            cb_typeBlock.Location = new Point(12, 32);
            cb_typeBlock.Name = "cb_typeBlock";
            cb_typeBlock.Size = new Size(229, 23);
            cb_typeBlock.TabIndex = 4;
            // 
            // l_typeBlock
            // 
            l_typeBlock.AutoSize = true;
            l_typeBlock.Location = new Point(12, 14);
            l_typeBlock.Name = "l_typeBlock";
            l_typeBlock.Size = new Size(27, 15);
            l_typeBlock.TabIndex = 5;
            l_typeBlock.Text = "Тип";
            // 
            // l_name
            // 
            l_name.AutoSize = true;
            l_name.Location = new Point(12, 58);
            l_name.Name = "l_name";
            l_name.Size = new Size(31, 15);
            l_name.TabIndex = 6;
            l_name.Text = "Имя";
            // 
            // l_x
            // 
            l_x.AutoSize = true;
            l_x.Location = new Point(12, 102);
            l_x.Name = "l_x";
            l_x.Size = new Size(81, 15);
            l_x.TabIndex = 8;
            l_x.Text = "Координата x";
            // 
            // tb_x
            // 
            tb_x.Location = new Point(12, 120);
            tb_x.Name = "tb_x";
            tb_x.Size = new Size(106, 23);
            tb_x.TabIndex = 7;
            // 
            // l_y
            // 
            l_y.AutoSize = true;
            l_y.Location = new Point(124, 102);
            l_y.Name = "l_y";
            l_y.Size = new Size(81, 15);
            l_y.TabIndex = 10;
            l_y.Text = "Координата y";
            // 
            // tb_y
            // 
            tb_y.Location = new Point(124, 120);
            tb_y.Name = "tb_y";
            tb_y.Size = new Size(117, 23);
            tb_y.TabIndex = 9;
            // 
            // btn_saveBlock
            // 
            btn_saveBlock.Location = new Point(12, 193);
            btn_saveBlock.Name = "btn_saveBlock";
            btn_saveBlock.Size = new Size(229, 23);
            btn_saveBlock.TabIndex = 11;
            btn_saveBlock.Text = "Сохранить";
            btn_saveBlock.UseVisualStyleBackColor = true;
            btn_saveBlock.Click += btn_saveBlock_Click;
            // 
            // cb_state
            // 
            cb_state.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_state.FormattingEnabled = true;
            cb_state.Location = new Point(12, 164);
            cb_state.Name = "cb_state";
            cb_state.Size = new Size(229, 23);
            cb_state.TabIndex = 12;
            // 
            // l_state
            // 
            l_state.AutoSize = true;
            l_state.Location = new Point(12, 146);
            l_state.Name = "l_state";
            l_state.Size = new Size(27, 15);
            l_state.TabIndex = 13;
            l_state.Text = "Тип";
            // 
            // BlockFactoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(258, 226);
            Controls.Add(l_state);
            Controls.Add(cb_state);
            Controls.Add(btn_saveBlock);
            Controls.Add(l_y);
            Controls.Add(tb_y);
            Controls.Add(l_x);
            Controls.Add(tb_x);
            Controls.Add(l_name);
            Controls.Add(l_typeBlock);
            Controls.Add(cb_typeBlock);
            Controls.Add(tb_name);
            Name = "BlockFactoryForm";
            Text = "Работа с блоком";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_name;
        private ComboBox cb_typeBlock;
        private Label l_typeBlock;
        private Label l_name;
        private Label l_x;
        private TextBox tb_x;
        private Label l_y;
        private TextBox tb_y;
        private Button btn_saveBlock;
        private ComboBox cb_state;
        private Label l_state;
    }
}