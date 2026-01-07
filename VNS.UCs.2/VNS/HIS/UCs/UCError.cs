using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VNS.HIS.UCs
{
	// Token: 0x02000028 RID: 40
	public class UCError : UserControl
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x00012574 File Offset: 0x00010774
		public UCError()
		{
			this.InitializeComponent();
			this.lblError.Click += this.lblError_Click;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000125F8 File Offset: 0x000107F8
		public void ResetIdx()
		{
			this.idx = 0;
			this.iCount = 0;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0001260C File Offset: 0x0001080C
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

		// Token: 0x060002CA RID: 714 RVA: 0x0001266C File Offset: 0x0001086C
		public void AddMsg(string addMsg)
		{
			if (!this.msg.ToUpper().Contains(addMsg.ToUpper()))
			{
				this.msg = this.msg + "\n" + addMsg;
				ToolTip toolTip = new ToolTip();
				toolTip.SetToolTip(this.lblError, this.msg);
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000126C8 File Offset: 0x000108C8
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

		// Token: 0x060002CC RID: 716 RVA: 0x0001275C File Offset: 0x0001095C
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

		// Token: 0x060002CD RID: 717 RVA: 0x000127FC File Offset: 0x000109FC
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

		// Token: 0x060002CE RID: 718 RVA: 0x0001286C File Offset: 0x00010A6C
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

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x000128C8 File Offset: 0x00010AC8
		// (set) Token: 0x060002CF RID: 719 RVA: 0x000128BC File Offset: 0x00010ABC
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x000128F0 File Offset: 0x00010AF0
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x000128E0 File Offset: 0x00010AE0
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00012918 File Offset: 0x00010B18
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0001290D File Offset: 0x00010B0D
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0001293C File Offset: 0x00010B3C
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x00012930 File Offset: 0x00010B30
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00012960 File Offset: 0x00010B60
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x00012954 File Offset: 0x00010B54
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

		// Token: 0x060002D9 RID: 729 RVA: 0x00012978 File Offset: 0x00010B78
		private void UCError_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001297C File Offset: 0x00010B7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000129B4 File Offset: 0x00010BB4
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

		// Token: 0x04000126 RID: 294
		private Color _color1 = Color.Yellow;

		// Token: 0x04000127 RID: 295
		private Color _color2 = Color.Red;

		// Token: 0x04000128 RID: 296
		private int _EllapsedTime = 1000;

		// Token: 0x04000129 RID: 297
		private int _NumberofBrlink = 5;

		// Token: 0x0400012A RID: 298
		private string msg = "";

		// Token: 0x0400012B RID: 299
		public bool IsWorking = false;

		// Token: 0x0400012C RID: 300
		private Thread t;

		// Token: 0x0400012D RID: 301
		private int idx = 0;

		// Token: 0x0400012E RID: 302
		private int iCount = 0;

		// Token: 0x0400012F RID: 303
		private IContainer components = null;

		// Token: 0x04000130 RID: 304
		private Label lblError;

		// Token: 0x04000131 RID: 305
		private ToolTip toolTip1;

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060002DD RID: 733
		private delegate void _SetBackColor(Control ctr, Color color);
	}
}
