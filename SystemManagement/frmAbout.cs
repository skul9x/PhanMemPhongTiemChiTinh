using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000024 RID: 36
	public partial class frmAbout : Form
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x00037A58 File Offset: 0x00035E58
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmAbout.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmAbout.__ENCList.Count == frmAbout.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmAbout.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmAbout.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmAbout.__ENCList[num] = frmAbout.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmAbout.__ENCList.RemoveRange(num, frmAbout.__ENCList.Count - num);
						frmAbout.__ENCList.Capacity = frmAbout.__ENCList.Count;
					}
					frmAbout.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
				finally
				{
					bool flag3 = flag;
					if (flag3)
					{
						Monitor.Exit(_ENCList);
					}
				}
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00037B68 File Offset: 0x00035F68
		public frmAbout()
		{
			base.Load += this.frmAbout_Load;
			base.Click += this.frmAbout_Click;
			base.KeyDown += this.frmAbout_KeyDown;
			frmAbout.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00037C04 File Offset: 0x00036004
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00037C1C File Offset: 0x0003601C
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
				LinkLabelLinkClickedEventHandler value2 = new LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
				bool flag = this._LinkLabel1 != null;
				if (flag)
				{
					this._LinkLabel1.LinkClicked -= value2;
				}
				this._LinkLabel1 = value;
				flag = (this._LinkLabel1 != null);
				if (flag)
				{
					this._LinkLabel1.LinkClicked += value2;
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00037C7C File Offset: 0x0003607C
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00037C94 File Offset: 0x00036094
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
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox1 != null;
				if (flag)
				{
					this._PictureBox1.Click -= value2;
				}
				this._PictureBox1 = value;
				flag = (this._PictureBox1 != null);
				if (flag)
				{
					this._PictureBox1.Click += value2;
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00037CF4 File Offset: 0x000360F4
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00037D0C File Offset: 0x0003610C
		internal virtual Label lblAbout
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblAbout;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblAbout_Click);
				bool flag = this._lblAbout != null;
				if (flag)
				{
					this._lblAbout.Click -= value2;
				}
				this._lblAbout = value;
				flag = (this._lblAbout != null);
				if (flag)
				{
					this._lblAbout.Click += value2;
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00037D6C File Offset: 0x0003616C
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00037D84 File Offset: 0x00036184
		internal virtual Label Label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Label1_Click);
				bool flag = this._Label1 != null;
				if (flag)
				{
					this._Label1.Click -= value2;
				}
				this._Label1 = value;
				flag = (this._Label1 != null);
				if (flag)
				{
					this._Label1.Click += value2;
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00037DE4 File Offset: 0x000361E4
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00037DFC File Offset: 0x000361FC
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
				EventHandler value2 = new EventHandler(this.Label2_Click);
				bool flag = this._Label2 != null;
				if (flag)
				{
					this._Label2.Click -= value2;
				}
				this._Label2 = value;
				flag = (this._Label2 != null);
				if (flag)
				{
					this._Label2.Click += value2;
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00037E5C File Offset: 0x0003625C
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00037E74 File Offset: 0x00036274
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
				EventHandler value2 = new EventHandler(this.Label3_Click);
				bool flag = this._Label3 != null;
				if (flag)
				{
					this._Label3.Click -= value2;
				}
				this._Label3 = value;
				flag = (this._Label3 != null);
				if (flag)
				{
					this._Label3.Click += value2;
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00037ED4 File Offset: 0x000362D4
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00037EEC File Offset: 0x000362EC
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
				EventHandler value2 = new EventHandler(this.Label4_Click);
				bool flag = this._Label4 != null;
				if (flag)
				{
					this._Label4.Click -= value2;
				}
				this._Label4 = value;
				flag = (this._Label4 != null);
				if (flag)
				{
					this._Label4.Click += value2;
				}
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000385F4 File Offset: 0x000369F4
		private void frmAbout_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000385F8 File Offset: 0x000369F8
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00038604 File Offset: 0x00036A04
		private void Label1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00038610 File Offset: 0x00036A10
		private void Label2_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0003861C File Offset: 0x00036A1C
		private void Label3_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00038628 File Offset: 0x00036A28
		private void lblAbout_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00038634 File Offset: 0x00036A34
		private void frmAbout_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00038640 File Offset: 0x00036A40
		private void frmAbout_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00038664 File Offset: 0x00036A64
		private void Label4_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00038670 File Offset: 0x00036A70
		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
		}

		// Token: 0x04000274 RID: 628
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000276 RID: 630
		[AccessedThroughProperty("LinkLabel1")]
		private LinkLabel _LinkLabel1;

		// Token: 0x04000277 RID: 631
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000278 RID: 632
		[AccessedThroughProperty("lblAbout")]
		private Label _lblAbout;

		// Token: 0x04000279 RID: 633
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400027A RID: 634
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400027B RID: 635
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400027C RID: 636
		[AccessedThroughProperty("Label4")]
		private Label _Label4;
	}
}
