using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VNS.HIS.UCs
{
	// Token: 0x0200000D RID: 13
	public class UCError : UserControl
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x000067CC File Offset: 0x000049CC
		public UCError()
		{
			this.InitializeComponent();
			this.lblError.Click += this.lblError_Click;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006850 File Offset: 0x00004A50
		public void ResetIdx()
		{
			this.idx = 0;
			this.iCount = 0;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006864 File Offset: 0x00004A64
		public void Reset()
		{
			this.idx = 0;
			this.IsWorking = false;
			this.iCount = 0;
			this.msg = "";
			if (this.t != null && this.t.IsAlive)
			{
				this.t.Abort();
			}
			Thread.Sleep(100);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000068C4 File Offset: 0x00004AC4
		public void AddMsg(string addMsg)
		{
			if (!this.msg.ToUpper().Contains(addMsg.ToUpper()))
			{
				this.msg = this.msg + "\n" + addMsg;
				ToolTip toolTip = new ToolTip();
				toolTip.SetToolTip(this.lblError, this.msg);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006920 File Offset: 0x00004B20
		public void Start(string msg)
		{
			try
			{
				base.Visible = true;
				this.IsWorking = true;
				Application.DoEvents();
				this.msg = msg;
				this.toolTip1.SetToolTip(this.lblError, "");
				this.toolTip1.SetToolTip(this.lblError, msg);
				this.t = new Thread(new ThreadStart(this.BlinkingNow));
				this.t.Start();
			}
			catch
			{
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000069B4 File Offset: 0x00004BB4
		private void BlinkingNow()
		{
			try
			{
				while (this.iCount < this._NumberofBrlink)
				{
					if (this.idx % 2 == 0)
					{
						this.SetBackColor(this.lblError, this._color1);
					}
					else
					{
						this.SetBackColor(this.lblError, this._color2);
					}
					this.idx++;
					this.iCount++;
					Thread.Sleep(this.EllapsedTime);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006A54 File Offset: 0x00004C54
		private void SetBackColor(Control ctr, Color color)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UCError._SetBackColor(this.SetBackColor), new object[]
					{
						ctr,
						color
					});
				}
				else
				{
					ctr.BackColor = color;
					Application.DoEvents();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006AC4 File Offset: 0x00004CC4
		private void lblError_Click(object sender, EventArgs e)
		{
			try
			{
				MessageBox.Show(this.msg, "warning");
				this.Reset();
				Application.DoEvents();
				base.Visible = false;
			}
			catch
			{
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006B20 File Offset: 0x00004D20
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006B14 File Offset: 0x00004D14
		public int EllapsedTime
		{
			get
			{
				return this._EllapsedTime;
			}
			set
			{
				this._EllapsedTime = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006B48 File Offset: 0x00004D48
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00006B38 File Offset: 0x00004D38
		public string ErrText
		{
			get
			{
				return this.lblError.Text;
			}
			set
			{
				this.lblError.Text = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006B70 File Offset: 0x00004D70
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006B65 File Offset: 0x00004D65
		public int NumberofBrlink
		{
			get
			{
				return this._NumberofBrlink;
			}
			set
			{
				this._NumberofBrlink = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006B94 File Offset: 0x00004D94
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006B88 File Offset: 0x00004D88
		public Color Color1
		{
			get
			{
				return this._color1;
			}
			set
			{
				this._color1 = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006BB8 File Offset: 0x00004DB8
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00006BAC File Offset: 0x00004DAC
		public Color Color2
		{
			get
			{
				return this._color2;
			}
			set
			{
				this._color2 = value;
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006BD0 File Offset: 0x00004DD0
		private void UCError_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006BD4 File Offset: 0x00004DD4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006C0C File Offset: 0x00004E0C
		private void InitializeComponent()
		{
			this.components = new Container();
			this.lblError = new Label();
			this.toolTip1 = new ToolTip(this.components);
			base.SuspendLayout();
			this.lblError.Dock = DockStyle.Fill;
			this.lblError.Location = new Point(0, 0);
			this.lblError.Name = "lblError";
			this.lblError.Size = new Size(82, 67);
			this.lblError.TabIndex = 0;
			this.lblError.Text = "Error";
			this.lblError.TextAlign = ContentAlignment.MiddleCenter;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Helps:";
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.lblError);
			base.Name = "UCError";
			base.Size = new Size(82, 67);
			base.Load += this.UCError_Load;
			base.ResumeLayout(false);
		}

		// Token: 0x04000060 RID: 96
		private Color _color1 = Color.Yellow;

		// Token: 0x04000061 RID: 97
		private Color _color2 = Color.Red;

		// Token: 0x04000062 RID: 98
		private int _EllapsedTime = 1000;

		// Token: 0x04000063 RID: 99
		private int _NumberofBrlink = 5;

		// Token: 0x04000064 RID: 100
		private string msg = "";

		// Token: 0x04000065 RID: 101
		public bool IsWorking = false;

		// Token: 0x04000066 RID: 102
		private Thread t;

		// Token: 0x04000067 RID: 103
		private int idx = 0;

		// Token: 0x04000068 RID: 104
		private int iCount = 0;

		// Token: 0x04000069 RID: 105
		private IContainer components = null;

		// Token: 0x0400006A RID: 106
		private Label lblError;

		// Token: 0x0400006B RID: 107
		private ToolTip toolTip1;

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate void _SetBackColor(Control ctr, Color color);
	}
}
