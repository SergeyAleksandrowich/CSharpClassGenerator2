using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CSharpClassGenerator
{
    /// <summary>
    /// Главная форма приложения — генератор C# классов v6.0
    /// Полностью адаптивный интерфейс с использованием TableLayoutPanel, Dock и Anchor.
    /// Все элементы подстраиваются под размер окна, кнопки всегда видны.
    /// Поддержка подсказок для типов свойств, генерация кода, предпросмотр, экспорт.
    /// </summary>
    public partial class MainForm : Form
    {
        // Сервис генерации кода — инкапсулирован как поле (композиция)
        private readonly CodeGeneratorService _generator = new CodeGeneratorService();

        // Поля для элементов интерфейса (для доступа из методов)
        private TextBox txtNamespace;
        private TextBox txtClassName;
        private DataGridView dgvProperties;
        private TextBox txtOutputPath;
        private RichTextBox rtbPreview;
        private CheckBox chkToString;
        private CheckBox chkEquals;

        private ToolTip typeToolTip;

        /// <summary>
        /// Конструктор формы.
        /// Вызывает метод инициализации интерфейса.
        /// </summary>
        public MainForm() => InitializeComponentCustom();

        /// <summary>
        /// Программная инициализация интерфейса с адаптивной компоновкой.
        /// </summary>
        private void InitializeComponentCustom()
        {
            this.Text = "Генератор C# классов v6.0 — Адаптивный интерфейс";
            this.WindowState = FormWindowState.Maximized; // Запуск на весь экран
            this.MinimumSize = new Size(1200, 700);
            this.BackColor = Color.FromArgb(240, 245, 250);

            ToolTip generalToolTip = new ToolTip
            {
                ToolTipTitle = "Подсказка",
                IsBalloon = true,
                AutoPopDelay = 15000,
                InitialDelay = 500
            };

            typeToolTip = new ToolTip
            {
                ToolTipTitle = "Описание типа свойства",
                IsBalloon = true,
                AutoPopDelay = 30000,
                InitialDelay = 300
            };

            // Главная компоновка — TableLayoutPanel (2 колонки, 2 строки)
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(20)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); // Левая 50%
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); // Правая 50%
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 85F)); // Верх 85%
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15F)); // Низ 15%

            // === Левая панель: Ввод данных (с прокруткой) ===
            ScrollableControl pnlInputScroll = new ScrollableControl
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            FlowLayoutPanel pnlInput = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10)
            };

            // Пространство имён
            Label lblNamespace = new Label { Text = "Пространство имён (namespace):", AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            generalToolTip.SetToolTip(lblNamespace, "Пример: MyApp.Models — как папка для класса.");

            txtNamespace = new TextBox { Width = 600, Text = "MyApp.Models", Font = new Font("Segoe UI", 12) };

            // Имя класса
            Label lblClassName = new Label { Text = "Имя класса:", AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            generalToolTip.SetToolTip(lblClassName, "Пример: Person — начинается с большой буквы.");

            txtClassName = new TextBox { Width = 600, Text = "Person", Font = new Font("Segoe UI", 12) };

            // Свойства класса
            Label lblProperties = new Label { Text = "Свойства класса:", Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true };
            generalToolTip.SetToolTip(lblProperties, "Добавьте свойства — данные класса.");

            dgvProperties = new DataGridView
            {
                Width = 640,
                Height = 400,
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            DataGridViewComboBoxColumn colName = new DataGridViewComboBoxColumn { HeaderText = "Имя свойства", Name = "PropertyName" };
            string[] propertyNames = { "Id", "Name", "FirstName", "LastName", "Age", "Email", "Phone", "Address", "Price", "Count", "IsActive", "CreatedDate", "Title", "Description", "Category" };
            colName.Items.AddRange(propertyNames);

            DataGridViewComboBoxColumn colType = new DataGridViewComboBoxColumn { HeaderText = "Тип свойства", Name = "PropertyType" };
            string[] types = { "string", "int", "double", "bool", "DateTime", "decimal", "long", "float", "Guid", "object" };
            colType.Items.AddRange(types);

            dgvProperties.Columns.Add(colName);
            dgvProperties.Columns.Add(colType);
            dgvProperties.Rows.Add("Id", "int");

            dgvProperties.EditingControlShowing += DgvProperties_EditingControlShowing;

            Button btnAddProperty = new Button
            {
                Text = "Добавить новое свойство",
                Width = 640,
                Height = 50,
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnAddProperty.Click += (s, e) => dgvProperties.Rows.Add("", "string");

            chkToString = new CheckBox { Text = "Добавить метод ToString()", Checked = true, Width = 640 };
            chkEquals = new CheckBox { Text = "Добавить Equals() и GetHashCode()", Checked = false, Width = 640 };

            pnlInput.Controls.AddRange(new Control[] { lblNamespace, txtNamespace, lblClassName, txtClassName, lblProperties, dgvProperties, btnAddProperty, chkToString, chkEquals });

            pnlInputScroll.Controls.Add(pnlInput);
            mainLayout.Controls.Add(pnlInputScroll, 0, 0);

            // === Правая панель: Предпросмотр ===
            Panel pnlPreview = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            Label lblPreview = new Label { Text = "Предпросмотр сгенерированного кода:", Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true };

            rtbPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.LimeGreen,
                ReadOnly = true,
                WordWrap = false
            };

            pnlPreview.Controls.Add(rtbPreview);
            pnlPreview.Controls.Add(lblPreview);
            mainLayout.Controls.Add(pnlPreview, 1, 0);

            // === Нижняя панель: Путь и кнопки ===
            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            Label lblOutputPath = new Label { Text = "Папка для сохранения .cs файла:", AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top };

            txtOutputPath = new TextBox { Width = 800, ReadOnly = true, Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right };

            Button btnBrowse = new Button { Text = "Обзор...", Width = 120, Anchor = AnchorStyles.Right | AnchorStyles.Top };
            btnBrowse.Click += BtnBrowse_Click;

            TableLayoutPanel bottomButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                ColumnCount = 2,
                Height = 80
            };
            bottomButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bottomButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button btnGenerate = new Button
            {
                Text = "СГЕНЕРИРОВАТЬ КОД КЛАССА!",
                Dock = DockStyle.Fill,
                BackColor = Color.LimeGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Margin = new Padding(10)
            };
            btnGenerate.Click += BtnGenerate_Click;

            Button btnShowCode = new Button
            {
                Text = "ВЫВЕСТИ КОД В ОТДЕЛЬНОМ ОКНЕ",
                Dock = DockStyle.Fill,
                BackColor = Color.Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Margin = new Padding(10)
            };
            btnShowCode.Click += BtnShowCode_Click;

            bottomButtons.Controls.Add(btnGenerate, 0, 0);
            bottomButtons.Controls.Add(btnShowCode, 1, 0);

            pnlBottom.Controls.Add(lblOutputPath);
            pnlBottom.Controls.Add(txtOutputPath);
            pnlBottom.Controls.Add(btnBrowse);
            pnlBottom.Controls.Add(bottomButtons);

            mainLayout.Controls.Add(pnlBottom, 0, 1);
            mainLayout.SetColumnSpan(pnlBottom, 2);

            this.Controls.Add(mainLayout);
        }

        /// <summary>
        /// Обработчик события EditingControlShowing для DataGridView.
        /// Добавляет подсказки для типов свойств при выборе в ComboBox.
        /// </summary>
        private void DgvProperties_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvProperties.CurrentCell.ColumnIndex == 1 && e.Control is ComboBox cb) // Колонка типа свойства
            {
                cb.SelectedIndexChanged -= TypeComboBox_SelectedIndexChanged;
                cb.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;
            }
        }

        /// <summary>
        /// Показывает подробную подсказку при выборе типа свойства.
        /// </summary>
        private void TypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox cb && cb.SelectedItem != null)
            {
                string selectedType = cb.SelectedItem.ToString();

                string description = selectedType switch
                {
                    "string" => "Тип для хранения текста (строк).\n" +
                                "Самый часто используемый тип.\n" +
                                "Подходит для имён, адресов, описаний, email.\n" +
                                "Пример: string Name = \"Иван\";\n" +
                                "Может быть пустым (\"\"), или null (если включить nullable).",

                    "int" => "Целое число (32-битное).\n" +
                             "Диапазон: от -2 147 483 648 до 2 147 483 647.\n" +
                             "Используется для возраста, количества, ID.\n" +
                             "Пример: int Age = 25;",

                    "double" => "Число с плавающей точкой (64-битное).\n" +
                                "Подходит для дробных чисел (например, 3.14).\n" +
                                "Используется для цен, измерений.\n" +
                                "Пример: double Price = 1999.99;",

                    "bool" => "Логический тип: true (да) или false (нет).\n" +
                              "Используется для флагов: активен/неактивен.\n" +
                              "Пример: bool IsActive = true;",

                    "DateTime" => "Тип для даты и времени.\n" +
                                  "Хранит дату и время с высокой точностью.\n" +
                                  "Пример: DateTime BirthDate = new DateTime(2000, 1, 1);",

                    "decimal" => "Точный тип для денежных значений.\n" +
                                 "Лучше double для финансов (нет погрешности).\n" +
                                 "Пример: decimal Salary = 50000.00m; (обязательно 'm' в конце)",

                    "long" => "Большое целое число (64-битное).\n" +
                              "Для очень больших чисел (ID в базах данных).\n" +
                              "Пример: long BigId = 9223372036854775807L;",

                    "float" => "Число с плавающей точкой (32-битное).\n" +
                               "Менее точное, чем double. Редко используется.",

                    "Guid" => "Глобальный уникальный идентификатор (UUID).\n" +
                              "Для уникальных ключей.\n" +
                              "Пример: Guid Id = Guid.NewGuid();",

                    "object" => "Базовый тип — может хранить любой объект.\n" +
                                "Редко используется напрямую.",

                    _ => "Выберите тип из списка — появится подробное описание!"
                };

                typeToolTip.Show(description, cb.Parent, cb.Location.X, cb.Location.Y - 100, 30000);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Обзор..." — выбор папки для сохранения.
        /// </summary>
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Выберите папку для сохранения файла .cs";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtOutputPath.Text = dialog.SelectedPath;
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки "СГЕНЕРИРОВАТЬ КОД КЛАССА!" — генерация + сохранение.
        /// </summary>
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            GenerateAndSaveCode(showMessage: true);
        }

        /// <summary>
        /// Обработчик кнопки "ВЫВЕСТИ КОД В ОТДЕЛЬНОМ ОКНЕ".
        /// </summary>
        private void BtnShowCode_Click(object sender, EventArgs e)
        {
            GenerateAndSaveCode(showMessage: false);
        }

        /// <summary>
        /// Универсальный метод генерации кода.
        /// showMessage = true — сохраняет файл и показывает сообщение.
        /// showMessage = false — показывает код в отдельном окне.
        /// </summary>
        private void GenerateAndSaveCode(bool showMessage)
        {
            try
            {
                ClassModel model = GetModelFromForm();

                string code = _generator.GenerateCode(model);

                rtbPreview.Text = code;

                if (showMessage)
                {
                    if (string.IsNullOrEmpty(txtOutputPath.Text))
                        throw new Exception("Выберите папку для сохранения!");

                    string filePath = Path.Combine(txtOutputPath.Text, model.ClassName + ".cs");
                    File.WriteAllText(filePath, code);

                    MessageBox.Show($"Код успешно сгенерирован и сохранён!\n\nФайл: {filePath}\n\nКод также в предпросмотре.",
                                    "Готово!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Form codeForm = new Form
                    {
                        Text = $"Код класса {model.ClassName}",
                        Size = new Size(1000, 700),
                        StartPosition = FormStartPosition.CenterParent
                    };

                    RichTextBox rtbCode = new RichTextBox
                    {
                        Dock = DockStyle.Fill,
                        Text = code,
                        Font = new Font("Consolas", 11),
                        ReadOnly = true,
                        BackColor = Color.FromArgb(30, 30, 30),
                        ForeColor = Color.LimeGreen
                    };

                    Button btnCopy = new Button
                    {
                        Text = "Скопировать в буфер",
                        Dock = DockStyle.Bottom,
                        Height = 50
                    };
                    btnCopy.Click += (s, ev) => Clipboard.SetText(code);

                    codeForm.Controls.Add(rtbCode);
                    codeForm.Controls.Add(btnCopy);
                    codeForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Собирает данные из формы в модель ClassModel с валидацией.
        /// </summary>
        private ClassModel GetModelFromForm()
        {
            if (string.IsNullOrWhiteSpace(txtNamespace.Text))
                throw new Exception("Введите пространство имён!");

            if (string.IsNullOrWhiteSpace(txtClassName.Text))
                throw new Exception("Введите имя класса!");

            if (!Regex.IsMatch(txtClassName.Text, @"^[A-Z][a-zA-Z0-9]*$"))
                throw new Exception("Имя класса должно начинаться с большой буквы и содержать только буквы и цифры!");

            var model = new ClassModel
            {
                Namespace = txtNamespace.Text.Trim(),
                ClassName = txtClassName.Text.Trim(),
                GenerateToString = chkToString.Checked,
                GenerateEquals = chkEquals.Checked
            };

            foreach (DataGridViewRow row in dgvProperties.Rows)
            {
                if (row.IsNewRow) continue;

                string name = row.Cells[0].Value?.ToString()?.Trim();
                string type = row.Cells[1].Value?.ToString()?.Trim() ?? "string";

                if (!string.IsNullOrEmpty(name))
                {
                    if (!Regex.IsMatch(name, @"^[A-Z][a-zA-Z0-9]*$"))
                        throw new Exception($"Имя свойства '{name}' некорректно! Используйте PascalCase (например, FirstName).");

                    model.Properties.Add(new ClassProperty
                    {
                        Name = name,
                        Type = type
                    });
                }
            }

            if (model.Properties.Count == 0)
                throw new Exception("Добавьте хотя бы одно свойство!");

            return model;
        }
    }
}
