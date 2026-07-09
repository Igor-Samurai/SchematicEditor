namespace SchematicEditor
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            lb_listBloks = new ListBox();
            p_draw = new Panel();
            cms_mainMenu = new ContextMenuStrip(components);
            TSMI_file = new ToolStripMenuItem();
            TSMI_create = new ToolStripMenuItem();
            TSMI_open = new ToolStripMenuItem();
            TSMI_save = new ToolStripMenuItem();
            TSMI_saveAs = new ToolStripMenuItem();
            TSMI_exit = new ToolStripMenuItem();
            btn_add = new Button();
            btn_edit = new Button();
            btn_delete = new Button();
            cms_mainMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lb_listBloks
            // 
            lb_listBloks.FormattingEnabled = true;
            lb_listBloks.Location = new Point(12, 12);
            lb_listBloks.Name = "lb_listBloks";
            lb_listBloks.Size = new Size(143, 379);
            lb_listBloks.TabIndex = 0;
            // 
            // p_draw
            // 
            p_draw.Location = new Point(161, 12);
            p_draw.Name = "p_draw";
            p_draw.Size = new Size(627, 466);
            p_draw.TabIndex = 1;
            // 
            // cms_mainMenu
            // 
            cms_mainMenu.Items.AddRange(new ToolStripItem[] { TSMI_file });
            cms_mainMenu.Name = "cms_mainMenu";
            cms_mainMenu.Size = new Size(104, 26);
            // 
            // TSMI_file
            // 
            TSMI_file.DropDownItems.AddRange(new ToolStripItem[] { TSMI_create, TSMI_open, TSMI_save, TSMI_saveAs, TSMI_exit });
            TSMI_file.Name = "TSMI_file";
            TSMI_file.Size = new Size(103, 22);
            TSMI_file.Text = "Файл";
            // 
            // TSMI_create
            // 
            TSMI_create.Name = "TSMI_create";
            TSMI_create.Size = new Size(180, 22);
            TSMI_create.Text = "Создать";
            TSMI_create.Click += TSMI_create_Click;
            // 
            // TSMI_open
            // 
            TSMI_open.Name = "TSMI_open";
            TSMI_open.Size = new Size(180, 22);
            TSMI_open.Text = "Открыть";
            TSMI_open.Click += TSMI_open_Click;
            // 
            // TSMI_save
            // 
            TSMI_save.Name = "TSMI_save";
            TSMI_save.Size = new Size(180, 22);
            TSMI_save.Text = "Сохранить";
            TSMI_save.Click += TSMI_save_Click;
            // 
            // TSMI_saveAs
            // 
            TSMI_saveAs.Name = "TSMI_saveAs";
            TSMI_saveAs.Size = new Size(180, 22);
            TSMI_saveAs.Text = "Сохранить как";
            TSMI_saveAs.Click += TSMI_saveAs_Click;
            // 
            // TSMI_exit
            // 
            TSMI_exit.Name = "TSMI_exit";
            TSMI_exit.Size = new Size(180, 22);
            TSMI_exit.Text = "Выйти";
            TSMI_exit.Click += TSMI_exit_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(12, 397);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(143, 23);
            btn_add.TabIndex = 0;
            btn_add.Text = "Добавить";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(12, 426);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(143, 23);
            btn_edit.TabIndex = 0;
            btn_edit.Text = "Редактировать";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(12, 455);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(143, 23);
            btn_delete.TabIndex = 3;
            btn_delete.Text = "Удалить";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 487);
            Controls.Add(btn_delete);
            Controls.Add(btn_edit);
            Controls.Add(btn_add);
            Controls.Add(p_draw);
            Controls.Add(lb_listBloks);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            Text = "MainForm";
            cms_mainMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ListBox lb_listBloks;
        private Panel p_draw;
        private ContextMenuStrip cms_mainMenu;
        private ToolStripMenuItem TSMI_file;
        private ToolStripMenuItem TSMI_create;
        private ToolStripMenuItem TSMI_open;
        private ToolStripMenuItem TSMI_save;
        private ToolStripMenuItem TSMI_saveAs;
        private ToolStripMenuItem TSMI_exit;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_delete;
    }
}