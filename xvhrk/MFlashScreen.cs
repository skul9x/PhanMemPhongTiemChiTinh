using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace xvhrk
{
	// Token: 0x0200000D RID: 13
	[DesignerGenerated]
	public partial class MFlashScreen : Form
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0001AD50 File Offset: 0x00019150
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = MFlashScreen.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = MFlashScreen.__ENCList.Count == MFlashScreen.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = MFlashScreen.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = MFlashScreen.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									MFlashScreen.__ENCList[num] = MFlashScreen.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						MFlashScreen.__ENCList.RemoveRange(num, MFlashScreen.__ENCList.Count - num);
						MFlashScreen.__ENCList.Capacity = MFlashScreen.__ENCList.Count;
					}
					MFlashScreen.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0001B420 File Offset: 0x00019820
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0001B438 File Offset: 0x00019838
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BA RID: 186 RVA: 0x0001B444 File Offset: 0x00019844
		// (set) Token: 0x060000BB RID: 187 RVA: 0x0001B45C File Offset: 0x0001985C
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0001B468 File Offset: 0x00019868
		// (set) Token: 0x060000BD RID: 189 RVA: 0x0001B480 File Offset: 0x00019880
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0001B48C File Offset: 0x0001988C
		// (set) Token: 0x060000BF RID: 191 RVA: 0x0001B4A4 File Offset: 0x000198A4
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0001B4B0 File Offset: 0x000198B0
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0001B4C8 File Offset: 0x000198C8
		internal virtual LinkLabel LinkLabel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._LinkLabel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._LinkLabel1 = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0001B4D4 File Offset: 0x000198D4
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0001B4EC File Offset: 0x000198EC
		internal virtual Label lblProperty
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblProperty;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblProperty = value;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0001B4F8 File Offset: 0x000198F8
		public MFlashScreen()
		{
			base.Load += this.MFlashScreen_Load;
			MFlashScreen.__ENCAddToList(this);
			this.AppType = "";
			this.InitializeComponent();
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0001B530 File Offset: 0x00019930
		public string NewPwd4Hrk
		{
			get
			{
				return this.lblProperty.Tag.ToString();
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0001B554 File Offset: 0x00019954
		private void Startup()
		{
			this.EndInvoke(this._ar);
			Application.DoEvents();
			try
			{
				do
				{
					Application.DoEvents();
					string text = "";
					string left = this.AppType.ToUpper();
					bool flag = Operators.CompareString(left, "DICOMVIEWER", false) == 0;
					if (flag)
					{
						this.ChangeText(this.Label4, "DICOMVIEWER");
						text = "DICOMVIEWER";
					}
					else
					{
						flag = (Operators.CompareString(left, "XVIEW", false) == 0);
						if (flag)
						{
							text = "XVIEW";
							this.ChangeText(this.Label4, "XVIEW");
						}
						else
						{
							flag = (Operators.CompareString(left, "EFILM", false) == 0);
							if (flag)
							{
								text = "EFILM";
								this.ChangeText(this.Label4, "EFILM");
							}
							else
							{
								this.ChangeText(this.Label4, "UNKNOWN");
							}
						}
					}
					this.ChangeText(this.Label2, "We are checking your license of " + text.ToUpper() + ". Please wait for a few seconds...");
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

		// Token: 0x060000C7 RID: 199 RVA: 0x0001B6B8 File Offset: 0x00019AB8
		public void ChangeText(Label lbl, string sVal)
		{
			bool flag = !lbl.InvokeRequired;
			if (flag)
			{
				lbl.Text = sVal;
			}
			else
			{
				lbl.BeginInvoke(new MFlashScreen.ACT_ChangeText(this.ChangeText), new object[]
				{
					lbl,
					sVal
				});
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0001B708 File Offset: 0x00019B08
		private void MFlashScreen_Load(object sender, EventArgs e)
		{
			Application.DoEvents();
			this._ar = this.BeginInvoke(new MFlashScreen.StartupCallback(this.Startup));
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0001B72C File Offset: 0x00019B2C
		private void Timer1_Tick(object sender, EventArgs e)
		{
		}

		// Token: 0x0400004F RID: 79
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000051 RID: 81
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000052 RID: 82
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000053 RID: 83
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000054 RID: 84
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000055 RID: 85
		[AccessedThroughProperty("LinkLabel1")]
		private LinkLabel _LinkLabel1;

		// Token: 0x04000056 RID: 86
		[AccessedThroughProperty("lblProperty")]
		private Label _lblProperty;

		// Token: 0x04000057 RID: 87
		public string AppType;

		// Token: 0x04000058 RID: 88
		private IAsyncResult _ar;

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x060000CD RID: 205
		public delegate void ACT_ChangeText(Label lbl, string svalue);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x060000D1 RID: 209
		private delegate void StartupCallback();
	}
}
