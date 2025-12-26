using System;
using System.Windows.Forms;

// Используем глобальное пространство имен, как и Program.cs
public partial class FormZoo : Form
{
    public FormZoo()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Zoo Management System";
        this.Size = new System.Drawing.Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
    }
}
