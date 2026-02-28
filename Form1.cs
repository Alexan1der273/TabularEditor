using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Табличный_Editor_МИХАЙЛОВ
{
    public partial class Form1 : Form
    {
        private string currentFilePath = string.Empty;  // Путь к текущему файлу
        private bool isDarkTheme = false;              // Флаг темной темы
        private int selectedColumnIndex = -1; // Для хранения индекса выбранного столбца
        public Form1()
        {
            InitializeComponent(); // Инициализация компонентов формы
            InitializeDataGridView(); // Настройка DataGridView
            ApplyTheme(); // Применение начальной темы
        }
        private void InitializeDataGridView()
        {
            dataGridView1.Dock = DockStyle.Fill; // Растягивание таблицы на всю форму
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // Фиксация ко всем краям
            // Настройка выделения
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = dataGridView1.ColumnHeadersDefaultCellStyle.BackColor;
            dataGridView1.Columns.Add("Column1", "Столбец 1"); // Добавление пустой строки по умолчанию
            dataGridView1.Rows.Add();
        }
        #region Методы темы и заголовка
        private void ApplyTheme()
        {
            if (isDarkTheme)
            {
                // Темная тема
                this.BackColor = Color.FromArgb(32, 32, 32);  // Цвет фона формы
                this.ForeColor = Color.White;
                dataGridView1.BackgroundColor = Color.FromArgb(64, 64, 64); // Цвет фона таблицы
                dataGridView1.GridColor = Color.Gray; // Цвет сетки таблицы
                dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64); // Цвет ячеек
                dataGridView1.DefaultCellStyle.ForeColor = Color.White; // Цвет текста в ячейках
                // Кнопки
                btnAddRow.BackColor = Color.FromArgb(64, 64, 64); // Цвет фона кнопки "Добавить строку"
                btnAddRow.ForeColor = Color.White; // Цвет текста кнопки
                btnAddColumn.BackColor = Color.FromArgb(64, 64, 64); // Аналогично для других кнопок
                btnAddColumn.ForeColor = Color.White;
                btnDeleteRow.BackColor = Color.FromArgb(64, 64, 64);
                btnDeleteRow.ForeColor = Color.White;
                btnDeleteColumn.ForeColor = Color.White;

                // Изменяем стиль кнопок для отображения фона
                btnAddRow.FlatStyle = FlatStyle.Flat; // Плоский стиль кнопки
                btnAddColumn.FlatStyle = FlatStyle.Flat;
                btnDeleteRow.FlatStyle = FlatStyle.Flat;
                btnDeleteColumn.FlatStyle = FlatStyle.Flat;
            }
            else
            {
                // Светлая тема
                this.BackColor = SystemColors.Control;  // Стандартный цвет фона формы
                this.ForeColor = SystemColors.ControlText;
                dataGridView1.BackgroundColor = SystemColors.Window; // Цвет фона таблицы
                dataGridView1.GridColor = SystemColors.Control; // Цвет сетки таблицы
                dataGridView1.DefaultCellStyle.BackColor = SystemColors.Window; // Цвет ячеек
                // Кнопки
                btnAddRow.BackColor = SystemColors.Control;  // Стандартный цвет кнопки
                btnAddRow.ForeColor = SystemColors.ControlText; // Стандартный цвет текста
                btnAddColumn.BackColor = SystemColors.Control;
                btnAddColumn.ForeColor = SystemColors.ControlText;
                btnDeleteRow.BackColor = SystemColors.Control;
                btnDeleteRow.ForeColor = SystemColors.ControlText;
                btnDeleteColumn.ForeColor = SystemColors.ControlText;

                // Возвращаем стандартный стиль
                btnAddRow.FlatStyle = FlatStyle.Standard;
                btnAddColumn.FlatStyle = FlatStyle.Standard;
                btnDeleteRow.FlatStyle = FlatStyle.Standard;
                btnDeleteColumn.FlatStyle = FlatStyle.Standard;
            }

            // Обновляем отображение кнопок
            btnAddRow.Invalidate();
            btnAddColumn.Invalidate();
            btnDeleteRow.Invalidate();
        }
        private void UpdateWindowTitle()
        {
            string title = "Табличный редактор"; // Базовое название
            if (!string.IsNullOrEmpty(currentFilePath)) // Если файл открыт
            {
                title += " - " + Path.GetFileName(currentFilePath); // Добавить имя файла
            }
            this.Text = title; // Установить заголовок
        }
        #endregion
        private void btnAddRow_Click(object sender, EventArgs e) // Обработчик кнопки "Добавить строку"
        {
            dataGridView1.Rows.Add(); // Добавление пустой строки в DataGridView
        }


        #region Обработчики меню
        private void загрузкаИзCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog()) // Диалог открытия файла
            {
                ofd.Filter = "CSV files (*.csv)|*.csv"; // Фильтр для CSV файлов
                if (ofd.ShowDialog() == DialogResult.OK) // Если файл выбран
                {
                    LoadCsvFile(ofd.FileName);  // Загрузить данные
                }
            }
        }

        private void сохранениеВCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()) // Диалог сохранения файла
            {
                sfd.Filter = "CSV files (*.csv)|*.csv"; // Фильтр для CSV
                if (sfd.ShowDialog() == DialogResult.OK) // Если путь выбран
                {
                    SaveToCsv(sfd.FileName); // Сохранить данные
                }
            }
        }
        private void SaveFileAs()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = sfd.FileName;  // Обновить текущий путь
                    SaveToCsv(currentFilePath); // Сохранить данные
                }
            }
        }
        #endregion

        #region Работа с файлами
        private void LoadCsvFile(string path)
        {
            try
            {
                dataGridView1.Rows.Clear(); // Очистка строк
                dataGridView1.Columns.Clear();  // Очистка столбцов

                string[] lines = File.ReadAllLines(path); // Чтение всех строк файла
                if (lines.Length == 0) return; // Проверка на пустой файл

                // Добавление столбцов
                string[] headers = lines[0].Split(','); // Разделение первой строки
                foreach (string header in headers) // Создание столбцов
                {
                    dataGridView1.Columns.Add(header, header);
                }

                // Добавление данных
                for (int i = 1; i < lines.Length; i++) // Обход строк данных
                {
                    string[] rowData = lines[i].Split(','); // Разделение строки
                    dataGridView1.Rows.Add(rowData); // Добавление строки в таблицу
                }

                currentFilePath = path; // Сохранение пути файла
                UpdateWindowTitle(); // Обновление заголовка
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); // Обработка ошибок
            }
        }
        // Сохранение данных в CSV
        private void SaveToCsv(string filePath)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(filePath)) // Создание writer
                {
                        var headers = dataGridView1.Columns
                            .Cast<DataGridViewColumn>()
                            .Select(c => c.HeaderText); // Получение имен столбцов
                        sw.WriteLine(string.Join(",", headers));

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.IsNewRow) continue;
                            var cells = row.Cells
                                .Cast<DataGridViewCell>()
                                .Select(c => c.Value?.ToString() ?? "");
                            sw.WriteLine(string.Join(",", cells));
                        }
                    }

                    UpdateWindowTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        #endregion

        private void btnAddColumn_Click_1(object sender, EventArgs e)
        {
            try
            {
                string colName = "Column " + (dataGridView1.Columns.Count + 1);
                dataGridView1.Columns.Add(colName, colName);
                dataGridView1.Refresh(); // Принудительное обновление
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void темаОформленияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            ApplyTheme(); // Вызов метода
        }
        // Удаление выбранной строки
        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0) // Проверка выбора строки
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index); // Удаление выделенной строки
            }
        }

        private void btnDeleteColumn_Click(object sender, EventArgs e)
        {
            if (selectedColumnIndex == -1)
            {
                MessageBox.Show("Выберите столбец для удаления, кликнув на его заголовок!",
                              "Информация",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                return;
            }

            if (dataGridView1.Columns.Count <= 1)
            {
                MessageBox.Show("Нельзя удалить последний столбец!",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Columns.RemoveAt(selectedColumnIndex);
            selectedColumnIndex = -1;
            // Обновляем нумерацию столбцов
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].HeaderText = $"Столбец {i + 1}";
            }
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Сброс выбора столбца при клике на ячейку
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0)
            {
                selectedColumnIndex = -1;
                ClearColumnHighlight();
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Выбор столбца при клике на заголовок
            selectedColumnIndex = e.ColumnIndex;
            HighlightSelectedColumn(e.ColumnIndex);
        }
        #region Вспомогательные методы для выделения столбцов
        private void HighlightSelectedColumn(int columnIndex)
        {
            // Подсветка выбранного столбца
            ClearColumnHighlight();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[columnIndex].Style.BackColor = Color.LightBlue;
            }
        }

        private void ClearColumnHighlight()
        {
            // Сброс подсветки всех столбцов
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = dataGridView1.DefaultCellStyle.BackColor;
                }
            }
        }
        #endregion
    }
}

