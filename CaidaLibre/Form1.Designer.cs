namespace CaidaLibre
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.LBLTitulo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CBODatoConocido = new System.Windows.Forms.ComboBox();
            this.BTNIniciar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.TXTResultadoVFinal = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.TXTResultadoTiempo = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.TXTResultadoAltura = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.BTNReiniciar = new System.Windows.Forms.Button();
            this.CajaDatoX = new System.Windows.Forms.NumericUpDown();
            this.PCBImagenArbol = new System.Windows.Forms.PictureBox();
            this.PCBContenedorImagenArbol = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.CajaDatoX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBImagenArbol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBContenedorImagenArbol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LBLTitulo
            // 
            this.LBLTitulo.AutoSize = true;
            this.LBLTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLTitulo.Location = new System.Drawing.Point(377, 9);
            this.LBLTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LBLTitulo.Name = "LBLTitulo";
            this.LBLTitulo.Size = new System.Drawing.Size(268, 46);
            this.LBLTitulo.TabIndex = 0;
            this.LBLTitulo.Text = "CAIDA LIBRE";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 104);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gravedad :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 145);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Dato Conocido :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(811, 104);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Formulario";
            // 
            // CBODatoConocido
            // 
            this.CBODatoConocido.DisplayMember = "1";
            this.CBODatoConocido.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBODatoConocido.FormattingEnabled = true;
            this.CBODatoConocido.Items.AddRange(new object[] {
            "Altura \t",
            "Tiempo ",
            "Velocidad Final"});
            this.CBODatoConocido.Location = new System.Drawing.Point(156, 145);
            this.CBODatoConocido.Margin = new System.Windows.Forms.Padding(4);
            this.CBODatoConocido.Name = "CBODatoConocido";
            this.CBODatoConocido.Size = new System.Drawing.Size(160, 24);
            this.CBODatoConocido.TabIndex = 9;
            this.CBODatoConocido.ValueMember = "1";
            // 
            // BTNIniciar
            // 
            this.BTNIniciar.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.BTNIniciar.Location = new System.Drawing.Point(446, 104);
            this.BTNIniciar.Name = "BTNIniciar";
            this.BTNIniciar.Size = new System.Drawing.Size(129, 43);
            this.BTNIniciar.TabIndex = 10;
            this.BTNIniciar.Text = "Iniciar";
            this.BTNIniciar.UseVisualStyleBackColor = false;
            this.BTNIniciar.Click += new System.EventHandler(this.BTNIniciar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(811, 533);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 17);
            this.label4.TabIndex = 12;
            this.label4.Text = "Resultados";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(718, 575);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 17);
            this.label5.TabIndex = 13;
            this.label5.Text = "Velocidad final :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(718, 615);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 17);
            this.label6.TabIndex = 14;
            this.label6.Text = "Tiempo :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(718, 646);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 17);
            this.label7.TabIndex = 15;
            this.label7.Text = "Altura :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(718, 684);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 17);
            this.label8.TabIndex = 16;
            this.label8.Text = "Velocidad inicial :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(718, 714);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 17);
            this.label9.TabIndex = 17;
            this.label9.Text = "Gravedad :";
            // 
            // TXTResultadoVFinal
            // 
            // 
            // 
            // 
            this.TXTResultadoVFinal.Border.Class = "TextBoxBorder";
            this.TXTResultadoVFinal.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTResultadoVFinal.Location = new System.Drawing.Point(851, 575);
            this.TXTResultadoVFinal.Margin = new System.Windows.Forms.Padding(4);
            this.TXTResultadoVFinal.Name = "TXTResultadoVFinal";
            this.TXTResultadoVFinal.PreventEnterBeep = true;
            this.TXTResultadoVFinal.Size = new System.Drawing.Size(133, 23);
            this.TXTResultadoVFinal.TabIndex = 18;
            // 
            // TXTResultadoTiempo
            // 
            // 
            // 
            // 
            this.TXTResultadoTiempo.Border.Class = "TextBoxBorder";
            this.TXTResultadoTiempo.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTResultadoTiempo.Location = new System.Drawing.Point(851, 615);
            this.TXTResultadoTiempo.Margin = new System.Windows.Forms.Padding(4);
            this.TXTResultadoTiempo.Name = "TXTResultadoTiempo";
            this.TXTResultadoTiempo.PreventEnterBeep = true;
            this.TXTResultadoTiempo.Size = new System.Drawing.Size(133, 23);
            this.TXTResultadoTiempo.TabIndex = 19;
            // 
            // TXTResultadoAltura
            // 
            // 
            // 
            // 
            this.TXTResultadoAltura.Border.Class = "TextBoxBorder";
            this.TXTResultadoAltura.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTResultadoAltura.Location = new System.Drawing.Point(851, 646);
            this.TXTResultadoAltura.Margin = new System.Windows.Forms.Padding(4);
            this.TXTResultadoAltura.Name = "TXTResultadoAltura";
            this.TXTResultadoAltura.PreventEnterBeep = true;
            this.TXTResultadoAltura.Size = new System.Drawing.Size(133, 23);
            this.TXTResultadoAltura.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(153, 104);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(91, 17);
            this.label10.TabIndex = 23;
            this.label10.Text = " 9,81 (m/s^2)";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(848, 684);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(71, 17);
            this.label11.TabIndex = 24;
            this.label11.Text = " 0 (m/s^2)";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(848, 714);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 17);
            this.label12.TabIndex = 25;
            this.label12.Text = " 9,81 (m/s^2)";
            // 
            // BTNReiniciar
            // 
            this.BTNReiniciar.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.BTNReiniciar.Location = new System.Drawing.Point(446, 162);
            this.BTNReiniciar.Name = "BTNReiniciar";
            this.BTNReiniciar.Size = new System.Drawing.Size(129, 43);
            this.BTNReiniciar.TabIndex = 29;
            this.BTNReiniciar.Text = "Reiniciar";
            this.BTNReiniciar.UseVisualStyleBackColor = false;
            this.BTNReiniciar.Click += new System.EventHandler(this.BTNReiniciar_Click_1);
            // 
            // CajaDatoX
            // 
            this.CajaDatoX.Location = new System.Drawing.Point(24, 182);
            this.CajaDatoX.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.CajaDatoX.Name = "CajaDatoX";
            this.CajaDatoX.Size = new System.Drawing.Size(292, 23);
            this.CajaDatoX.TabIndex = 30;
            // 
            // PCBImagenArbol
            // 
            this.PCBImagenArbol.BackgroundImage = global::CaidaLibre.Properties.Resources.arbolito1;
            this.PCBImagenArbol.Location = new System.Drawing.Point(32, 242);
            this.PCBImagenArbol.Name = "PCBImagenArbol";
            this.PCBImagenArbol.Size = new System.Drawing.Size(579, 524);
            this.PCBImagenArbol.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.PCBImagenArbol.TabIndex = 28;
            this.PCBImagenArbol.TabStop = false;
            // 
            // PCBContenedorImagenArbol
            // 
            this.PCBContenedorImagenArbol.Location = new System.Drawing.Point(12, 229);
            this.PCBContenedorImagenArbol.Name = "PCBContenedorImagenArbol";
            this.PCBContenedorImagenArbol.Size = new System.Drawing.Size(644, 561);
            this.PCBContenedorImagenArbol.TabIndex = 26;
            this.PCBContenedorImagenArbol.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::CaidaLibre.Properties.Resources.Screenshot_2026_08_11_135048;
            this.pictureBox1.Location = new System.Drawing.Point(673, 141);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(340, 388);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1039, 802);
            this.Controls.Add(this.CajaDatoX);
            this.Controls.Add(this.BTNReiniciar);
            this.Controls.Add(this.PCBImagenArbol);
            this.Controls.Add(this.PCBContenedorImagenArbol);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.TXTResultadoAltura);
            this.Controls.Add(this.TXTResultadoTiempo);
            this.Controls.Add(this.TXTResultadoVFinal);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BTNIniciar);
            this.Controls.Add(this.CBODatoConocido);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LBLTitulo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.CajaDatoX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBImagenArbol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBContenedorImagenArbol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LBLTitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CBODatoConocido;
        private System.Windows.Forms.Button BTNIniciar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTResultadoVFinal;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTResultadoTiempo;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTResultadoAltura;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox PCBContenedorImagenArbol;
        private System.Windows.Forms.PictureBox PCBImagenArbol;
        private System.Windows.Forms.Button BTNReiniciar;
        private System.Windows.Forms.NumericUpDown CajaDatoX;
    }
}

