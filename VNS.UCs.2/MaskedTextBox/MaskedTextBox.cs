using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using VNS.Libs;

namespace MaskedTextBox
{
	// Token: 0x02000022 RID: 34
	[ToolboxBitmap(typeof(MaskedTextBox), "app.bmp")]
	public class MaskedTextBox : TextBox
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00010AEC File Offset: 0x0000ECEC
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00010B04 File Offset: 0x0000ED04
		public Mask Masked
		{
			get
			{
				return this.m_mask;
			}
			set
			{
				this.m_mask = value;
				this.Text = "";
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060002A2 RID: 674 RVA: 0x00010B1C File Offset: 0x0000ED1C
		// (remove) Token: 0x060002A3 RID: 675 RVA: 0x00010B58 File Offset: 0x0000ED58
		public event MaskedTextBox.OnTextChanged _OnTextChanged;

		// Token: 0x060002A4 RID: 676 RVA: 0x00010B94 File Offset: 0x0000ED94
		public MaskedTextBox()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00010BEC File Offset: 0x0000EDEC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00010C28 File Offset: 0x0000EE28
		private void InitializeComponent()
		{
			this.errorProvider1 = new ErrorProvider();
			this.errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
			base.KeyPress += this.OnKeyPress;
			base.TextChanged += this.MaskedTextBox_TextChanged;
			base.Leave += this.OnLeave;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00010C88 File Offset: 0x0000EE88
		private void MaskedTextBox_TextChanged(object sender, EventArgs e)
		{
			TextBox textBox = sender as TextBox;
			try
			{
				if (this.AllowedChanged)
				{
					this._start = textBox.SelectionStart;
					this._end = (textBox.SelectionStart == textBox.Text.Length);
					bool flag = textBox.Text.EndsWith(".");
					switch (this.m_mask)
					{
					case Mask.Decimal:
						if (textBox.Text != null && textBox.Text.Trim() != "")
						{
							this.AllowedChanged = false;
							if (textBox.Text.StartsWith(","))
							{
								textBox.Text = textBox.Text.Substring(1);
							}
							string text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(textBox.Text));
							if (flag && !text.Contains("."))
							{
								text += ".";
							}
							textBox.Text = text;
							this.AllowedChanged = true;
						}
						if (this._end)
						{
							textBox.Select(textBox.Text.Length, 0);
						}
						break;
					case Mask.Digit:
						if (textBox.Text != null && textBox.Text.Trim() != "")
						{
							this.AllowedChanged = false;
							textBox.Text = string.Format(Utility.FormatDigit(), Convert.ToDecimal(textBox.Text));
							this.AllowedChanged = true;
						}
						if (this._end)
						{
							textBox.Select(textBox.Text.Length, 0);
						}
						break;
					}
					if (this._OnTextChanged != null)
					{
						this._OnTextChanged(new MoneyByLetter().sMoneyToLetter(Utility.DecimaltoDbnull(textBox.Text).ToString()));
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.AllowedChanged = true;
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00010ECC File Offset: 0x0000F0CC
		private void OnKeyPress(object sender, KeyPressEventArgs e)
		{
			MaskedTextBox maskedTextBox = (MaskedTextBox)sender;
			switch (this.m_mask)
			{
			case Mask.DateOnly:
				maskedTextBox.MaskDate(e);
				break;
			case Mask.PhoneWithArea:
				maskedTextBox.MaskPhoneSSN(e, 3, 3);
				break;
			case Mask.IpAddress:
				maskedTextBox.MaskIpAddr(e);
				break;
			case Mask.SSN:
				maskedTextBox.MaskPhoneSSN(e, 3, 2);
				break;
			case Mask.Decimal:
				maskedTextBox.MaskDecimal(e);
				break;
			case Mask.Digit:
				maskedTextBox.MaskDigit(e);
				break;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00010F4C File Offset: 0x0000F14C
		private void OnLeave(object sender, EventArgs e)
		{
			MaskedTextBox maskedTextBox = (MaskedTextBox)sender;
			switch (this.m_mask)
			{
			case Mask.DateOnly:
			{
				Regex regex = new Regex("\\d{2}/\\d{2}/\\d{4}");
				if (!regex.IsMatch(maskedTextBox.Text))
				{
					this.errorProvider1.SetError(this, "Date is not valid; mm/dd/yyyy");
				}
				break;
			}
			case Mask.PhoneWithArea:
			{
				Regex regex = new Regex("\\d{3}-\\d{3}-\\d{4}");
				if (!regex.IsMatch(maskedTextBox.Text))
				{
					this.errorProvider1.SetError(this, "Phone number is not valid; xxx-xxx-xxxx");
				}
				break;
			}
			case Mask.IpAddress:
			{
				short num = 0;
				int length = maskedTextBox.Text.Length;
				short num2 = 0;
				while ((int)num2 < length)
				{
					if (maskedTextBox.Text[(int)num2] == '.')
					{
						num += 1;
						if ((int)(num2 + 1) < length && maskedTextBox.Text[(int)(num2 + 1)] == '.')
						{
							this.errorProvider1.SetError(this, "IP Address is not valid; x??.x??.x??.x??");
							break;
						}
					}
					num2 += 1;
				}
				if (num < 3 || maskedTextBox.Text[length - 1] == '.')
				{
					this.errorProvider1.SetError(this, "IP Address is not valid; x??.x??.x??.x??");
				}
				break;
			}
			case Mask.SSN:
			{
				Regex regex = new Regex("\\d{3}-\\d{2}-\\d{4}");
				if (!regex.IsMatch(maskedTextBox.Text))
				{
					this.errorProvider1.SetError(this, "SSN is not valid; xxx-xx-xxxx");
				}
				break;
			}
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x000110EC File Offset: 0x0000F2EC
		private void MaskDigit(KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u0003' || e.KeyChar == '\u0016' || e.KeyChar == '\u0018' || e.KeyChar == '\u001a')
			{
				e.Handled = false;
			}
			else if (char.IsDigit(e.KeyChar) || e.KeyChar == '\b' || e.KeyChar == '\r')
			{
				this.errorProvider1.SetError(this, "");
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
				this.errorProvider1.SetError(this, "Chỉ cho phép nhập số");
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0001119C File Offset: 0x0000F39C
		private void MaskDecimal(KeyPressEventArgs e)
		{
			if (e.KeyChar != '\r')
			{
				if (e.KeyChar == '\u0003' || e.KeyChar == '\u0016' || e.KeyChar == '\u0018' || e.KeyChar == '\u001a')
				{
					e.Handled = false;
				}
				else if (char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == '\b' || e.KeyChar == '-' || e.KeyChar == '\r')
				{
					if (this.SelectionLength == this.Text.Length)
					{
						if (e.KeyChar != '\u0016')
						{
							this.Text = "0";
						}
					}
					else if (this.ReplaceSelectionOrInsert(e, this.Text.Length))
					{
						return;
					}
					e.Handled = false;
					this.errorProvider1.SetError(this, "");
					string text = this.Text;
					if (e.KeyChar == '.')
					{
						int num = text.IndexOf('.', 0);
						if (num > 0)
						{
							this.errorProvider1.SetError(this, "Decimal can't have more than one dot");
						}
					}
					if (e.KeyChar == '-' && text.Length > 0)
					{
						e.Handled = true;
						this.errorProvider1.SetError(this, "'-' can be at start position only");
					}
				}
				else
				{
					e.Handled = true;
					this.errorProvider1.SetError(this, "Only valid for Digit and dot");
				}
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00011354 File Offset: 0x0000F554
		private bool ReplaceSelectionOrInsert(KeyPressEventArgs e, int len)
		{
			int selectionStart = base.SelectionStart;
			int selectionLength = this.SelectionLength;
			bool result;
			if (selectionLength > 0)
			{
				string text = this.Text.Remove(selectionStart, selectionLength);
				this.Text = text.Insert(selectionStart, e.KeyChar.ToString());
				e.Handled = true;
				base.SelectionStart = selectionStart + 1;
				result = true;
			}
			else if (selectionLength == 0 && base.SelectionStart > 0 && base.SelectionStart < len)
			{
				string text = this.Text;
				if (e.KeyChar == '\b')
				{
					this.Text = text.Remove(selectionStart - 1, 1);
					base.SelectionStart = selectionStart - 1;
				}
				else
				{
					this.Text = text.Insert(selectionStart, e.KeyChar.ToString());
					base.SelectionStart = selectionStart + 1;
				}
				e.Handled = true;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00011458 File Offset: 0x0000F658
		private void MaskDate(KeyPressEventArgs e)
		{
			int length = this.Text.Length;
			int num = this.Text.LastIndexOf("/");
			if (e.KeyChar == '\u0003' || e.KeyChar == '\u0016' || e.KeyChar == '\u0018' || e.KeyChar == '\u001a')
			{
				e.Handled = false;
			}
			else if (char.IsDigit(e.KeyChar) || e.KeyChar == '/' || e.KeyChar == '\b')
			{
				if (this.SelectionLength == length)
				{
					num = -1;
					this.digitPos = 0;
					this.DelimitNumber = 0;
					this.Text = null;
				}
				else if (this.ReplaceSelectionOrInsert(e, length))
				{
					return;
				}
				string text = this.Text;
				if (e.KeyChar != '\b')
				{
					if (e.KeyChar != '/')
					{
						if (num > 0)
						{
							this.digitPos = length - num;
						}
						else
						{
							this.digitPos++;
						}
						if (this.digitPos == 3 && this.DelimitNumber < 2)
						{
							if (e.KeyChar != '/')
							{
								this.DelimitNumber++;
								base.AppendText("/");
							}
						}
						this.errorProvider1.SetError(this, "");
						if (this.digitPos == 2 || (int.Parse(e.KeyChar.ToString()) > 1 && this.DelimitNumber == 0))
						{
							string s;
							if (num == -1)
							{
								s = e.KeyChar.ToString();
							}
							else
							{
								s = this.Text.Substring(num + 1) + e.KeyChar.ToString();
							}
							if (this.DelimitNumber < 2)
							{
								if (this.digitPos == 1)
								{
									base.AppendText("0");
								}
								base.AppendText(e.KeyChar.ToString());
								if (num < 0)
								{
									if (int.Parse(this.Text) > 12)
									{
										string text2 = this.Text.Insert(0, "0");
										if (int.Parse(this.Text) > 13)
										{
											this.Text = text2.Insert(2, "/0");
											this.DelimitNumber++;
											base.AppendText("/");
										}
										else
										{
											this.Text = text2.Insert(2, "/");
											base.AppendText("");
										}
										this.DelimitNumber++;
									}
									else
									{
										base.AppendText("/");
										this.DelimitNumber++;
									}
									e.Handled = true;
								}
								else if (this.DelimitNumber == 1)
								{
									int mon = int.Parse(this.Text.Substring(0, num));
									if (!this.CheckDayOfMonth(mon, int.Parse(s)))
									{
										this.errorProvider1.SetError(this, "Make sure this month have the day");
										e.Handled = true;
										return;
									}
									base.AppendText("/");
									this.DelimitNumber++;
									e.Handled = true;
								}
							}
						}
						else if (this.digitPos == 1 && int.Parse(e.KeyChar.ToString()) > 3 && this.DelimitNumber < 2)
						{
							if (this.digitPos == 1)
							{
								base.AppendText("0");
							}
							base.AppendText(e.KeyChar.ToString());
							base.AppendText("/");
							this.DelimitNumber++;
							e.Handled = true;
						}
						else if (this.digitPos == 1 && this.DelimitNumber == 2 && e.KeyChar > '2')
						{
							this.errorProvider1.SetError(this, "The year should start with 1 or 2");
						}
						if (this.digitPos > 4)
						{
							e.Handled = true;
						}
					}
					else if (this.Text.Length == 3 || this.Text.Length == 6 || this.DelimitNumber > 1)
					{
						e.Handled = true;
					}
					else
					{
						this.DelimitNumber++;
						string text3;
						if (num == -1)
						{
							text3 = this.Text.Substring(num + 1);
						}
						else
						{
							text3 = this.Text;
						}
						if (this.digitPos == 1)
						{
							this.Text = text3.Insert(num + 1, "0");
							base.AppendText("/");
							e.Handled = true;
						}
					}
				}
				else
				{
					e.Handled = false;
					if (length - num == 1)
					{
						this.DelimitNumber--;
						if (num > -1)
						{
							this.digitPos = 2;
						}
						else
						{
							this.digitPos--;
						}
					}
					else if (num > -1)
					{
						this.digitPos = length - num - 1;
					}
					else
					{
						this.digitPos = length - 1;
					}
				}
			}
			else
			{
				e.Handled = true;
				this.errorProvider1.SetError(this, "Only valid for Digit and /");
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00011A64 File Offset: 0x0000FC64
		private void MaskPhoneSSN(KeyPressEventArgs e, int pos, int pos2)
		{
			int length = this.Text.Length;
			int num = this.Text.LastIndexOf("-");
			if (e.KeyChar == '\u0003' || e.KeyChar == '\u0016' || e.KeyChar == '\u0018' || e.KeyChar == '\u001a')
			{
				e.Handled = false;
			}
			else if (char.IsDigit(e.KeyChar) || e.KeyChar == '-' || e.KeyChar == '\b')
			{
				if (this.SelectionLength == length)
				{
					num = -1;
					this.digitPos = 0;
					this.DelimitNumber = 0;
					this.Text = null;
				}
				else if (this.ReplaceSelectionOrInsert(e, length))
				{
					return;
				}
				string text = this.Text;
				if (e.KeyChar != '\b')
				{
					this.errorProvider1.SetError(this, "");
					if (e.KeyChar != '-')
					{
						if (num > 0)
						{
							this.digitPos = length - num;
						}
						else
						{
							this.digitPos++;
						}
					}
					if (num > -1 && this.digitPos == pos2 && this.DelimitNumber == 1)
					{
						if (e.KeyChar != '-')
						{
							base.AppendText(e.KeyChar.ToString());
							base.AppendText("-");
							e.Handled = true;
							this.DelimitNumber++;
						}
					}
					if (this.digitPos == pos && this.DelimitNumber == 0)
					{
						if (e.KeyChar != '-')
						{
							base.AppendText(e.KeyChar.ToString());
							base.AppendText("-");
							e.Handled = true;
							this.DelimitNumber++;
						}
					}
					if (this.digitPos > 4)
					{
						e.Handled = true;
					}
				}
				else
				{
					e.Handled = false;
					if (length - num == 1)
					{
						this.DelimitNumber--;
						if (num > -1)
						{
							this.digitPos = length - num;
						}
						else
						{
							this.digitPos--;
						}
					}
					else if (num > -1)
					{
						this.digitPos = length - num - 1;
					}
					else
					{
						this.digitPos = length - 1;
					}
				}
			}
			else
			{
				e.Handled = true;
				this.errorProvider1.SetError(this, "Only valid for Digit and -");
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00011D1C File Offset: 0x0000FF1C
		private void MaskIpAddr(KeyPressEventArgs e)
		{
			int length = this.Text.Length;
			int num = this.Text.LastIndexOf(".");
			if (e.KeyChar == '\u0003' || e.KeyChar == '\u0016' || e.KeyChar == '\u0018' || e.KeyChar == '\u001a')
			{
				e.Handled = false;
			}
			else if (char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == '\b')
			{
				if (this.SelectionLength == length)
				{
					num = -1;
					this.digitPos = 0;
					this.DelimitNumber = 0;
					this.Text = null;
				}
				else if (this.ReplaceSelectionOrInsert(e, length))
				{
					return;
				}
				string text = this.Text;
				this.errorProvider1.SetError(this, "");
				if (e.KeyChar != '\b')
				{
					if (e.KeyChar != '.')
					{
						if (num > 0)
						{
							this.digitPos = length - num;
						}
						else
						{
							this.digitPos++;
						}
						if (this.digitPos == 3)
						{
							string s = this.Text.Substring(num + 1) + e.KeyChar;
							if (int.Parse(s) > 255)
							{
								this.errorProvider1.SetError(this, "The number can't be bigger than 255");
							}
							else if (this.DelimitNumber < 3)
							{
								base.AppendText(e.KeyChar.ToString());
								base.AppendText(".");
								this.DelimitNumber++;
								e.Handled = true;
							}
						}
						if (this.digitPos == 4)
						{
							if (this.DelimitNumber < 3)
							{
								base.AppendText(".");
								this.DelimitNumber++;
							}
							else
							{
								e.Handled = true;
							}
						}
					}
					else if (this.DelimitNumber + 1 > 3)
					{
						this.errorProvider1.SetError(this, "No more . please!");
						e.Handled = true;
						this.Text.TrimEnd(new char[]
						{
							e.KeyChar
						});
					}
					else if (this.Text.EndsWith("."))
					{
						this.errorProvider1.SetError(this, "Can't do two dots in a row");
						e.Handled = true;
					}
					else
					{
						this.DelimitNumber++;
					}
				}
				else
				{
					e.Handled = false;
					if (length - num == 1)
					{
						this.DelimitNumber--;
						if (num > -1)
						{
							this.digitPos = length - num;
						}
						else
						{
							this.digitPos--;
						}
					}
					else if (num > -1)
					{
						this.digitPos = length - num - 1;
					}
					else
					{
						this.digitPos = length - 1;
					}
				}
			}
			else
			{
				e.Handled = true;
				this.errorProvider1.SetError(this, "Only valid for Digit abd dot");
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000120A0 File Offset: 0x000102A0
		private bool CheckDayOfMonth(int mon, int day)
		{
			bool result = true;
			if (day == 0)
			{
				result = false;
			}
			switch (mon)
			{
			case 1:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 2:
			{
				int year = DateTime.Now.Year;
				int num = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0)) ? 29 : 28;
				if (day > num)
				{
					result = false;
				}
				break;
			}
			case 3:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 4:
				if (day > 30)
				{
					result = false;
				}
				break;
			case 5:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 6:
				if (day > 30)
				{
					result = false;
				}
				break;
			case 7:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 8:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 9:
				if (day > 30)
				{
					result = false;
				}
				break;
			case 10:
				if (day > 31)
				{
					result = false;
				}
				break;
			case 11:
				if (day > 30)
				{
					result = false;
				}
				break;
			case 12:
				if (day > 31)
				{
					result = false;
				}
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		// Token: 0x04000116 RID: 278
		private Mask m_mask = Mask.None;

		// Token: 0x04000117 RID: 279
		private int digitPos = 0;

		// Token: 0x04000118 RID: 280
		private int DelimitNumber = 0;

		// Token: 0x04000119 RID: 281
		private int CountDot = 0;

		// Token: 0x0400011B RID: 283
		private ErrorProvider errorProvider1;

		// Token: 0x0400011C RID: 284
		private Container components = null;

		// Token: 0x0400011D RID: 285
		private bool AllowedChanged = true;

		// Token: 0x0400011E RID: 286
		private int _start = 0;

		// Token: 0x0400011F RID: 287
		private bool _end = false;

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060002B2 RID: 690
		public new delegate void OnTextChanged(string text);
	}
}
