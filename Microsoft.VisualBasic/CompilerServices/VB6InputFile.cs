using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000C4 RID: 196
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class VB6InputFile : VB6File
	{
		// Token: 0x06000723 RID: 1827 RVA: 0x000360F0 File Offset: 0x000350F0
		public VB6InputFile(string FileName, OpenShare share) : base(FileName, OpenAccess.Read, share, -1)
		{
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000360FC File Offset: 0x000350FC
		internal override void OpenFile()
		{
			try
			{
				this.m_file = new FileStream(this.m_sFullPath, FileMode.Open, (FileAccess)this.m_access, (FileShare)this.m_share);
			}
			catch (FileNotFoundException ex)
			{
				throw ExceptionUtils.VbMakeException(ex, 53);
			}
			catch (SecurityException ex2)
			{
				throw ExceptionUtils.VbMakeException(53);
			}
			catch (DirectoryNotFoundException ex3)
			{
				throw ExceptionUtils.VbMakeException(ex3, 76);
			}
			catch (IOException ex4)
			{
				throw ExceptionUtils.VbMakeException(ex4, 75);
			}
			catch (StackOverflowException ex5)
			{
				throw ex5;
			}
			catch (OutOfMemoryException ex6)
			{
				throw ex6;
			}
			catch (ThreadAbortException ex7)
			{
				throw ex7;
			}
			catch (Exception ex8)
			{
				throw ExceptionUtils.VbMakeException(ex8, 76);
			}
			this.m_Encoding = Utils.GetFileIOEncoding();
			this.m_sr = new StreamReader(this.m_file, this.m_Encoding, false, 128);
			this.m_eof = (this.m_file.Length == 0L);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0003620C File Offset: 0x0003520C
		public string ReadLine()
		{
			string s = this.m_sr.ReadLine();
			checked
			{
				this.m_position += unchecked((long)(checked(this.m_Encoding.GetByteCount(s) + 2)));
				return null;
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00036244 File Offset: 0x00035244
		internal override bool CanInput()
		{
			return true;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00036254 File Offset: 0x00035254
		internal override bool EOF()
		{
			return this.m_eof;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00036268 File Offset: 0x00035268
		public override OpenMode GetMode()
		{
			return OpenMode.Input;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00036278 File Offset: 0x00035278
		internal object ParseInputString(ref string sInput)
		{
			object result = sInput;
			if (sInput[0] == '#' && sInput.Length != 1)
			{
				sInput = sInput.Substring(1, checked(sInput.Length - 2));
				if (Operators.CompareString(sInput, "NULL", false) == 0)
				{
					result = DBNull.Value;
				}
				else if (Operators.CompareString(sInput, "TRUE", false) == 0)
				{
					result = true;
				}
				else if (Operators.CompareString(sInput, "FALSE", false) == 0)
				{
					result = false;
				}
				else if (Operators.CompareString(Strings.Left(sInput, 6), "ERROR ", false) == 0)
				{
					int num;
					if (sInput.Length > 6)
					{
						num = IntegerType.FromString(Strings.Mid(sInput, 7));
					}
					result = num;
				}
				else
				{
					try
					{
						result = DateTime.Parse(Utils.ToHalfwidthNumbers(sInput, Utils.GetCultureInfo()));
					}
					catch (StackOverflowException ex)
					{
						throw ex;
					}
					catch (OutOfMemoryException ex2)
					{
						throw ex2;
					}
					catch (ThreadAbortException ex3)
					{
						throw ex3;
					}
					catch (Exception ex4)
					{
					}
				}
			}
			return result;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00036398 File Offset: 0x00035398
		internal override void Input(ref object obj)
		{
			int num = this.SkipWhiteSpaceEOF();
			checked
			{
				if (num == 34)
				{
					num = this.m_sr.Read();
					this.m_position += 1L;
					obj = this.ReadInField(1);
					this.SkipTrailingWhiteSpace();
				}
				else if (num == 35)
				{
					string text = this.InputStr();
					obj = this.ParseInputString(ref text);
				}
				else
				{
					string value = this.ReadInField(3);
					obj = Conversion.ParseInputField(value, VariantType.Empty);
					this.SkipTrailingWhiteSpace();
				}
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0003640C File Offset: 0x0003540C
		internal override void Input(ref bool Value)
		{
			string text = this.InputStr();
			Value = BooleanType.FromObject(this.ParseInputString(ref text));
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00036430 File Offset: 0x00035430
		internal override void Input(ref byte Value)
		{
			Value = ByteType.FromObject(this.InputNum(VariantType.Byte));
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00036444 File Offset: 0x00035444
		internal override void Input(ref short Value)
		{
			Value = ShortType.FromObject(this.InputNum(VariantType.Short));
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00036454 File Offset: 0x00035454
		internal override void Input(ref int Value)
		{
			Value = IntegerType.FromObject(this.InputNum(VariantType.Integer));
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00036464 File Offset: 0x00035464
		internal override void Input(ref long Value)
		{
			Value = LongType.FromObject(this.InputNum(VariantType.Long));
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00036478 File Offset: 0x00035478
		internal override void Input(ref char Value)
		{
			string text = this.InputStr();
			if (text.Length > 0)
			{
				Value = text[0];
			}
			else
			{
				Value = '\0';
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000364A4 File Offset: 0x000354A4
		internal override void Input(ref float Value)
		{
			Value = SingleType.FromObject(this.InputNum(VariantType.Single), Utils.GetInvariantCultureInfo().NumberFormat);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000364C0 File Offset: 0x000354C0
		internal override void Input(ref double Value)
		{
			Value = DoubleType.FromObject(this.InputNum(VariantType.Double), Utils.GetInvariantCultureInfo().NumberFormat);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000364DC File Offset: 0x000354DC
		internal override void Input(ref decimal Value)
		{
			Value = DecimalType.FromObject(this.InputNum(VariantType.Decimal), Utils.GetInvariantCultureInfo().NumberFormat);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000364FC File Offset: 0x000354FC
		internal override void Input(ref string Value)
		{
			Value = this.InputStr();
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00036508 File Offset: 0x00035508
		internal override void Input(ref DateTime Value)
		{
			string text = this.InputStr();
			Value = DateType.FromObject(this.ParseInputString(ref text));
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00036530 File Offset: 0x00035530
		internal override long LOC()
		{
			return checked(this.m_position + 127L) / 128L;
		}
	}
}
