namespace CarolKids
{
    public partial class HomeForm : System.Windows.Forms.Form
    {
        public HomeForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += HomeForm_KeyDown;
        }

        private void HomeForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.R: BtnRpg_Click(this, EventArgs.Empty); break;
                case Keys.D1: BtnCalc_Click(this, EventArgs.Empty); break;
                case Keys.D2: BtnFarm_Click(this, EventArgs.Empty); break;
                case Keys.D3: BtnBible_Click(this, EventArgs.Empty); break;
                case Keys.D4: BtnDrc_Click(this, EventArgs.Empty); break;
                case Keys.D5: BtnStock_Click(this, EventArgs.Empty); break;
                case Keys.D6: BtnSnake_Click(this, EventArgs.Empty); break;
                case Keys.D7: BtnParkour_Click(this, EventArgs.Empty); break;
                case Keys.D8: BtnFps_Click(this, EventArgs.Empty); break;
                case Keys.D9: BtnMaze_Click(this, EventArgs.Empty); break;
            }
        }

        private void BtnCalc_Click(object? sender, EventArgs e)
        {
            var form = new CarolKidsForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnFarm_Click(object? sender, EventArgs e)
        {
            var form = new FarmForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnBible_Click(object? sender, EventArgs e)
        {
            var form = new BibleStudyForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnDrc_Click(object? sender, EventArgs e)
        {
            var form = new DrcForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnStock_Click(object? sender, EventArgs e)
        {
            var form = new StockForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnSnake_Click(object? sender, EventArgs e)
        {
            var form = new SnakeForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnParkour_Click(object? sender, EventArgs e)
        {
            var form = new ParkourForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnFps_Click(object? sender, EventArgs e)
        {
            var form = new FpsForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnMaze_Click(object? sender, EventArgs e)
        {
            var form = new MazeForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }

        private void BtnRpg_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("RPGGame 模組目前無法使用。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDrift_Click(object? sender, EventArgs e)
        {
            var form = new DriftRacingForm();
            form.FormClosed += (_, _) => Show();
            Hide();
            form.Show();
        }
    }
}
