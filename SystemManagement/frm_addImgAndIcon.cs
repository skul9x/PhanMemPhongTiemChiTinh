using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000015 RID: 21
	public partial class frm_addImgAndIcon : Form
	{
		// Token: 0x0600010E RID: 270 RVA: 0x0000C9A0 File Offset: 0x0000ADA0
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_addImgAndIcon.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_addImgAndIcon.__ENCList.Count == frm_addImgAndIcon.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_addImgAndIcon.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_addImgAndIcon.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_addImgAndIcon.__ENCList[num] = frm_addImgAndIcon.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_addImgAndIcon.__ENCList.RemoveRange(num, frm_addImgAndIcon.__ENCList.Count - num);
						frm_addImgAndIcon.__ENCList.Capacity = frm_addImgAndIcon.__ENCList.Count;
					}
					frm_addImgAndIcon.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600010F RID: 271 RVA: 0x0000CAB0 File Offset: 0x0000AEB0
		public frm_addImgAndIcon()
		{
			base.KeyDown += this.frm_addImgAndIcon_KeyDown;
			frm_addImgAndIcon.__ENCAddToList(this);
			this.mv_htb = new Hashtable();
			this.mv_bCancel = true;
			this.InitializeComponent();
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000CB2C File Offset: 0x0000AF2C
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000CB44 File Offset: 0x0000AF44
		internal virtual Button cmdRemove
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemove;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemove_Click);
				bool flag = this._cmdRemove != null;
				if (flag)
				{
					this._cmdRemove.Click -= value2;
				}
				this._cmdRemove = value;
				flag = (this._cmdRemove != null);
				if (flag)
				{
					this._cmdRemove.Click += value2;
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000CBA4 File Offset: 0x0000AFA4
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000CBBC File Offset: 0x0000AFBC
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000CBC8 File Offset: 0x0000AFC8
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000CBE0 File Offset: 0x0000AFE0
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000CBEC File Offset: 0x0000AFEC
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000CC04 File Offset: 0x0000B004
		internal virtual Button cmdClose
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdClose;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdClose_Click);
				bool flag = this._cmdClose != null;
				if (flag)
				{
					this._cmdClose.Click -= value2;
				}
				this._cmdClose = value;
				flag = (this._cmdClose != null);
				if (flag)
				{
					this._cmdClose.Click += value2;
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000CC64 File Offset: 0x0000B064
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000CC7C File Offset: 0x0000B07C
		internal virtual Button cmdOK
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdOK;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdOK_Click);
				bool flag = this._cmdOK != null;
				if (flag)
				{
					this._cmdOK.Click -= value2;
				}
				this._cmdOK = value;
				flag = (this._cmdOK != null);
				if (flag)
				{
					this._cmdOK.Click += value2;
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000CCDC File Offset: 0x0000B0DC
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000CCF4 File Offset: 0x0000B0F4
		internal virtual Button cmdOpen
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdOpen;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdOpen_Click);
				bool flag = this._cmdOpen != null;
				if (flag)
				{
					this._cmdOpen.Click -= value2;
				}
				this._cmdOpen = value;
				flag = (this._cmdOpen != null);
				if (flag)
				{
					this._cmdOpen.Click += value2;
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000CD54 File Offset: 0x0000B154
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000CD6C File Offset: 0x0000B16C
		public virtual ListBox lstImgAndIcon
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstImgAndIcon;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.lstImgAndIcon_KeyDown);
				EventHandler value3 = new EventHandler(this.lstImgAndIcon_SelectedIndexChanged);
				bool flag = this._lstImgAndIcon != null;
				if (flag)
				{
					this._lstImgAndIcon.KeyDown -= value2;
					this._lstImgAndIcon.SelectedIndexChanged -= value3;
				}
				this._lstImgAndIcon = value;
				flag = (this._lstImgAndIcon != null);
				if (flag)
				{
					this._lstImgAndIcon.KeyDown += value2;
					this._lstImgAndIcon.SelectedIndexChanged += value3;
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000CDF4 File Offset: 0x0000B1F4
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000CE0C File Offset: 0x0000B20C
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000CE18 File Offset: 0x0000B218
		// (set) Token: 0x06000122 RID: 290 RVA: 0x0000CE30 File Offset: 0x0000B230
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
				this._Label1 = value;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000D584 File Offset: 0x0000B984
		private void cmdOpen_Click(object sender, EventArgs e)
		{
			OpenFileDialog fileDiag = new OpenFileDialog();
			checked
			{
				try
				{
					fileDiag.Multiselect = true;
					fileDiag.Title = "Chọn Icon cho các nút trên ToolBar";
					fileDiag.Filter = "All files|*.ico;*.bmp;*.gif;*.jpg|Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
					bool flag = fileDiag.ShowDialog() == DialogResult.OK;
					if (flag)
					{
						string[] _fileNames = fileDiag.FileNames;
						int num = 0;
						int num2 = _fileNames.GetLength(0) - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							flag = this.mv_htb.Contains(_fileNames[i].ToUpper());
							if (!flag)
							{
								this.mv_htb.Add(_fileNames[i], _fileNames[i]);
								this.lstImgAndIcon.Items.Add(_fileNames[i]);
							}
							i++;
						}
						this.cmdRemove.Enabled = true;
						this.cmdOK.Enabled = true;
						this.lstImgAndIcon.SelectedIndex = 0;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000D680 File Offset: 0x0000BA80
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.mv_bCancel = false;
			this.PictureBox1.Image = null;
			GC.Collect();
			this.Close();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000D6A8 File Offset: 0x0000BAA8
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.mv_bCancel = true;
			this.Close();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000D6BC File Offset: 0x0000BABC
		private void cmdRemove_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					int _index = this.lstImgAndIcon.SelectedIndex;
					this.mv_htb.Remove(RuntimeHelpers.GetObjectValue(this.lstImgAndIcon.Items[_index]));
					this.lstImgAndIcon.Items.RemoveAt(this.lstImgAndIcon.SelectedIndex);
					bool flag = this.lstImgAndIcon.Items.Count > 0;
					bool flag2;
					if (flag)
					{
						flag2 = (_index <= this.lstImgAndIcon.Items.Count - 1);
						if (flag2)
						{
							this.lstImgAndIcon.SelectedIndex = _index;
						}
						else
						{
							this.lstImgAndIcon.SelectedIndex = _index - 1;
						}
					}
					flag2 = (this.lstImgAndIcon.Items.Count == 0);
					if (flag2)
					{
						this.cmdRemove.Enabled = false;
						this.cmdOK.Enabled = false;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000D7C4 File Offset: 0x0000BBC4
		private void lstImgAndIcon_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.lstImgAndIcon.Items.Count > 0;
				if (flag)
				{
					this.Label1.SendToBack();
					flag = (Strings.InStr(this.lstImgAndIcon.Items[this.lstImgAndIcon.SelectedIndex].ToString().ToUpper(), ".ICO", CompareMethod.Text) > 0);
					if (flag)
					{
						this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
					}
					else
					{
						this.PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
					}
					this.PictureBox1.Image = Image.FromFile(Conversions.ToString(this.lstImgAndIcon.Items[this.lstImgAndIcon.SelectedIndex]));
				}
			}
			catch (Exception ex)
			{
				this.PictureBox1.Image = null;
				this.Label1.BringToFront();
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000D8BC File Offset: 0x0000BCBC
		private void lstImgAndIcon_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Delete;
				if (flag)
				{
					this.cmdRemove.PerformClick();
				}
				else
				{
					flag = (keyCode == Keys.Escape);
					if (flag)
					{
						this.cmdClose.PerformClick();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000D928 File Offset: 0x0000BD28
		private void frm_addImgAndIcon_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Escape;
				if (flag)
				{
					this.cmdClose.PerformClick();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000067 RID: 103
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000068 RID: 104
		public Hashtable mv_htb;

		// Token: 0x04000069 RID: 105
		public bool mv_bCancel;

		// Token: 0x0400006B RID: 107
		[AccessedThroughProperty("cmdRemove")]
		private Button _cmdRemove;

		// Token: 0x0400006C RID: 108
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x0400006D RID: 109
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400006E RID: 110
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400006F RID: 111
		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		// Token: 0x04000070 RID: 112
		[AccessedThroughProperty("cmdOpen")]
		private Button _cmdOpen;

		// Token: 0x04000071 RID: 113
		[AccessedThroughProperty("lstImgAndIcon")]
		private ListBox _lstImgAndIcon;

		// Token: 0x04000072 RID: 114
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000073 RID: 115
		[AccessedThroughProperty("Label1")]
		private Label _Label1;
	}
}
