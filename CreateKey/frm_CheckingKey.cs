using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace VBITJSC
{
	// Token: 0x02000008 RID: 8
	[DesignerGenerated]
	public partial class frm_CheckingKey : Form
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000049F0 File Offset: 0x000039F0
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00004A04 File Offset: 0x00003A04
		private virtual Label label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label1 = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00004A10 File Offset: 0x00003A10
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00004A24 File Offset: 0x00003A24
		private virtual ProgressBar progressBar1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._progressBar1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._progressBar1 = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00004A30 File Offset: 0x00003A30
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00004A44 File Offset: 0x00003A44
		internal virtual Label Label2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label2 = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00004A50 File Offset: 0x00003A50
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00004A64 File Offset: 0x00003A64
		internal virtual PictureBox PictureBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._PictureBox1 = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00004A70 File Offset: 0x00003A70
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00004A84 File Offset: 0x00003A84
		internal virtual Label Label3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label3 = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00004A90 File Offset: 0x00003A90
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00004AA4 File Offset: 0x00003AA4
		internal virtual Label Label4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label4 = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00004AB0 File Offset: 0x00003AB0
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00004AC4 File Offset: 0x00003AC4
		internal virtual GroupBox GroupBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox1 = value;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004AD0 File Offset: 0x00003AD0
		public frm_CheckingKey()
		{
			base.Load += this.frm_CheckingKey_Load;
			this.AppType = "";
			this.InitializeComponent();
			this.progressBar1.Minimum = 0;
			this.progressBar1.Maximum = 500;
			this.progressBar1.Step = 50;
			this.progressBar1.Value = 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004B3C File Offset: 0x00003B3C
		private void Startup()
		{
			this.EndInvoke(this._ar);
			Application.DoEvents();
			checked
			{
				try
				{
					do
					{
						Application.DoEvents();
						ProgressBar progressBar = this.progressBar1;
						progressBar.Value += 50;
						string left = this.AppType.ToUpper();
						if (Operators.CompareString(left, "DICOMVIEWER", false) == 0)
						{
							this.Label4.Text = "DICOMViewer";
						}
						else if (Operators.CompareString(left, "RISLINK", false) == 0)
						{
							this.Label4.Text = "RISLink";
						}
						else if (Operators.CompareString(left, "GOLFMAN", false) == 0)
						{
							this.Label4.Text = "GOLFMan";
						}
						else if (Operators.CompareString(left, "HIS", false) == 0)
						{
							this.Label4.Text = "HIS";
						}
						else
						{
							this.Label4.Text = "LABLink";
						}
						this.Label2.Text = "Hệ thống đang xác thực khóa ứng dụng. Xin vui lòng chờ đợi..";
						Application.DoEvents();
					}
					while (!Utils.bHasFound);
					this.Close();
				}
				catch (Exception ex)
				{
				}
				finally
				{
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004C68 File Offset: 0x00003C68
		private void frm_CheckingKey_Load(object sender, EventArgs e)
		{
			Application.DoEvents();
			this._ar = this.BeginInvoke(new frm_CheckingKey.StartupCallback(this.Startup));
		}

		// Token: 0x0400001B RID: 27
		[AccessedThroughProperty("label1")]
		private Label _label1;

		// Token: 0x0400001C RID: 28
		[AccessedThroughProperty("progressBar1")]
		private ProgressBar _progressBar1;

		// Token: 0x0400001D RID: 29
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400001E RID: 30
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400001F RID: 31
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000020 RID: 32
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000021 RID: 33
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000022 RID: 34
		public string AppType;

		// Token: 0x04000023 RID: 35
		private IAsyncResult _ar;

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600004F RID: 79
		private delegate void StartupCallback();
	}
}
