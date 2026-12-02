
namespace InstalacaoMySQL
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Lbl_Titulo = new System.Windows.Forms.Label();
            this.Lbl_Telefone = new System.Windows.Forms.Label();
            this.Lbl_CPF = new System.Windows.Forms.Label();
            this.Lbl_RG = new System.Windows.Forms.Label();
            this.Lbl_Notificacao = new System.Windows.Forms.Label();
            this.Txt_Notificacao = new System.Windows.Forms.TextBox();
            this.Btn_Mensagem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Lbl_Titulo
            // 
            this.Lbl_Titulo.AutoSize = true;
            this.Lbl_Titulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Titulo.ForeColor = System.Drawing.Color.White;
            this.Lbl_Titulo.Location = new System.Drawing.Point(79, 31);
            this.Lbl_Titulo.Name = "Lbl_Titulo";
            this.Lbl_Titulo.Size = new System.Drawing.Size(577, 60);
            this.Lbl_Titulo.TabIndex = 0;
            this.Lbl_Titulo.Text = "Instalação do MySQL: Botão direito no nome do projeto, \r\nNuget, Procurar, MySQL I" +
    "nstalar";
            // 
            // Lbl_Telefone
            // 
            this.Lbl_Telefone.AutoSize = true;
            this.Lbl_Telefone.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Telefone.ForeColor = System.Drawing.Color.White;
            this.Lbl_Telefone.Location = new System.Drawing.Point(79, 119);
            this.Lbl_Telefone.Name = "Lbl_Telefone";
            this.Lbl_Telefone.Size = new System.Drawing.Size(97, 25);
            this.Lbl_Telefone.TabIndex = 1;
            this.Lbl_Telefone.Text = "Telefone: ";
            // 
            // Lbl_CPF
            // 
            this.Lbl_CPF.AutoSize = true;
            this.Lbl_CPF.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_CPF.ForeColor = System.Drawing.Color.White;
            this.Lbl_CPF.Location = new System.Drawing.Point(110, 169);
            this.Lbl_CPF.Name = "Lbl_CPF";
            this.Lbl_CPF.Size = new System.Drawing.Size(56, 25);
            this.Lbl_CPF.TabIndex = 2;
            this.Lbl_CPF.Text = "CPF: ";
            this.Lbl_CPF.Click += new System.EventHandler(this.label2_Click);
            // 
            // Lbl_RG
            // 
            this.Lbl_RG.AutoSize = true;
            this.Lbl_RG.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_RG.ForeColor = System.Drawing.Color.White;
            this.Lbl_RG.Location = new System.Drawing.Point(110, 219);
            this.Lbl_RG.Name = "Lbl_RG";
            this.Lbl_RG.Size = new System.Drawing.Size(43, 25);
            this.Lbl_RG.TabIndex = 3;
            this.Lbl_RG.Text = "RG:";
            // 
            // Lbl_Notificacao
            // 
            this.Lbl_Notificacao.AutoSize = true;
            this.Lbl_Notificacao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Notificacao.Location = new System.Drawing.Point(26, 325);
            this.Lbl_Notificacao.Name = "Lbl_Notificacao";
            this.Lbl_Notificacao.Size = new System.Drawing.Size(171, 21);
            this.Lbl_Notificacao.TabIndex = 4;
            this.Lbl_Notificacao.Text = "Digite a Notificação: ";
            // 
            // Txt_Notificacao
            // 
            this.Txt_Notificacao.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Notificacao.Location = new System.Drawing.Point(209, 265);
            this.Txt_Notificacao.Multiline = true;
            this.Txt_Notificacao.Name = "Txt_Notificacao";
            this.Txt_Notificacao.Size = new System.Drawing.Size(447, 134);
            this.Txt_Notificacao.TabIndex = 5;
            // 
            // Btn_Mensagem
            // 
            this.Btn_Mensagem.BackColor = System.Drawing.Color.Black;
            this.Btn_Mensagem.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Mensagem.ForeColor = System.Drawing.Color.White;
            this.Btn_Mensagem.Location = new System.Drawing.Point(359, 405);
            this.Btn_Mensagem.Name = "Btn_Mensagem";
            this.Btn_Mensagem.Size = new System.Drawing.Size(154, 39);
            this.Btn_Mensagem.TabIndex = 6;
            this.Btn_Mensagem.Text = "Mensagem";
            this.Btn_Mensagem.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Btn_Mensagem);
            this.Controls.Add(this.Txt_Notificacao);
            this.Controls.Add(this.Lbl_Notificacao);
            this.Controls.Add(this.Lbl_RG);
            this.Controls.Add(this.Lbl_CPF);
            this.Controls.Add(this.Lbl_Telefone);
            this.Controls.Add(this.Lbl_Titulo);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl_Titulo;
        private System.Windows.Forms.Label Lbl_Telefone;
        private System.Windows.Forms.Label Lbl_CPF;
        private System.Windows.Forms.Label Lbl_RG;
        private System.Windows.Forms.Label Lbl_Notificacao;
        private System.Windows.Forms.TextBox Txt_Notificacao;
        private System.Windows.Forms.Button Btn_Mensagem;
    }
}

