namespace Strategy
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.comboStrategy = new System.Windows.Forms.ComboBox();
            this.labelInfo = new System.Windows.Forms.Label();
            this.textDistance = new System.Windows.Forms.TextBox();
            this.btnSetStrategy = new System.Windows.Forms.Button();
            this.btnAttack = new System.Windows.Forms.Button();
            this.btnDefend = new System.Windows.Forms.Button();
            this.btnSpecial = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelPlayerInfo = new System.Windows.Forms.Label();
            this.labelEnemyInfo = new System.Windows.Forms.Label();
            this.btnMove = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboStrategy
            // 
            this.comboStrategy.FormattingEnabled = true;
            this.comboStrategy.Location = new System.Drawing.Point(148, 63);
            this.comboStrategy.Name = "comboStrategy";
            this.comboStrategy.Size = new System.Drawing.Size(134, 21);
            this.comboStrategy.TabIndex = 0;
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.Location = new System.Drawing.Point(3, 12);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(137, 13);
            this.labelInfo.TabIndex = 1;
            this.labelInfo.Text = "Інформація про стратегію";
            // 
            // textDistance
            // 
            this.textDistance.Location = new System.Drawing.Point(148, 125);
            this.textDistance.Name = "textDistance";
            this.textDistance.Size = new System.Drawing.Size(134, 20);
            this.textDistance.TabIndex = 2;
            // 
            // btnSetStrategy
            // 
            this.btnSetStrategy.Location = new System.Drawing.Point(16, 36);
            this.btnSetStrategy.Name = "btnSetStrategy";
            this.btnSetStrategy.Size = new System.Drawing.Size(105, 48);
            this.btnSetStrategy.TabIndex = 3;
            this.btnSetStrategy.Text = "Set Strategy";
            this.btnSetStrategy.UseVisualStyleBackColor = true;
            this.btnSetStrategy.Click += new System.EventHandler(this.btnSetStrategy_Click);
            // 
            // btnAttack
            // 
            this.btnAttack.BackColor = System.Drawing.Color.IndianRed;
            this.btnAttack.Location = new System.Drawing.Point(17, 33);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(116, 93);
            this.btnAttack.TabIndex = 4;
            this.btnAttack.Text = "Attack";
            this.btnAttack.UseVisualStyleBackColor = false;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // btnDefend
            // 
            this.btnDefend.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnDefend.Location = new System.Drawing.Point(164, 33);
            this.btnDefend.Name = "btnDefend";
            this.btnDefend.Size = new System.Drawing.Size(116, 93);
            this.btnDefend.TabIndex = 5;
            this.btnDefend.Text = "Defend";
            this.btnDefend.UseVisualStyleBackColor = false;
            this.btnDefend.Click += new System.EventHandler(this.btnDefend_Click);
            // 
            // btnSpecial
            // 
            this.btnSpecial.BackColor = System.Drawing.Color.LawnGreen;
            this.btnSpecial.Location = new System.Drawing.Point(313, 33);
            this.btnSpecial.Name = "btnSpecial";
            this.btnSpecial.Size = new System.Drawing.Size(116, 93);
            this.btnSpecial.TabIndex = 6;
            this.btnSpecial.Text = "Special";
            this.btnSpecial.UseVisualStyleBackColor = false;
            this.btnSpecial.Click += new System.EventHandler(this.btnSpecial_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Linen;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnSpecial);
            this.panel1.Controls.Add(this.btnAttack);
            this.panel1.Controls.Add(this.btnDefend);
            this.panel1.Location = new System.Drawing.Point(29, 274);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(442, 164);
            this.panel1.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Action";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(499, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(289, 208);
            this.label1.TabIndex = 8;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // labelPlayerInfo
            // 
            this.labelPlayerInfo.AutoSize = true;
            this.labelPlayerInfo.Location = new System.Drawing.Point(15, 38);
            this.labelPlayerInfo.Name = "labelPlayerInfo";
            this.labelPlayerInfo.Size = new System.Drawing.Size(0, 13);
            this.labelPlayerInfo.TabIndex = 9;
            // 
            // labelEnemyInfo
            // 
            this.labelEnemyInfo.AutoSize = true;
            this.labelEnemyInfo.Location = new System.Drawing.Point(280, 38);
            this.labelEnemyInfo.Name = "labelEnemyInfo";
            this.labelEnemyInfo.Size = new System.Drawing.Size(0, 13);
            this.labelEnemyInfo.TabIndex = 10;
            // 
            // btnMove
            // 
            this.btnMove.Location = new System.Drawing.Point(16, 97);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(105, 48);
            this.btnMove.TabIndex = 11;
            this.btnMove.Text = "Move";
            this.btnMove.UseVisualStyleBackColor = true;
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Linen;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.btnMove);
            this.panel2.Controls.Add(this.textDistance);
            this.panel2.Controls.Add(this.comboStrategy);
            this.panel2.Controls.Add(this.btnSetStrategy);
            this.panel2.Location = new System.Drawing.Point(495, 274);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(293, 164);
            this.panel2.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(145, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Strategy";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(145, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Move";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.labelInfo);
            this.panel3.Controls.Add(this.labelPlayerInfo);
            this.panel3.Controls.Add(this.labelEnemyInfo);
            this.panel3.Location = new System.Drawing.Point(29, 53);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(442, 164);
            this.panel3.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboStrategy;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.TextBox textDistance;
        private System.Windows.Forms.Button btnSetStrategy;
        private System.Windows.Forms.Button btnAttack;
        private System.Windows.Forms.Button btnDefend;
        private System.Windows.Forms.Button btnSpecial;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelPlayerInfo;
        private System.Windows.Forms.Label labelEnemyInfo;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
    }
}

