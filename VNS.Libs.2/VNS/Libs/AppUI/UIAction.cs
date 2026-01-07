using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;

namespace VNS.Libs.AppUI
{
	// Token: 0x02000072 RID: 114
	public class UIAction
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x00021280 File Offset: 0x0001F480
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

		// Token: 0x0600060A RID: 1546 RVA: 0x000212E4 File Offset: 0x0001F4E4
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

		// Token: 0x0600060B RID: 1547 RVA: 0x0002134C File Offset: 0x0001F54C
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

		// Token: 0x0600060C RID: 1548 RVA: 0x000213B4 File Offset: 0x0001F5B4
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

		// Token: 0x0600060D RID: 1549 RVA: 0x00021448 File Offset: 0x0001F648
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

		// Token: 0x0600060E RID: 1550 RVA: 0x000214D0 File Offset: 0x0001F6D0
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

		// Token: 0x0600060F RID: 1551 RVA: 0x00021558 File Offset: 0x0001F758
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

		// Token: 0x06000610 RID: 1552 RVA: 0x000215E0 File Offset: 0x0001F7E0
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

		// Token: 0x06000611 RID: 1553 RVA: 0x0002166C File Offset: 0x0001F86C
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

		// Token: 0x06000612 RID: 1554 RVA: 0x00021700 File Offset: 0x0001F900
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

		// Token: 0x06000613 RID: 1555 RVA: 0x000217AC File Offset: 0x0001F9AC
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

		// Token: 0x06000614 RID: 1556 RVA: 0x00021834 File Offset: 0x0001FA34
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

		// Token: 0x06000615 RID: 1557 RVA: 0x000218BC File Offset: 0x0001FABC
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

		// Token: 0x06000616 RID: 1558 RVA: 0x00021974 File Offset: 0x0001FB74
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

		// Token: 0x06000617 RID: 1559 RVA: 0x00021A24 File Offset: 0x0001FC24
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

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x0600061A RID: 1562
		private delegate void _Scroll2Control(FlowLayoutPanel _parent, Control _child);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x0600061E RID: 1566
		private delegate void _AddControl(Control _parent, Control _child);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x06000622 RID: 1570
		private delegate void _RemoveControl(Control _parent, Control _child);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000626 RID: 1574
		private delegate void Bring2Front(Control ctr, bool _bring2Front);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x0600062A RID: 1578
		private delegate void FocusControl(Control ctr);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x0600062E RID: 1582
		private delegate void FocusControlEditbox(EditBox ctr);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x06000632 RID: 1586
		private delegate void FocusControlTextbox(TextBox ctr);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x06000636 RID: 1590
		private delegate void VisibleControl(Control ctr, bool _visible);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x0600063A RID: 1594
		private delegate void SetPrgValue(ProgressBar Prg, int _Value);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x0600063E RID: 1598
		private delegate void EnableControl(Control ctrl, bool isEnabled, string text);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x06000642 RID: 1602
		private delegate void _SetText(Control ctr, string content);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x06000646 RID: 1606
		private delegate void _SetBackGroundImg(Control ctr, Bitmap bmp);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x0600064A RID: 1610
		private delegate void _SetTextStatus(Control ctr, string content, Color errorColor);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x0600064E RID: 1614
		private delegate void _SetTextStatus1(Control ctr, string content, bool error);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x06000652 RID: 1618
		private delegate void _HightLighLable(Label ctr, bool AllowHightLight, Font _NormalFont, Font _SelectedFont, Color _NormalforeColor, Color _SelectedforeColor);
	}
}
