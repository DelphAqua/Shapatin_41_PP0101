using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using static System.Windows.Forms.LinkLabel;

namespace Citimatic
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            this.CenterToScreen();
            LoadScheduleData();
        }

        private void ExportToExcel()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.FilterIndex = 2;
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    try
                    {
                        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                        using (ExcelPackage excelPackage = new ExcelPackage())
                        {
                            ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Schedule");

                            for (int i = 0; i < DataGrid.Columns.Count; i++)
                            {
                                worksheet.Cells[1, i + 1].Value = DataGrid.Columns[i].HeaderText;
                            }

                            for (int i = 0; i < DataGrid.Rows.Count; i++)
                            {
                                for (int j = 0; j < DataGrid.Columns.Count; j++)
                                {
                                    worksheet.Cells[i + 2, j + 1].Value = DataGrid.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            FileInfo fi = new FileInfo(filePath);
                            excelPackage.SaveAs(fi);
                        }

                        MessageBox.Show("Данные успешно экспортированы в файл Excel.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadScheduleData()
        {
            DataTable dataTable = DatabaseHelper.ExecuteQuery("SELECT * FROM Schedule");
            DataGrid.DataSource = dataTable;

            DataGrid.Columns["Date"].HeaderText = "Дата";
            DataGrid.Columns["Time"].HeaderText = "Время";
            DataGrid.Columns["Location"].HeaderText = "Место";
            DataGrid.Columns["Weight"].HeaderText = "Вес";
        }

        private void SearchTotalWeight()
        {
            try
            {
                string query = "SELECT SUM(Weight) FROM Schedule WHERE Date BETWEEN @StartDate AND @EndDate";
                object result = DatabaseHelper.ExecuteScalar(query,
                    new SQLiteParameter("@StartDate", OtDatePicker.Value.ToString("yyyy-MM-dd")),
                    new SQLiteParameter("@EndDate", DoDatePicker.Value.ToString("yyyy-MM-dd")));

                double totalWeight = result != null && result != DBNull.Value ? Convert.ToDouble(result) : 0;
                WeaghtLabel.Text = "Общий вес мусора за временной промежуток: " + totalWeight + "кг";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void SearchByID()
        {
            try
            {
                string query = "SELECT * FROM Schedule WHERE Id = @ID";
                DataTable dataTable = DatabaseHelper.ExecuteQuery(query, new SQLiteParameter("@ID", IdTBox.Text));
                DataGrid.DataSource = dataTable;

                DataGrid.Columns["Date"].HeaderText = "Дата";
                DataGrid.Columns["Time"].HeaderText = "Время";
                DataGrid.Columns["Location"].HeaderText = "Место";
                DataGrid.Columns["Weight"].HeaderText = "Вес";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void SearchByDateRange()
        {
            try
            {
                string query = "SELECT * FROM Schedule WHERE Date BETWEEN @StartDate AND @EndDate";
                DataTable dataTable = DatabaseHelper.ExecuteQuery(query,
                    new SQLiteParameter("@StartDate", OtDatePicker.Value.ToString("yyyy-MM-dd")),
                    new SQLiteParameter("@EndDate", DoDatePicker.Value.ToString("yyyy-MM-dd")));
                DataGrid.DataSource = dataTable;

                DataGrid.Columns["Date"].HeaderText = "Дата";
                DataGrid.Columns["Time"].HeaderText = "Время";
                DataGrid.Columns["Location"].HeaderText = "Место";
                DataGrid.Columns["Weight"].HeaderText = "Вес";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            SearchByDateRange();
            SearchTotalWeight();
        }

        private void SearchByIdButton_Click(object sender, EventArgs e)
        {
            SearchByID();
        }

        private void LeaveButton_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm();
            menuForm.Show();
            this.Hide();
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }
    }
}
