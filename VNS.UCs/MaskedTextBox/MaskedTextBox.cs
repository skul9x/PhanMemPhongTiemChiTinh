using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using VNS.Libs;

namespace MaskedTextBox
{
	// Token: 0x0200001C RID: 28
	[ToolboxBitmap(typeof(MaskedTextBox), "app.bmp")]
	public class MaskedTextBox : TextBox
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000080C4 File Offset: 0x000062C4
		// (set) Token: 0x06000157 RID: 343 RVA: 0x000080DC File Offset: 0x000062DC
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

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000158 RID: 344 RVA: 0x000080F4 File Offset: 0x000062F4
		// (remove) Token: 0x06000159 RID: 345 RVA: 0x00008130 File Offset: 0x00006330
		public event MaskedTextBox.OnTextChanged _OnTextChanged;

		// Token: 0x0600015A RID: 346 RVA: 0x0000816C File Offset: 0x0000636C
		public MaskedTextBox()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000081C4 File Offset: 0x000063C4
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

		// Token: 0x0600015C RID: 348 RVA: 0x00008200 File Offset: 0x00006400
		private void InitializeComponent()
		{
			this.errorProvider1 = new ErrorProvider();
			this.errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
			base.KeyPress += this.OnKeyPress;
			base.TextChanged += this.MaskedTextBox_TextChanged;
			base.Leave += this.OnLeave;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00008260 File Offset: 0x00006460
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
							textBox.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(textBox.Text));
							if (flag && !textBox.Text.Contains("."))
							{
								TextBox textBox2 = textBox;
								textBox2.Text += ".";
							}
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
				}
			}
			catch
			{
				this.AllowedChanged = true;
			}
			finally
			{
				if (this._OnTextChanged != null)
				{
					this._OnTextChanged(new MoneyByLetter().sMoneyToLetter(Utility.DecimaltoDbnull(textBox.Text).ToString()));
				}
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000084B0 File Offset: 0x000066B0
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

		// Token: 0x0600015F RID: 351 RVA: 0x00008530 File Offset: 0x00006730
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

		// Token: 0x06000160 RID: 352 RVA: 0x000086D0 File Offset: 0x000068D0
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
				this.errorProvider1.SetError(this, "Only valid for Digit");
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00008780 File Offset: 0x00006980
		private void MaskDecimal(KeyPressEventArgs e)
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
						this.Text = null;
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

		// Token: 0x06000162 RID: 354 RVA: 0x00008918 File Offset: 0x00006B18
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

		// Token: 0x06000163 RID: 355 RVA: 0x00008A1C File Offset: 0x00006C1C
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

		// Token: 0x06000164 RID: 356 RVA: 0x00009020 File Offset: 0x00007220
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

		// Token: 0x06000165 RID: 357 RVA: 0x000092D4 File Offset: 0x000074D4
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

		// Token: 0x06000166 RID: 358 RVA: 0x00009654 File Offset: 0x00007854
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

		// Token: 0x0400008C RID: 140
		private Mask m_mask = Mask.None;

		// Token: 0x0400008D RID: 141
		private int digitPos = 0;

		// Token: 0x0400008E RID: 142
		private int DelimitNumber = 0;

		// Token: 0x0400008F RID: 143
		private int CountDot = 0;

		// Token: 0x04000091 RID: 145
		private ErrorProvider errorProvider1;

		// Token: 0x04000092 RID: 146
		private Container components = null;

		// Token: 0x04000093 RID: 147
		private bool AllowedChanged = true;

		// Token: 0x04000094 RID: 148
		private int _start = 0;

		// Token: 0x04000095 RID: 149
		private bool _end = false;

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000168 RID: 360
		public new delegate void OnTextChanged(string text);
	}
}
