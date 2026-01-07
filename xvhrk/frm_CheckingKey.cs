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
	// Token: 0x02000009 RID: 9
	[DesignerGenerated]
	public partial class frm_CheckingKey : Form
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00016134 File Offset: 0x00014534
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_CheckingKey.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = frm_CheckingKey.__ENCList.Count == frm_CheckingKey.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_CheckingKey.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_CheckingKey.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									frm_CheckingKey.__ENCList[num] = frm_CheckingKey.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_CheckingKey.__ENCList.RemoveRange(num, frm_CheckingKey.__ENCList.Count - num);
						frm_CheckingKey.__ENCList.Capacity = frm_CheckingKey.__ENCList.Count;
					}
					frm_CheckingKey.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000166A0 File Offset: 0x00014AA0
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000166B8 File Offset: 0x00014AB8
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000166C4 File Offset: 0x00014AC4
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000166DC File Offset: 0x00014ADC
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000166E8 File Offset: 0x00014AE8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00016700 File Offset: 0x00014B00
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0001670C File Offset: 0x00014B0C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00016724 File Offset: 0x00014B24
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

		// Token: 0x06000044 RID: 68 RVA: 0x00016730 File Offset: 0x00014B30
		public frm_CheckingKey()
		{
			base.Load += this.frm_CheckingKey_Load;
			frm_CheckingKey.__ENCAddToList(this);
			this.AppType = "";
			this.InitializeComponent();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00016768 File Offset: 0x00014B68
		private void Startup()
		{
			this.EndInvoke(this._ar);
			Application.DoEvents();
			try
			{
				do
				{
					Application.DoEvents();
					string left = this.AppType.ToUpper();
					bool flag = Operators.CompareString(left, "DROC", false) == 0;
					if (flag)
					{
						this.ChangeText(this.Label4, "DROC");
					}
					else
					{
						flag = (Operators.CompareString(left, "DICOMVIEWER", false) == 0);
						if (flag)
						{
							this.ChangeText(this.Label4, "DICOMViewer");
						}
						else
						{
							flag = (Operators.CompareString(left, "RISLINK", false) == 0);
							if (flag)
							{
								this.ChangeText(this.Label4, "RISLink");
							}
							else
							{
								flag = (Operators.CompareString(left, "GOLFMAN", false) == 0);
								if (flag)
								{
									this.ChangeText(this.Label4, "GOLFMan");
								}
								else
								{
									flag = (Operators.CompareString(left, "HIS", false) == 0);
									if (flag)
									{
										this.ChangeText(this.Label4, "HISLink");
									}
									else
									{
										this.ChangeText(this.Label4, "LABLink");
									}
								}
							}
						}
					}
					this.ChangeText(this.Label2, "Hệ thống đang kiểm tra giấy phép sử dụng phần mềm " + this.AppType.ToUpper() + ". Xin vui lòng chờ đợi...");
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

		// Token: 0x06000046 RID: 70 RVA: 0x00016914 File Offset: 0x00014D14
		public void ChangeText(Label lbl, string sVal)
		{
			bool flag = !lbl.InvokeRequired;
			if (flag)
			{
				lbl.Text = sVal;
			}
			else
			{
				lbl.BeginInvoke(new frm_CheckingKey.ACT_ChangeText(this.ChangeText), new object[]
				{
					lbl,
					sVal
				});
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00016964 File Offset: 0x00014D64
		private void frm_CheckingKey_Load(object sender, EventArgs e)
		{
			Application.DoEvents();
			this._ar = this.BeginInvoke(new frm_CheckingKey.StartupCallback(this.Startup));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00016988 File Offset: 0x00014D88
		private void Timer1_Tick(object sender, EventArgs e)
		{
		}

		// Token: 0x04000018 RID: 24
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400001A RID: 26
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400001B RID: 27
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400001C RID: 28
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400001D RID: 29
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x0400001E RID: 30
		public string AppType;

		// Token: 0x0400001F RID: 31
		private IAsyncResult _ar;

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600004C RID: 76
		public delegate void ACT_ChangeText(Label lbl, string svalue);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate void StartupCallback();
	}
}
