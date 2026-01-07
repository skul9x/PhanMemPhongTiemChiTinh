using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000011 RID: 17
	public class IconMenuItem : MenuItem
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00008E48 File Offset: 0x00007248
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = IconMenuItem.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = IconMenuItem.__ENCList.Count == IconMenuItem.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = IconMenuItem.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = IconMenuItem.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									IconMenuItem.__ENCList[num] = IconMenuItem.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						IconMenuItem.__ENCList.RemoveRange(num, IconMenuItem.__ENCList.Count - num);
						IconMenuItem.__ENCList.Capacity = IconMenuItem.__ENCList.Count;
					}
					IconMenuItem.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000089 RID: 137 RVA: 0x00008F58 File Offset: 0x00007358
		public IconMenuItem() : this("", null, null, Shortcut.None)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00008F6C File Offset: 0x0000736C
		public IconMenuItem(string sText, string pv_sIconPath, EventHandler onClick) : base(sText, onClick)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			bool flag = File.Exists(pv_sIconPath);
			if (flag)
			{
				this.m_Icon = new Icon(new FileStream(pv_sIconPath, FileMode.Open, FileAccess.Read), 16, 16);
			}
			this.m_Font = new Font("Arial", 8f);
			this.OwnerDraw = true;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00008FE4 File Offset: 0x000073E4
		public IconMenuItem(string sText, EventHandler onClick) : base(sText, onClick)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			this.m_Font = new Font("Arial", 8f);
			this.OwnerDraw = true;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00009038 File Offset: 0x00007438
		public IconMenuItem(string sText) : base(sText)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			this.m_Font = new Font("Arial", 8f);
			this.OwnerDraw = true;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000908C File Offset: 0x0000748C
		public IconMenuItem(string sText, string pv_sIconPath) : base(sText)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			bool flag = File.Exists(pv_sIconPath);
			if (flag)
			{
				this.m_Icon = new Icon(new FileStream(pv_sIconPath, FileMode.Open, FileAccess.Read), 16, 16);
			}
			this.m_Font = new Font("Arial", 8f);
			this.OwnerDraw = true;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00009104 File Offset: 0x00007504
		public IconMenuItem(string sText, string pv_sIconPath, Shortcut shortcut) : base(sText)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			base.Shortcut = shortcut;
			bool flag = File.Exists(pv_sIconPath);
			if (flag)
			{
				this.m_Icon = new Icon(new FileStream(pv_sIconPath, FileMode.Open, FileAccess.Read), 16, 16);
			}
			this.m_Font = new Font("Arial", 8f);
			this.OwnerDraw = true;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009184 File Offset: 0x00007584
		public IconMenuItem(string text, Icon icon, EventHandler onClick, Shortcut shortcut) : base(text, onClick, shortcut)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			this.OwnerDraw = true;
			this.m_Font = new Font("Arial", 10f);
			this.m_Icon = icon;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000091E0 File Offset: 0x000075E0
		public IconMenuItem(string text, Color GradientColor1, Color GradientColor2, Icon icon, EventHandler onClick, Shortcut shortcut) : base(text, onClick, shortcut)
		{
			IconMenuItem.__ENCAddToList(this);
			this.m_Gradient_Color1 = SystemColors.Highlight;
			this.m_Gradient_Color2 = SystemColors.Control;
			this.OwnerDraw = true;
			this.m_Font = new Font("Arial", 10f);
			this.m_Gradient_Color1 = GradientColor1;
			this.m_Gradient_Color2 = GradientColor2;
			this.m_Icon = icon;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000924C File Offset: 0x0000764C
		private string GetRealText()
		{
			string s = this.Text;
			string GetRealText;
			try
			{
				bool flag = this.ShowShortcut & this.Shortcut != Shortcut.None;
				if (flag)
				{
					Keys i = (Keys)this.Shortcut;
					s = s + "     " + Conversions.ToString(Convert.ToChar(9)) + TypeDescriptor.GetConverter(typeof(Keys)).ConvertToString(i);
					GetRealText = s;
				}
				else
				{
					GetRealText = s;
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("AAAA", MsgBoxStyle.OkOnly, null);
			}
			return GetRealText;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000092F0 File Offset: 0x000076F0
		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			base.OnDrawItem(e);
			checked
			{
				try
				{
					Rectangle rcBk = e.Bounds;
					bool flag = this.Text.Trim().Equals("-");
					if (flag)
					{
						rcBk.X += 24;
						flag = ((e.State & DrawItemState.Selected) > DrawItemState.None);
						if (!flag)
						{
							Brush br = Brushes.DimGray;
							e.Graphics.FillRectangle(br, rcBk);
						}
					}
					else
					{
						Brush br = Brushes.Gainsboro;
						e.Graphics.FillRectangle(br, e.Bounds);
						flag = ((e.State & DrawItemState.Selected) > DrawItemState.None & (e.State & DrawItemState.Disabled) <= DrawItemState.None);
						if (flag)
						{
							br = new LinearGradientBrush(rcBk, Color.LightSteelBlue, Color.LightSteelBlue, 0f);
							e.Graphics.FillRectangle(br, rcBk);
							e.Graphics.DrawRectangle(new Pen(Color.Black, 1f), e.Bounds.Left + 1, e.Bounds.Top + 1, e.Bounds.Width - 2, e.Bounds.Height - 2);
						}
						else
						{
							flag = ((e.State & ~DrawItemState.Disabled) > DrawItemState.None);
							if (flag)
							{
								rcBk.X += 24;
								br = Brushes.WhiteSmoke;
								e.Graphics.FillRectangle(br, rcBk);
								e.Graphics.DrawRectangle(new Pen(br), e.Bounds.X + 24, e.Bounds.Top + 1, e.Bounds.Width - 2, e.Bounds.Height - 2);
							}
						}
						StringFormat sf = new StringFormat();
						sf.HotkeyPrefix = HotkeyPrefix.Show;
						br = new SolidBrush(Color.Black);
						flag = (this.m_Icon != null);
						if (flag)
						{
							bool flag2 = (e.State & DrawItemState.Checked) > DrawItemState.None;
							if (flag2)
							{
								Icon _ico = new Icon(new FileStream(Application.StartupPath + "\\185.ico", FileMode.Open, FileAccess.Read), 16, 16);
								flag2 = ((e.State & DrawItemState.Disabled) > DrawItemState.None);
								if (flag2)
								{
									e.Graphics.DrawString(this.GetRealText(), this.m_Font, new SolidBrush(Color.Gray), (float)(e.Bounds.Left + 30), (float)(e.Bounds.Top + 2), sf);
								}
								else
								{
									e.Graphics.DrawString(this.GetRealText(), this.m_Font, br, (float)(e.Bounds.Left + 30), (float)(e.Bounds.Top + 2), sf);
								}
								e.Graphics.DrawIcon(_ico, e.Bounds.Left + 4, e.Bounds.Top + 2);
							}
							else
							{
								flag2 = ((e.State & DrawItemState.Disabled) > DrawItemState.None);
								if (flag2)
								{
									e.Graphics.DrawString(this.GetRealText(), this.m_Font, new SolidBrush(Color.Gray), (float)(e.Bounds.Left + 30), (float)(e.Bounds.Top + 2), sf);
								}
								else
								{
									e.Graphics.DrawString(this.GetRealText(), this.m_Font, br, (float)(e.Bounds.Left + 30), (float)(e.Bounds.Top + 2), sf);
								}
								e.Graphics.DrawIcon(this.m_Icon, e.Bounds.Left + 4, e.Bounds.Top + 2);
							}
						}
						else
						{
							e.Graphics.DrawString(this.GetRealText(), this.m_Font, br, (float)(e.Bounds.Left + 30), (float)(e.Bounds.Top + 2), sf);
						}
					}
				}
				catch (Exception ex)
				{
					Interaction.MsgBox(ex.Message + "CDEF", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00009750 File Offset: 0x00007B50
		protected override void OnMeasureItem(MeasureItemEventArgs e)
		{
			try
			{
				bool flag = this.Text.Trim().Equals("-");
				if (flag)
				{
					StringFormat sf = new StringFormat();
					sf.HotkeyPrefix = HotkeyPrefix.Show;
					base.OnMeasureItem(e);
					e.ItemHeight = 1;
				}
				else
				{
					StringFormat sf2 = new StringFormat();
					sf2.HotkeyPrefix = HotkeyPrefix.Show;
					base.OnMeasureItem(e);
					e.ItemHeight = 22;
					e.ItemWidth = checked((int)Math.Round((double)e.Graphics.MeasureString(this.GetRealText(), this.m_Font, 10000, sf2).Width) + 35);
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message + "ABCD", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x04000018 RID: 24
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000019 RID: 25
		protected internal string mv_sDLLName;

		// Token: 0x0400001A RID: 26
		protected internal string mv_sFormName;

		// Token: 0x0400001B RID: 27
		protected internal string mv_sAssemblyName;

		// Token: 0x0400001C RID: 28
		protected internal string mv_sRoleName;

		// Token: 0x0400001D RID: 29
		protected internal int mv_iID;

		// Token: 0x0400001E RID: 30
		protected internal int mv_intShortCutKey;

		// Token: 0x0400001F RID: 31
		protected internal string mv_sInconPath;

		// Token: 0x04000020 RID: 32
		protected internal ImageList mv_objImgList;

		// Token: 0x04000021 RID: 33
		protected internal int mv_intImgIndex;

		// Token: 0x04000022 RID: 34
		protected internal string mv_sParameterList;

		// Token: 0x04000023 RID: 35
		protected internal new string Tag;

		// Token: 0x04000024 RID: 36
		private Icon m_Icon;

		// Token: 0x04000025 RID: 37
		private Font m_Font;

		// Token: 0x04000026 RID: 38
		private Color m_Gradient_Color1;

		// Token: 0x04000027 RID: 39
		private Color m_Gradient_Color2;
	}
}
