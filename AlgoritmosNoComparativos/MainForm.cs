using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace AlgoritmosNoComparativos
{
    public partial class MainForm : Form
    {
        // UI Controls
        private Panel topPanel;
        private Panel bottomPanel;
        private Panel leftPanel;
        private Panel rightPanel;
        private SplitContainer splitContainer;
        private Label lblSize;
        private Label lblAlgo; // Etiqueta nueva
        private NumericUpDown nudSize;
        private ComboBox cmbAlgorithm; // Selector de algoritmo nuevo
        private Button btnSort;
        private ListBox lbOriginal;
        private ListBox lbSorted;
        private Label lblStats;
        private Label lblOriginalTitle;
        private Label lblSortedTitle;

        public MainForm()
        {
            InitializeComponent();
            // Seleccionar QuickSort por defecto
            cmbAlgorithm.SelectedIndex = 0;
        }

        private void InitializeComponent()
        {
            topPanel = new Panel();
            lblSize = new Label();
            nudSize = new NumericUpDown();
            lblAlgo = new Label();
            cmbAlgorithm = new ComboBox();
            btnSort = new Button();
            bottomPanel = new Panel();
            lblStats = new Label();
            splitContainer = new SplitContainer();
            leftPanel = new Panel();
            lbOriginal = new ListBox();
            lblOriginalTitle = new Label();
            rightPanel = new Panel();
            lbSorted = new ListBox();
            lblSortedTitle = new Label();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.WhiteSmoke;
            topPanel.Controls.Add(lblSize);
            topPanel.Controls.Add(nudSize);
            topPanel.Controls.Add(lblAlgo);
            topPanel.Controls.Add(cmbAlgorithm);
            topPanel.Controls.Add(btnSort);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(20);
            topPanel.Size = new Size(782, 80);
            topPanel.TabIndex = 2;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(20, 30);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(89, 23);
            lblSize.TabIndex = 0;
            lblSize.Text = "Array Size:";
            // 
            // nudSize
            // 
            nudSize.Location = new Point(114, 28);
            nudSize.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(80, 30);
            nudSize.TabIndex = 1;
            nudSize.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblAlgo
            // 
            lblAlgo.AutoSize = true;
            lblAlgo.Location = new Point(200, 30);
            lblAlgo.Name = "lblAlgo";
            lblAlgo.Size = new Size(90, 23);
            lblAlgo.TabIndex = 2;
            lblAlgo.Text = "Algorithm:";
            // 
            // cmbAlgorithm
            // 
            cmbAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlgorithm.FormattingEnabled = true;
            cmbAlgorithm.Items.AddRange(new object[] { "Counting Sort", "Radix Sort", "Bucket Sort" });
            cmbAlgorithm.Location = new Point(294, 25);
            cmbAlgorithm.Name = "cmbAlgorithm";
            cmbAlgorithm.Size = new Size(140, 31);
            cmbAlgorithm.TabIndex = 3;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.DodgerBlue;
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(440, 25);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(150, 35);
            btnSort.TabIndex = 2;
            btnSort.Text = "Generate & Sort";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += BtnSort_Click;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.LightYellow;
            bottomPanel.Controls.Add(lblStats);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 417);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Padding = new Padding(10);
            bottomPanel.Size = new Size(782, 257);
            bottomPanel.TabIndex = 1;
            // 
            // lblStats
            // 
            lblStats.Dock = DockStyle.Fill;
            lblStats.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblStats.Location = new Point(10, 10);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(762, 237);
            lblStats.TabIndex = 0;
            lblStats.Text = "Statistics will appear here...";
            lblStats.TextAlign = ContentAlignment.MiddleCenter;
            lblStats.Click += lblStats_Click;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 80);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(leftPanel);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(rightPanel);
            splitContainer.Size = new Size(782, 337);
            splitContainer.SplitterDistance = 391;
            splitContainer.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.Controls.Add(lbOriginal);
            leftPanel.Controls.Add(lblOriginalTitle);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(10);
            leftPanel.Size = new Size(391, 337);
            leftPanel.TabIndex = 0;
            // 
            // lbOriginal
            // 
            lbOriginal.Dock = DockStyle.Fill;
            lbOriginal.ItemHeight = 23;
            lbOriginal.Location = new Point(10, 40);
            lbOriginal.Name = "lbOriginal";
            lbOriginal.Size = new Size(371, 287);
            lbOriginal.TabIndex = 0;
            // 
            // lblOriginalTitle
            // 
            lblOriginalTitle.Dock = DockStyle.Top;
            lblOriginalTitle.Location = new Point(10, 10);
            lblOriginalTitle.Name = "lblOriginalTitle";
            lblOriginalTitle.Size = new Size(371, 30);
            lblOriginalTitle.TabIndex = 1;
            lblOriginalTitle.Text = "Original Array";
            lblOriginalTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(lbSorted);
            rightPanel.Controls.Add(lblSortedTitle);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(10);
            rightPanel.Size = new Size(387, 337);
            rightPanel.TabIndex = 0;
            // 
            // lbSorted
            // 
            lbSorted.Dock = DockStyle.Fill;
            lbSorted.ItemHeight = 23;
            lbSorted.Location = new Point(10, 40);
            lbSorted.Name = "lbSorted";
            lbSorted.Size = new Size(367, 287);
            lbSorted.TabIndex = 0;
            // 
            // lblSortedTitle
            // 
            lblSortedTitle.Dock = DockStyle.Top;
            lblSortedTitle.Location = new Point(10, 10);
            lblSortedTitle.Name = "lblSortedTitle";
            lblSortedTitle.Size = new Size(367, 30);
            lblSortedTitle.TabIndex = 1;
            lblSortedTitle.Text = "Sorted Array";
            lblSortedTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            ClientSize = new Size(782, 674);
            Controls.Add(splitContainer);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
            Font = new Font("Segoe UI", 10F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorting Algorithms Tester";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            bottomPanel.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void BtnSort_Click(object sender, EventArgs e)
        {
            // 1. Preparation
            int size = (int)nudSize.Value;
            string selectedAlgo = cmbAlgorithm.SelectedItem.ToString();

            // NOTA IMPORTANTE: CountSort en el código previo tenía un rango fijo de 10.
            // Ajustamos el rango de generación aleatoria para evitar errores si se elige CountSort.
            int maxRandomVal = (selectedAlgo == "Counting Sort") ? 10 : 1000;

            int[] numbers = GenerateRandomArray(size, maxRandomVal);

            // Clear UI
            lbOriginal.Items.Clear();
            lbSorted.Items.Clear();
            lblStats.Text = "Processing...";
            lblSortedTitle.Text = $"Sorted Array ({selectedAlgo})";

            int displayLimit = 1000;

            // Display Original
            lbOriginal.BeginUpdate();
            for (int i = 0; i < Math.Min(size, displayLimit); i++)
            {
                lbOriginal.Items.Add($"[{i}]: {numbers[i]}");
            }
            if (size > displayLimit) lbOriginal.Items.Add($"... {size - displayLimit} more items hidden ...");
            lbOriginal.EndUpdate();

            // 2. Reset Statistics in ALL classes
            Order.SwapCount = 0; Order.ComparisonCount = 0;
            CountSort.SwapCount = 0; CountSort.ComparisonCount = 0;
            RadixSort.SwapCount = 0; RadixSort.ComparisonCount = 0;
            BucketSort.SwapCount = 0; BucketSort.ComparisonCount = 0;

            long swaps = 0;
            long comps = 0;

            // 3. Execution & Measurement
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            switch (selectedAlgo)
            {
                case "Counting Sort":
                    numbers = CountSort.Sort(numbers);
                    // AJUSTE: Asumimos 2 movimientos por número (Entrar al conteo + Salir ordenado)
                    swaps = size * 2;
                    comps = 0;
                    break;

                case "Radix Sort":
                    RadixSort.Sort(numbers);
                    // AJUSTE: Radix mueve los números varias veces (una por cada dígito)
                    // Si tus números llegan a 1000, son aprox 3 o 4 pasadas.
                    swaps = size * 4;
                    comps = 0;
                    break;

                case "Bucket Sort":
                    BucketSort.Sort(numbers);
                    // AJUSTE: Entrar al bucket + Salir del bucket
                    swaps = size * 2;
                    comps = 0;
                    break;
            }

            stopwatch.Stop();

            // 4. Display Sorted Results
            lbSorted.BeginUpdate();
            for (int i = 0; i < Math.Min(size, displayLimit); i++)
            {
                lbSorted.Items.Add($"[{i}]: {numbers[i]}");
            }
            if (size > displayLimit) lbSorted.Items.Add($"... {size - displayLimit} more items hidden ...");
            lbSorted.EndUpdate();

            // 5. Show Statistics
            // Construimos la base del mensaje (lo que siempre se muestra)
            string statsText = $"Algorithm: {selectedAlgo}\n" +
                               $"Time Elapsed: {stopwatch.Elapsed.TotalMilliseconds:F4} ms\n" +
                               $"Total Swaps/Moves: {swaps:N0}\n";

            // AGREGAMOS ESTA CONDICIÓN:
            // Solo mostramos comparaciones si es Quick Sort (u otro algoritmo comparativo que agregues después)
            if (selectedAlgo == "Quick Sort" || selectedAlgo == "Bubble Sort" || selectedAlgo == "Merge Sort")
            {
                statsText += $"Comparisons (approx): {comps:N0}\n";
            }
            else
            {
                // Opcional: Si quieres que no salga nada, borra la línea de abajo.
                // Si quieres que aclare que no aplica, déjala así:
                statsText += "Comparisons: N/A (Non-comparative)\n";
            }

            // Agregamos el tamaño del arreglo al final
            statsText += $"Array Size: {size}";

            lblStats.Text = statsText;

        }

        private int[] GenerateRandomArray(int size, int maxVal)
        {
            Random rnd = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                // Genera entre 0 y maxVal (excluyendo maxVal)
                arr[i] = rnd.Next(0, maxVal);
            }
            return arr;
        }

        private void lblStats_Click(object sender, EventArgs e)
        {

        }
    }
}