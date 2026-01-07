using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;

namespace VMS.LIS.CommonLibrary.AppUI
{
	// Token: 0x02000010 RID: 16
	public class UIAction
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002E28 File Offset: 0x00001028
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

		// Token: 0x0600002D RID: 45 RVA: 0x00002E8C File Offset: 0x0000108C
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

		// Token: 0x0600002E RID: 46 RVA: 0x00002EF4 File Offset: 0x000010F4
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

		// Token: 0x0600002F RID: 47 RVA: 0x00002F5C File Offset: 0x0000115C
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

		// Token: 0x06000030 RID: 48 RVA: 0x00002FF0 File Offset: 0x000011F0
		public static void FocusMe(Control ctr)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.FocusControl(UIAction.FocusMe), new object[]
					{
						ctr
					});
				}
				else
				{
					ctr.Focus();
					ctr.Select();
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

		// Token: 0x06000031 RID: 49 RVA: 0x00003078 File Offset: 0x00001278
		public static void FocusEditbox(EditBox ctr)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.FocusControlEditbox(UIAction.FocusEditbox), new object[]
					{
						ctr
					});
				}
				else
				{
					ctr.Focus();
					ctr.SelectAll();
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

		// Token: 0x06000032 RID: 50 RVA: 0x00003100 File Offset: 0x00001300
		public static void FocusTextBox(TextBox ctr)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction.FocusControlTextbox(UIAction.FocusTextBox), new object[]
					{
						ctr
					});
				}
				else
				{
					ctr.Focus();
					ctr.SelectAll();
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

		// Token: 0x06000033 RID: 51 RVA: 0x00003188 File Offset: 0x00001388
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

		// Token: 0x06000034 RID: 52 RVA: 0x00003214 File Offset: 0x00001414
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

		// Token: 0x06000035 RID: 53 RVA: 0x000032A8 File Offset: 0x000014A8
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
					if (text.Trim() != "")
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

		// Token: 0x06000036 RID: 54 RVA: 0x00003354 File Offset: 0x00001554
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

		// Token: 0x06000037 RID: 55 RVA: 0x000033DC File Offset: 0x000015DC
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

		// Token: 0x06000038 RID: 56 RVA: 0x00003464 File Offset: 0x00001664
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

		// Token: 0x06000039 RID: 57 RVA: 0x0000351C File Offset: 0x0000171C
		public static void SetTextStatus(Control ctr, string content, bool error)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._SetTextStatus1(UIAction.SetTextStatus), new object[]
					{
						ctr,
						content,
						error
					});
				}
				else
				{
					ctr.Text = content;
					if (!error)
					{
						ctr.ForeColor = Color.DarkBlue;
					}
					else
					{
						ctr.ForeColor = Color.Red;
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

		// Token: 0x0600003A RID: 58 RVA: 0x000035CC File Offset: 0x000017CC
		public static void HightLighLable(Label ctr, bool allowHightLight, Font normalFont, Font selectedFont, Color normalforeColor, Color selectedforeColor)
		{
			try
			{
				if (ctr.InvokeRequired)
				{
					ctr.Invoke(new UIAction._HightLighLable(UIAction.HightLighLable), new object[]
					{
						ctr,
						allowHightLight,
						normalFont,
						selectedFont,
						normalforeColor,
						selectedforeColor
					});
				}
				else
				{
					if (allowHightLight)
					{
						ctr.ForeColor = selectedforeColor;
						ctr.Font = new Font(selectedFont.FontFamily, selectedFont.Size, selectedFont.Style);
					}
					else
					{
						ctr.ForeColor = normalforeColor;
						ctr.Font = new Font(normalFont.FontFamily, normalFont.Size, normalFont.Style);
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

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600003D RID: 61
		private delegate void Bring2Front(Control ctr, bool _bring2Front);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000041 RID: 65
		private delegate void EnableControl(Control ctrl, bool isEnabled, string text);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000045 RID: 69
		private delegate void FocusControl(Control ctr);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000049 RID: 73
		private delegate void FocusControlEditbox(EditBox ctr);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600004D RID: 77
		private delegate void FocusControlTextbox(TextBox ctr);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000051 RID: 81
		private delegate void SetPrgValue(ProgressBar Prg, int _Value);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate void VisibleControl(Control ctr, bool _visible);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000059 RID: 89
		private delegate void _AddControl(Control _parent, Control _child);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600005D RID: 93
		private delegate void _HightLighLable(Label ctr, bool allowHightLight, Font normalFont, Font selectedFont, Color normalforeColor, Color selectedforeColor);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000061 RID: 97
		private delegate void _RemoveControl(Control _parent, Control _child);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000065 RID: 101
		private delegate void _Scroll2Control(FlowLayoutPanel _parent, Control _child);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000069 RID: 105
		private delegate void _SetBackGroundImg(Control ctr, Bitmap bmp);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600006D RID: 109
		private delegate void _SetText(Control ctr, string content);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000071 RID: 113
		private delegate void _SetTextStatus(Control ctr, string content, Color errorColor);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000075 RID: 117
		private delegate void _SetTextStatus1(Control ctr, string content, bool error);
	}
}
