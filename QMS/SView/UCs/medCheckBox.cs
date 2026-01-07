using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SView.UCs
{
	// Token: 0x0200000A RID: 10
	public class medCheckBox : UserControl
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000061 RID: 97 RVA: 0x000085D0 File Offset: 0x000067D0
		// (remove) Token: 0x06000062 RID: 98 RVA: 0x0000860C File Offset: 0x0000680C
		public event medCheckBox.Oncheck _Oncheck;

		// Token: 0x06000063 RID: 99 RVA: 0x00008648 File Offset: 0x00006848
		public medCheckBox()
		{
			this.InitializeComponent();
			base.Size = new Size(222, 28);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008684 File Offset: 0x00006884
		public void Check()
		{
			this.lblcheck.ImageIndex = 1;
			this.IsChecked = true;
			if (this.AllowOnCheck)
			{
				this._Oncheck();
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000086C0 File Offset: 0x000068C0
		public void UnCheck()
		{
			this.lblcheck.ImageIndex = 0;
			this.IsChecked = false;
			if (this.AllowOnCheck)
			{
				this._Oncheck();
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000086FC File Offset: 0x000068FC
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00008714 File Offset: 0x00006914
		public bool IsChecked
		{
			get
			{
				return this._IsChecked;
			}
			set
			{
				this._IsChecked = value;
				this.lblcheck.ImageIndex = (this._IsChecked ? 1 : 0);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00008738 File Offset: 0x00006938
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00008750 File Offset: 0x00006950
		public bool AllowOnCheck
		{
			get
			{
				return this._AllowOnCheck;
			}
			set
			{
				this._AllowOnCheck = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000875C File Offset: 0x0000695C
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00008779 File Offset: 0x00006979
		public string YourText
		{
			get
			{
				return this.lblText.Text;
			}
			set
			{
				this.lblText.Text = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000878C File Offset: 0x0000698C
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000087A9 File Offset: 0x000069A9
		public Font FontText
		{
			get
			{
				return this.lblText.Font;
			}
			set
			{
				this.lblText.Font = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000087BC File Offset: 0x000069BC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000087D9 File Offset: 0x000069D9
		public Color _FontColor
		{
			get
			{
				return this.lblText.ForeColor;
			}
			set
			{
				this.lblText.ForeColor = value;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000087EC File Offset: 0x000069EC
		private void SetStatus()
		{
			try
			{
				if (this.lblcheck.ImageIndex == 1)
				{
					this.lblcheck.ImageIndex = 0;
				}
				else
				{
					this.lblcheck.ImageIndex = 1;
				}
			}
			catch
			{
			}
			finally
			{
				this.IsChecked = (this.lblcheck.ImageIndex == 1);
				if (this.AllowOnCheck)
				{
					this._Oncheck();
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000888C File Offset: 0x00006A8C
		private void lblcheck_Click(object sender, EventArgs e)
		{
			this.SetStatus();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008896 File Offset: 0x00006A96
		private void lblText_Click(object sender, EventArgs e)
		{
			this.SetStatus();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000088A0 File Offset: 0x00006AA0
		private void medCheckBox_Load(object sender, EventArgs e)
		{
			this.lblcheck.Size = new Size(35, 35);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000088B8 File Offset: 0x00006AB8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000088F0 File Offset: 0x00006AF0
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager resources = new ComponentResourceManager(typeof(medCheckBox));
			this.imageList1 = new ImageList(this.components);
			this.lblText = new Label();
			this.lblcheck = new Label();
			base.SuspendLayout();
			this.imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "Checkbox Empty24_24.png");
			this.imageList1.Images.SetKeyName(1, "Checked_gray2424.png");
			this.lblText.Dock = DockStyle.Fill;
			this.lblText.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblText.Location = new Point(28, 0);
			this.lblText.Margin = new Padding(0);
			this.lblText.Name = "lblText";
			this.lblText.Size = new Size(194, 28);
			this.lblText.TabIndex = 2;
			this.lblText.Text = "Text here";
			this.lblText.TextAlign = ContentAlignment.MiddleLeft;
			this.lblText.Click += this.lblText_Click;
			this.lblcheck.Dock = DockStyle.Left;
			this.lblcheck.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblcheck.ImageAlign = ContentAlignment.MiddleLeft;
			this.lblcheck.ImageIndex = 0;
			this.lblcheck.ImageList = this.imageList1;
			this.lblcheck.Location = new Point(0, 0);
			this.lblcheck.Margin = new Padding(0);
			this.lblcheck.Name = "lblcheck";
			this.lblcheck.Size = new Size(28, 28);
			this.lblcheck.TabIndex = 1;
			this.lblcheck.TextAlign = ContentAlignment.MiddleLeft;
			this.lblcheck.Click += this.lblcheck_Click;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.lblText);
			base.Controls.Add(this.lblcheck);
			base.Margin = new Padding(0);
			base.Name = "medCheckBox";
			base.Size = new Size(222, 28);
			base.Load += this.medCheckBox_Load;
			base.ResumeLayout(false);
		}

		// Token: 0x04000049 RID: 73
		public bool _IsChecked = false;

		// Token: 0x0400004A RID: 74
		public bool _AllowOnCheck = false;

		// Token: 0x0400004B RID: 75
		private IContainer components = null;

		// Token: 0x0400004C RID: 76
		private Label lblcheck;

		// Token: 0x0400004D RID: 77
		private ImageList imageList1;

		// Token: 0x0400004E RID: 78
		private Label lblText;

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000077 RID: 119
		public delegate void Oncheck();
	}
}
