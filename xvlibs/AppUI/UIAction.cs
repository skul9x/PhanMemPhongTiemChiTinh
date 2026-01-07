using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace AppUI
{
	// Token: 0x0200000B RID: 11
	public class UIAction
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x000085C4 File Offset: 0x000067C4
		public static void Scroll2Control(FlowLayoutPanel _parent, Control _child)
		{
			try
			{
				if (_parent.InvokeRequired)
				{
					_parent.Invoke(new UIAction._Scroll2Control(UIAction.Scroll2Control), new object[]
					{
						_parent,
						_child
					});
				}
				else
				{
					_parent.ScrollControlIntoView(_child);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00008628 File Offset: 0x00006828
		public static void AddControl(Control _parent, Control _child)
		{
			try
			{
				if (_parent.InvokeRequired)
				{
					_parent.Invoke(new UIAction._AddControl(UIAction.AddControl), new object[]
					{
						_parent,
						_child
					});
				}
				else
				{
					_parent.Controls.Add(_child);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00008690 File Offset: 0x00006890
		public static void RemoveControl(Control _parent, Control _child)
		{
			try
			{
				if (_parent.InvokeRequired)
				{
					_parent.Invoke(new UIAction._RemoveControl(UIAction.RemoveControl), new object[]
					{
						_parent,
						_child
					});
				}
				else
				{
					_parent.Controls.Remove(_child);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000086F8 File Offset: 0x000068F8
		public static void _ShowForm(Form ctr)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.ShowForm(UIAction._ShowForm), new object[]
					{
						ctr
					});
				}
				else
				{
					ctr.Show();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00008774 File Offset: 0x00006974
		public static void _Bring2Front(Control ctr, bool _bring2Front)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.Bring2Front(UIAction._Bring2Front), new object[]
					{
						ctr,
						_bring2Front
					});
				}
				else if (_bring2Front)
				{
					ctr.BringToFront();
				}
				else
				{
					ctr.SendToBack();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00008808 File Offset: 0x00006A08
		public static void _ChangeColor(Control ctr, Color _newcolor)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.ChangeColor(UIAction._ChangeColor), new object[]
					{
						ctr,
						_newcolor
					});
				}
				else
				{
					ctr.ForeColor = _newcolor;
					Application.DoEvents();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00008894 File Offset: 0x00006A94
		public static void _Visible(Control ctr, bool _visible)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.VisibleControl(UIAction._Visible), new object[]
					{
						ctr,
						_visible
					});
				}
				else
				{
					ctr.Visible = _visible;
					Application.DoEvents();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00008920 File Offset: 0x00006B20
		public static void SetValue4Prg(ProgressBar Prg, int _Value)
		{
			try
			{
				if (Prg.InvokeRequired)
				{
					Prg.Invoke(new UIAction.SetPrgValue(UIAction.SetValue4Prg), new object[]
					{
						Prg,
						_Value
					});
				}
				else
				{
					Prg.Value += _Value;
					Prg.Refresh();
					Thread.Sleep(10);
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000089BC File Offset: 0x00006BBC
		public static void _EnableControl(Control ctrl, bool isEnabled, string text)
		{
			try
			{
				if (ctrl.InvokeRequired)
				{
					ctrl.Invoke(new UIAction.EnableControl(UIAction._EnableControl), new object[]
					{
						ctrl,
						isEnabled,
						text
					});
				}
				else
				{
					ctrl.Enabled = isEnabled;
					if (text.Trim() != "" && text != "")
					{
						ctrl.Text = text;
					}
					Application.DoEvents();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00008A7C File Offset: 0x00006C7C
		public static void SetText(Control ctr, string content)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._SetText(UIAction.SetText), new object[]
					{
						ctr,
						content
					});
				}
				else
				{
					ctr.Text = content;
					ctr.Refresh();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00008B04 File Offset: 0x00006D04
		public static void SetTextNoApplicationDoEvents(Control ctr, string content)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._SetText(UIAction.SetTextNoApplicationDoEvents), new object[]
					{
						ctr,
						content
					});
				}
				else
				{
					ctr.Text = content;
					ctr.Refresh();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00008B84 File Offset: 0x00006D84
		public static void SetBackGroundImg(Control ctr, Bitmap bmp)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._SetBackGroundImg(UIAction.SetBackGroundImg), new object[]
					{
						ctr,
						bmp
					});
				}
				else
				{
					ctr.BackgroundImage = bmp;
					ctr.Invalidate();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00008C0C File Offset: 0x00006E0C
		public static void SetTextStatus(Control ctr, string content, Color errorColor)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._SetTextStatus(UIAction.SetTextStatus), new object[]
					{
						ctr,
						content,
						errorColor
					});
				}
				else
				{
					ctr.Text = content;
					if (errorColor == Color.White)
					{
						ctr.ForeColor = Color.Black;
					}
					else
					{
						ctr.ForeColor = errorColor;
					}
					ctr.Refresh();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00008CC4 File Offset: 0x00006EC4
		public static void HightLighLable(Label ctr, bool AllowHightLight, Font _NormalFont, Font _SelectedFont, Color _NormalforeColor, Color _SelectedforeColor)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._HightLighLable(UIAction.HightLighLable), new object[]
					{
						ctr,
						AllowHightLight,
						_NormalFont,
						_SelectedFont,
						_NormalforeColor,
						_SelectedforeColor
					});
				}
				else
				{
					if (AllowHightLight)
					{
						ctr.ForeColor = _SelectedforeColor;
						ctr.Font = new Font(_SelectedFont.FontFamily, _SelectedFont.Size, _SelectedFont.Style);
					}
					else
					{
						ctr.ForeColor = _NormalforeColor;
						ctr.Font = new Font(_NormalFont.FontFamily, _NormalFont.Size, _NormalFont.Style);
					}
					ctr.Refresh();
				}
			}
			catch
			{
			}
			finally
			{
				Application.DoEvents();
			}
		}

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x060000D8 RID: 216
		private delegate void _Scroll2Control(FlowLayoutPanel _parent, Control _child);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x060000DC RID: 220
		private delegate void _AddControl(Control _parent, Control _child);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x060000E0 RID: 224
		private delegate void _RemoveControl(Control _parent, Control _child);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x060000E4 RID: 228
		private delegate void ShowForm(Form ctr);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x060000E8 RID: 232
		private delegate void Bring2Front(Control ctr, bool _bring2Front);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060000EC RID: 236
		private delegate void ChangeColor(Control ctr, Color _newcolor);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000F0 RID: 240
		private delegate void VisibleControl(Control ctr, bool _visible);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060000F4 RID: 244
		private delegate void SetPrgValue(ProgressBar Prg, int _Value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000F8 RID: 248
		private delegate void EnableControl(Control ctrl, bool isEnabled, string text);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate void _SetText(Control ctr, string content);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate void _SetBackGroundImg(Control ctr, Bitmap bmp);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate void _SetTextStatus(Control ctr, string content, Color errorColor);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate void _HightLighLable(Label ctr, bool AllowHightLight, Font _NormalFont, Font _SelectedFont, Color _NormalforeColor, Color _SelectedforeColor);
	}
}
