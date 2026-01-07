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
	// Token: 0x0200002A RID: 42
	public partial class frmSplash : Form
	{
		// Token: 0x0600094E RID: 2382 RVA: 0x00069A20 File Offset: 0x00067E20
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmSplash.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmSplash.__ENCList.Count == frmSplash.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmSplash.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmSplash.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmSplash.__ENCList[num] = frmSplash.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmSplash.__ENCList.RemoveRange(num, frmSplash.__ENCList.Count - num);
						frmSplash.__ENCList.Capacity = frmSplash.__ENCList.Count;
					}
					frmSplash.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600094F RID: 2383 RVA: 0x00069B30 File Offset: 0x00067F30
		public frmSplash()
		{
			base.Load += this.frmSplash_Load;
			base.KeyPress += this.frmSplash_KeyPress;
			frmSplash.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00069BB8 File Offset: 0x00067FB8
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x00069BD0 File Offset: 0x00067FD0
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00069C30 File Offset: 0x00068030
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x00069C48 File Offset: 0x00068048
		internal virtual Label lblIntro
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblIntro;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblIntro_Click);
				bool flag = this._lblIntro != null;
				if (flag)
				{
					this._lblIntro.Click -= value2;
				}
				this._lblIntro = value;
				flag = (this._lblIntro != null);
				if (flag)
				{
					this._lblIntro.Click += value2;
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00069CA8 File Offset: 0x000680A8
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x00069CC0 File Offset: 0x000680C0
		internal virtual System.Windows.Forms.Timer Timer1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Timer1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Timer1 = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00069CCC File Offset: 0x000680CC
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00069CE4 File Offset: 0x000680E4
		internal virtual Label lblLoad
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblLoad;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblLoad_Click);
				bool flag = this._lblLoad != null;
				if (flag)
				{
					this._lblLoad.Click -= value2;
				}
				this._lblLoad = value;
				flag = (this._lblLoad != null);
				if (flag)
				{
					this._lblLoad.Click += value2;
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00069D44 File Offset: 0x00068144
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x00069D5C File Offset: 0x0006815C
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00069D68 File Offset: 0x00068168
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x00069D80 File Offset: 0x00068180
		internal virtual GroupBox GroupBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox2 = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00069D8C File Offset: 0x0006818C
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x00069DA4 File Offset: 0x000681A4
		internal virtual GroupBox GroupBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox3 = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00069DB0 File Offset: 0x000681B0
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x00069DC8 File Offset: 0x000681C8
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00069E28 File Offset: 0x00068228
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x00069E40 File Offset: 0x00068240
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

		// Token: 0x06000964 RID: 2404 RVA: 0x0006A4B0 File Offset: 0x000688B0
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			try
			{
				this.thre.Suspend();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0006A4F0 File Offset: 0x000688F0
		private void frmSplash_Load(object sender, EventArgs e)
		{
			this.thre = new Thread(new ThreadStart(this.Flash));
			this.thre.Start();
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0006A518 File Offset: 0x00068918
		private void Flash()
		{
			int i = 0;
			checked
			{
				int num;
				int num2;
				do
				{
					Label lblLoad = this.lblLoad;
					lblLoad.Text += ".";
					Thread.Sleep(100);
					i++;
					num = i;
					num2 = 50;
				}
				while (num <= num2);
				this.Close();
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0006A564 File Offset: 0x00068964
		private void frmSplash_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0006A570 File Offset: 0x00068970
		private void Label2_Click(object sender, EventArgs e)
		{
			try
			{
				this.thre.Suspend();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0006A5B0 File Offset: 0x000689B0
		private void lblIntro_Click(object sender, EventArgs e)
		{
			try
			{
				this.thre.Resume();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0006A5F0 File Offset: 0x000689F0
		private void lblLoad_Click(object sender, EventArgs e)
		{
			try
			{
				this.thre.Resume();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0006A630 File Offset: 0x00068A30
		private void Label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000414 RID: 1044
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000415 RID: 1045
		public Thread thre;

		// Token: 0x04000417 RID: 1047
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000418 RID: 1048
		[AccessedThroughProperty("lblIntro")]
		private Label _lblIntro;

		// Token: 0x04000419 RID: 1049
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer _Timer1;

		// Token: 0x0400041A RID: 1050
		[AccessedThroughProperty("lblLoad")]
		private Label _lblLoad;

		// Token: 0x0400041B RID: 1051
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x0400041C RID: 1052
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x0400041D RID: 1053
		[AccessedThroughProperty("GroupBox3")]
		private GroupBox _GroupBox3;

		// Token: 0x0400041E RID: 1054
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400041F RID: 1055
		[AccessedThroughProperty("Label2")]
		private Label _Label2;
	}
}
