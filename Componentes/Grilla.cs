using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    internal class Grilla
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public int columnas { get; set; }
        public int filas { get; set; }
        public int embeded { get; set; }
        public TableLayoutPanel grid = new();
        Boolean created;

        public Grilla()
        {

        }

        public void buildGrid()
        {
            if (!created)
            {
                this.grid.BackColor = Color.FromArgb(28, 28, 28);
                this.grid.Padding = new Padding(0);
                this.grid.Margin = new Padding(0);
                this.grid.Controls.Clear();
                this.grid.RowStyles.Clear();
                this.grid.ColumnStyles.Clear();
                this.grid.EnableDoubleBuferring();
                this.grid.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;

                this.grid.ColumnCount = this.columnas;
                this.grid.RowCount = this.filas;
                this.grid.Dock = DockStyle.Fill;
                this.grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                this.grid.Name = this.nombre;
                for (int i = 0; i < filas; i++)
                {
                    this.grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / filas));
                }
                for (int i = 0; i < columnas; i++)
                {
                    this.grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 / columnas));
                }
            }
        }

        public void buildGridOnCreate()
        {
            if (!created)
            {
                this.grid.BackColor = Color.FromArgb(28, 28, 28);
                this.grid.Padding = new Padding(0);
                this.grid.Margin = new Padding(0);
                this.grid.Controls.Clear();
                this.grid.RowStyles.Clear();
                this.grid.ColumnStyles.Clear();
                this.grid.EnableDoubleBuferring();
                this.grid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;

                this.grid.ColumnCount = this.columnas;
                this.grid.RowCount = this.filas;
                this.grid.Dock = DockStyle.Fill;
                this.grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                this.grid.Name = this.nombre;
                for (int i = 0; i < filas; i++)
                {
                    this.grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / filas));
                }
                for (int i = 0; i < columnas; i++)
                {
                    this.grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 / columnas));
                }
            }
        }
    }
}

