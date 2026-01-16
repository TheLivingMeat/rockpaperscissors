namespace Rock_Paper_Scissors;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
        icons = new System.Windows.Forms.PictureBox();
        easy_btn = new System.Windows.Forms.CheckBox();
        medium_btn = new System.Windows.Forms.CheckBox();
        impossible_btn = new System.Windows.Forms.CheckBox();
        rock = new System.Windows.Forms.Button();
        paper = new System.Windows.Forms.Button();
        scissor = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)icons).BeginInit();
        SuspendLayout();
        // 
        // icons
        // 
        icons.Location = new System.Drawing.Point(75, 29);
        icons.Name = "icons";
        icons.Size = new System.Drawing.Size(318, 234);
        icons.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        icons.TabIndex = 0;
        icons.TabStop = false;
        // 
        // easy_btn
        // 
        easy_btn.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
        easy_btn.Checked = true;
        easy_btn.CheckState = System.Windows.Forms.CheckState.Checked;
        easy_btn.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        easy_btn.Location = new System.Drawing.Point(30, 304);
        easy_btn.Name = "easy_btn";
        easy_btn.Size = new System.Drawing.Size(103, 65);
        easy_btn.TabIndex = 1;
        easy_btn.Text = "EASY";
        easy_btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        easy_btn.UseVisualStyleBackColor = true;
        easy_btn.CheckedChanged += easy_btn_CheckedChanged;
        // 
        // medium_btn
        // 
        medium_btn.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
        medium_btn.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        medium_btn.Location = new System.Drawing.Point(139, 304);
        medium_btn.Name = "medium_btn";
        medium_btn.Size = new System.Drawing.Size(132, 65);
        medium_btn.TabIndex = 2;
        medium_btn.Text = "Medium";
        medium_btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        medium_btn.UseVisualStyleBackColor = true;
        medium_btn.CheckedChanged += medium_btn_CheckedChanged;
        // 
        // impossible_btn
        // 
        impossible_btn.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
        impossible_btn.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        impossible_btn.Location = new System.Drawing.Point(277, 304);
        impossible_btn.Name = "impossible_btn";
        impossible_btn.Size = new System.Drawing.Size(170, 65);
        impossible_btn.TabIndex = 3;
        impossible_btn.Text = "Impossible";
        impossible_btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        impossible_btn.UseVisualStyleBackColor = true;
        impossible_btn.CheckedChanged += impossible_btn_CheckedChanged;
        // 
        // rock
        // 
        rock.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        rock.Location = new System.Drawing.Point(59, 397);
        rock.Name = "rock";
        rock.Size = new System.Drawing.Size(103, 61);
        rock.TabIndex = 4;
        rock.Text = "Rock";
        rock.UseVisualStyleBackColor = true;
        rock.Click += rock_Click;
        // 
        // paper
        // 
        paper.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        paper.Location = new System.Drawing.Point(168, 397);
        paper.Name = "paper";
        paper.Size = new System.Drawing.Size(103, 61);
        paper.TabIndex = 5;
        paper.Text = "Paper";
        paper.UseVisualStyleBackColor = true;
        paper.Click += paper_Click;
        // 
        // scissor
        // 
        scissor.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        scissor.Location = new System.Drawing.Point(277, 397);
        scissor.Name = "scissor";
        scissor.Size = new System.Drawing.Size(116, 61);
        scissor.TabIndex = 6;
        scissor.Text = "Scissor";
        scissor.UseVisualStyleBackColor = true;
        scissor.Click += scissor_Click;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(108, 282);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(256, 28);
        label1.TabIndex = 7;
        label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(466, 466);
        ControlBox = false;
        Controls.Add(label1);
        Controls.Add(scissor);
        Controls.Add(paper);
        Controls.Add(rock);
        Controls.Add(impossible_btn);
        Controls.Add(medium_btn);
        Controls.Add(easy_btn);
        Controls.Add(icons);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
        MaximizeBox = false;
        MdiChildrenMinimizedAnchorBottom = false;
        MinimizeBox = false;
        ShowIcon = false;
        Text = "Game";
        ((System.ComponentModel.ISupportInitialize)icons).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button paper;
    private System.Windows.Forms.Button scissor;

    private System.Windows.Forms.Button rock;

    private System.Windows.Forms.CheckBox medium_btn;
    private System.Windows.Forms.CheckBox impossible_btn;

    private System.Windows.Forms.CheckBox easy_btn;

    private System.Windows.Forms.PictureBox icons;

    #endregion
}