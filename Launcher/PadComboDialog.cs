using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FairyTaleRecompLauncher
{
    // Finestra per catturare una combinazione di due tasti del controller (XInput).
    public class PadComboDialog : Form
    {
        public string CapturedCombo = "";
        public bool DisableRequested = false;

        private Label lblHint;
        private Timer timer;
        private int firstIndex = -1;
        private ushort prevButtons = 0;
        private bool noPad = false;

        private static readonly string[] Names = { "A", "B", "X", "Y", "LB", "RB", "L3", "R3", "Start", "Back", "DUp", "DDown", "DLeft", "DRight" };
        private static readonly ushort[] Bits = { 0x1000, 0x2000, 0x4000, 0x8000, 0x0100, 0x0200, 0x0040, 0x0080, 0x0010, 0x0020, 0x0001, 0x0002, 0x0004, 0x0008 };

        [StructLayout(LayoutKind.Sequential)]
        private struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        private static extern uint XInputGetState14(uint index, out XINPUT_STATE state);

        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")]
        private static extern uint XInputGetState9(uint index, out XINPUT_STATE state);

        public PadComboDialog()
        {
            Text = Loc.T("Combinazione controller");
            ClientSize = new Size(420, 190);
            BackColor = Color.FromArgb(0x1a, 0x1a, 0x1a);
            ForeColor = Color.FromArgb(230, 230, 220);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;
            Font = new Font("Segoe UI", 9.5f);

            Label lblTitle = new Label();
            lblTitle.Text = Loc.T("Premi due tasti del controller...");
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(380, 24);
            lblTitle.Font = new Font("Segoe UI", 11f);
            Controls.Add(lblTitle);

            lblHint = new Label();
            lblHint.Text = "";
            lblHint.Location = new Point(20, 54);
            lblHint.Size = new Size(380, 24);
            lblHint.ForeColor = Color.FromArgb(180, 180, 170);
            Controls.Add(lblHint);

            Button btnDisable = new Button();
            btnDisable.Text = Loc.T("Disattiva");
            btnDisable.Location = new Point(20, 130);
            btnDisable.Size = new Size(120, 36);
            btnDisable.FlatStyle = FlatStyle.Flat;
            btnDisable.FlatAppearance.BorderSize = 0;
            btnDisable.BackColor = Color.FromArgb(0x5a, 0x5a, 0x5a);
            btnDisable.ForeColor = Color.White;
            btnDisable.Click += delegate { DisableRequested = true; CapturedCombo = ""; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnDisable);

            Button btnCancel = new Button();
            btnCancel.Text = Loc.T("Annulla");
            btnCancel.Location = new Point(280, 130);
            btnCancel.Size = new Size(120, 36);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(0x5a, 0x5a, 0x5a);
            btnCancel.ForeColor = Color.White;
            btnCancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);

            timer = new Timer();
            timer.Interval = 50;
            timer.Tick += OnTick;
            timer.Start();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            base.OnKeyDown(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            timer.Dispose();
            base.OnFormClosed(e);
        }

        private bool TryGetButtons(out ushort buttons)
        {
            buttons = 0;
            for (uint i = 0; i < 4; i++)
            {
                try
                {
                    XINPUT_STATE s;
                    if (XInputGetState14(i, out s) == 0) { buttons = s.wButtons; return true; }
                }
                catch
                {
                    try
                    {
                        XINPUT_STATE s;
                        if (XInputGetState9(i, out s) == 0) { buttons = s.wButtons; return true; }
                    }
                    catch { return false; }
                }
            }
            return false;
        }

        private void OnTick(object sender, EventArgs e)
        {
            ushort buttons;
            if (!TryGetButtons(out buttons))
            {
                if (!noPad)
                {
                    noPad = true;
                    lblHint.Text = Loc.T("Nessun controller XInput trovato.");
                }
                return;
            }
            noPad = false;
            ushort pressed = (ushort)(buttons & ~prevButtons);
            prevButtons = buttons;
            if (pressed == 0) return;
            for (int i = 0; i < Bits.Length; i++)
            {
                if ((pressed & Bits[i]) == 0) continue;
                if (firstIndex < 0)
                {
                    firstIndex = i;
                    lblHint.Text = Loc.T("Primo tasto: ") + Names[i];
                }
                else if (i != firstIndex)
                {
                    CapturedCombo = Names[firstIndex] + "+" + Names[i];
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }
        }
    }
}
