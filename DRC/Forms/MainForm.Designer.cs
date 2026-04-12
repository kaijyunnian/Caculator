using DRC.Controls;

namespace DRC.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        drcTimer = new System.Windows.Forms.Timer(components) { Interval = 300 };

        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem("&File");
        newMenuItem = new ToolStripMenuItem("&New Layout", null, NewMenuItem_Click, Keys.Control | Keys.N);
        exitMenuItem = new ToolStripMenuItem("E&xit", null, (s, e) => Close());
        fileMenu.DropDownItems.AddRange([newMenuItem, exitMenuItem]);
        menuStrip.Items.Add(fileMenu);

        toolStrip = new ToolStrip();
        drawButton = new ToolStripButton("✏ Draw") { Checked = true };
        selectButton = new ToolStripButton("⬚ Select");
        activeLayerCombo = new ToolStripComboBox { Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        fitButton = new ToolStripButton("⊞ Fit All");
        clearButton = new ToolStripButton("✕ Clear");
        toolStrip.Items.AddRange([drawButton, selectButton, new ToolStripSeparator(),
            new ToolStripLabel("Layer:"), activeLayerCombo, new ToolStripSeparator(), fitButton, clearButton]);
        drawButton.Click += DrawButton_Click;
        selectButton.Click += SelectButton_Click;
        activeLayerCombo.SelectedIndexChanged += ActiveLayerCombo_SelectedIndexChanged;
        fitButton.Click += (s, e) => layoutPanel.FitAll();
        clearButton.Click += ClearButton_Click;

        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel("Ready");
        statusStrip.Items.Add(statusLabel);

        tabControl = new TabControl { Dock = DockStyle.Fill };

        // Layers tab
        layersTab = new TabPage("Layers") { Padding = new Padding(4) };
        layerNameTextBox = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Enter layer name..." };
        layerNameTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { AddLayerButton_Click(s, e); e.SuppressKeyPress = true; } };
        var layerBtnPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 32 };
        addLayerButton = new Button { Text = "Add", Width = 60, Height = 26 };
        removeLayerButton = new Button { Text = "Remove", Width = 70, Height = 26 };
        layerBtnPanel.Controls.AddRange([addLayerButton, removeLayerButton]);
        layerListBox = new ListBox { Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 22 };
        layersTab.Controls.Add(layerListBox);
        layersTab.Controls.Add(layerBtnPanel);
        layersTab.Controls.Add(layerNameTextBox);
        addLayerButton.Click += AddLayerButton_Click;
        removeLayerButton.Click += RemoveLayerButton_Click;
        layerListBox.DrawItem += LayerListBox_DrawItem;

        // Rules tab
        rulesTab = new TabPage("Rules") { Padding = new Padding(4) };
        rulesTextBox = new TextBox
        {
            Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Both,
            Font = new Font("Consolas", 10f), WordWrap = false, AcceptsTab = true
        };
        runDrcButton = new Button
        {
            Text = "▶ Run DRC", Dock = DockStyle.Bottom, Height = 32,
            BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
        };
        rulesTab.Controls.Add(rulesTextBox);
        rulesTab.Controls.Add(runDrcButton);
        runDrcButton.Click += RunDrcButton_Click;
        rulesTextBox.TextChanged += RulesTextBox_TextChanged;

        tabControl.TabPages.AddRange([layersTab, rulesTab]);

        layoutPanel = new LayoutPanel { Dock = DockStyle.Fill };
        layoutPanel.LayoutChanged += LayoutPanel_LayoutChanged;
        layoutPanel.SelectionChanged += LayoutPanel_SelectionChanged;

        violationsGrid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(30, 30, 30), ForeColor = Color.White,
            GridColor = Color.FromArgb(60, 60, 60), RowHeadersVisible = false, BorderStyle = BorderStyle.None,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.White },
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(30, 30, 30), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(0, 122, 204) }
        };
        violationsGrid.Columns.AddRange([
            new DataGridViewTextBoxColumn { Name = "Rule", HeaderText = "Rule", FillWeight = 15 },
            new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "Location", HeaderText = "Location", FillWeight = 20 }
        ]);

        rightSplit = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 480 };
        rightSplit.Panel1.Controls.Add(layoutPanel);
        rightSplit.Panel2.Controls.Add(violationsGrid);

        mainSplit = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 260 };
        mainSplit.Panel1.Controls.Add(tabControl);
        mainSplit.Panel2.Controls.Add(rightSplit);

        SuspendLayout();
        Controls.Add(mainSplit);
        Controls.Add(toolStrip);
        Controls.Add(menuStrip);
        Controls.Add(statusStrip);
        MainMenuStrip = menuStrip;
        Text = "DRC - Design Rule Check";
        Size = new Size(1280, 800);
        StartPosition = FormStartPosition.CenterScreen;
        drcTimer.Tick += DrcTimer_Tick;
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu, newMenuItem, exitMenuItem;
    private ToolStrip toolStrip;
    private ToolStripButton drawButton, selectButton, fitButton, clearButton;
    private ToolStripComboBox activeLayerCombo;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private SplitContainer mainSplit, rightSplit;
    private TabControl tabControl;
    private TabPage layersTab, rulesTab;
    private ListBox layerListBox;
    private TextBox layerNameTextBox, rulesTextBox;
    private Button addLayerButton, removeLayerButton, runDrcButton;
    private LayoutPanel layoutPanel;
    private DataGridView violationsGrid;
    private System.Windows.Forms.Timer drcTimer;
}
