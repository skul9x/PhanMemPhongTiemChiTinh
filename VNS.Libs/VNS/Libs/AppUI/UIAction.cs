using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;

namespace VNS.Libs.AppUI
{
	// Token: 0x0200003D RID: 61
	public class UIAction
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x000153F4 File Offset: 0x000135F4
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

		// Token: 0x060001FA RID: 506 RVA: 0x00015458 File Offset: 0x00013658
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

		// Token: 0x060001FB RID: 507 RVA: 0x000154C0 File Offset: 0x000136C0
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

		// Token: 0x060001FC RID: 508 RVA: 0x00015528 File Offset: 0x00013728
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

		// Token: 0x060001FD RID: 509 RVA: 0x000155BC File Offset: 0x000137BC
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

		// Token: 0x060001FE RID: 510 RVA: 0x00015644 File Offset: 0x00013844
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

		// Token: 0x060001FF RID: 511 RVA: 0x000156CC File Offset: 0x000138CC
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

		// Token: 0x06000200 RID: 512 RVA: 0x00015754 File Offset: 0x00013954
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

		// Token: 0x06000201 RID: 513 RVA: 0x000157E0 File Offset: 0x000139E0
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

		// Token: 0x06000202 RID: 514 RVA: 0x0001587C File Offset: 0x00013A7C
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

		// Token: 0x06000203 RID: 515 RVA: 0x00015928 File Offset: 0x00013B28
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

		// Token: 0x06000204 RID: 516 RVA: 0x000159B0 File Offset: 0x00013BB0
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

		// Token: 0x06000205 RID: 517 RVA: 0x00015A38 File Offset: 0x00013C38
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

		// Token: 0x06000206 RID: 518 RVA: 0x00015AF0 File Offset: 0x00013CF0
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

		// Token: 0x06000207 RID: 519 RVA: 0x00015BA0 File Offset: 0x00013DA0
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

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x0600020A RID: 522
		private delegate void _Scroll2Control(FlowLayoutPanel _parent, Control _child);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600020E RID: 526
		private delegate void _AddControl(Control _parent, Control _child);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x06000212 RID: 530
		private delegate void _RemoveControl(Control _parent, Control _child);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x06000216 RID: 534
		private delegate void Bring2Front(Control ctr, bool _bring2Front);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x0600021A RID: 538
		private delegate void FocusControl(Control ctr);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x0600021E RID: 542
		private delegate void FocusControlEditbox(EditBox ctr);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000222 RID: 546
		private delegate void FocusControlTextbox(TextBox ctr);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000226 RID: 550
		private delegate void VisibleControl(Control ctr, bool _visible);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x0600022A RID: 554
		private delegate void SetPrgValue(ProgressBar Prg, int _Value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600022E RID: 558
		private delegate void EnableControl(Control ctrl, bool isEnabled, string text);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000232 RID: 562
		private delegate void _SetText(Control ctr, string content);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x06000236 RID: 566
		private delegate void _SetBackGroundImg(Control ctr, Bitmap bmp);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600023A RID: 570
		private delegate void _SetTextStatus(Control ctr, string content, Color errorColor);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x0600023E RID: 574
		private delegate void _SetTextStatus1(Control ctr, string content, bool error);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000242 RID: 578
		private delegate void _HightLighLable(Label ctr, bool AllowHightLight, Font _NormalFont, Font _SelectedFont, Color _NormalforeColor, Color _SelectedforeColor);
	}
}
