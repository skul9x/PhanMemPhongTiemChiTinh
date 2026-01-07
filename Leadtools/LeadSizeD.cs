using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	// Token: 0x0200033E RID: 830
	[TypeConverter(typeof(LeadSizeDConverter))]
	[DataContract(Name = "LeadSizeD")]
	[Serializable]
	public struct LeadSizeD : IFormattable
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x00020500 File Offset: 0x0001F900
		public LeadSizeD(double width, double height)
		{
			if (width >= 0.0 && height >= 0.0)
			{
				this._width = width;
				this._height = height;
				return;
			}
			throw new ArgumentException(LeadSizeD.b);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00020540 File Offset: 0x0001F940
		public static LeadSizeD Create(double width, double height)
		{
			if (width >= 0.0 && height >= 0.0)
			{
				return new LeadSizeD
				{
					_width = width,
					_height = height
				};
			}
			throw new ArgumentException(LeadSizeD.b);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0002058C File Offset: 0x0001F98C
		public LeadSizeD Clone()
		{
			return new LeadSizeD
			{
				_width = this._width,
				_height = this._height
			};
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x000205BC File Offset: 0x0001F9BC
		public static LeadSizeD Empty
		{
			get
			{
				return LeadSizeD.c;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x000248E4 File Offset: 0x00023CE4
		[XmlIgnore]
		[Browsable(false)]
		public bool IsEmpty
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((this._width >= 0.0) ? 0 : 1) != 0;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x000205D0 File Offset: 0x0001F9D0
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x000205E4 File Offset: 0x0001F9E4
		[DataMember(Name = "width", IsRequired = true, Order = 0)]
		public double Width
		{
			get
			{
				return this._width;
			}
			set
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					throw new InvalidOperationException(LeadSizeD.a);
				}
				if (value < 0.0)
				{
					throw new ArgumentException(LeadSizeD.b);
				}
				this._width = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00020634 File Offset: 0x0001FA34
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00020648 File Offset: 0x0001FA48
		[DataMember(Name = "height", IsRequired = true, Order = 1)]
		public double Height
		{
			get
			{
				return this._height;
			}
			set
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					throw new InvalidOperationException(LeadSizeD.a);
				}
				if (value < 0.0)
				{
					throw new ArgumentException(LeadSizeD.b);
				}
				this._height = value;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00024950 File Offset: 0x00023D50
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Equals(LeadSizeD value)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				return ((value._width >= 0.0) ? 0 : 1) != 0;
			}
			double width = value._width;
			double width2 = this._width;
			int num;
			if (LeadDoubleTools.AreClose(width2, width))
			{
				double height = value._height;
				double height2 = this._height;
				if (LeadDoubleTools.AreClose(height2, height))
				{
					num = 1;
					goto IL_68;
				}
			}
			num = 0;
			IL_68:
			return (byte)num != 0;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x000206C4 File Offset: 0x0001FAC4
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadSizeD))
			{
				LeadSizeD value = (LeadSizeD)obj;
				return this.Equals(value);
			}
			return false;
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00024908 File Offset: 0x00023D08
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadSizeD size1, LeadSizeD size2)
		{
			if (((size1._width >= 0.0) ? 0 : 1) != 0)
			{
				return ((size2._width >= 0.0) ? 0 : 1) != 0;
			}
			return LeadDoubleTools.AreCloseSizes(size1, size2);
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00020698 File Offset: 0x0001FA98
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadSizeD size1, LeadSizeD size2)
		{
			return LeadSizeD.Equals(size1, size2);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000206AC File Offset: 0x0001FAAC
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadSizeD size1, LeadSizeD size2)
		{
			return ((!LeadSizeD.Equals(size1, size2)) ? 1 : 0) != 0;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x000206FC File Offset: 0x0001FAFC
		public sealed override int GetHashCode()
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				return 0;
			}
			double width = this._width;
			double height = this._height;
			return height.GetHashCode() ^ width.GetHashCode();
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00020740 File Offset: 0x0001FB40
		public static LeadSizeD Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			LeadSizeD result = default(LeadSizeD);
			if (value == "Empty")
			{
				result = LeadSizeD.c;
			}
			else
			{
				double num = Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
				double num2 = Convert.ToDouble(value, invariantEnglishUS);
				if (num2 < 0.0 || num < 0.0)
				{
					throw new ArgumentException(LeadSizeD.b);
				}
				LeadSizeD leadSizeD;
				leadSizeD._width = num2;
				leadSizeD._height = num;
				result = leadSizeD;
			}
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002080C File Offset: 0x0001FC0C
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x000207F4 File Offset: 0x0001FBF4
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x000207DC File Offset: 0x0001FBDC
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00020824 File Offset: 0x0001FC24
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				return "Empty";
			}
			char numericListSeparator = LeadTokenizerHelper.GetNumericListSeparator(provider);
			string[] values = new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				numericListSeparator,
				this._width,
				this._height
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x000208B8 File Offset: 0x0001FCB8
		public static explicit operator LeadPointD(LeadSizeD size)
		{
			LeadPointD result = new LeadPointD(size._width, size._height);
			return result;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x000249C8 File Offset: 0x00023DC8
		private static LeadSizeD a()
		{
			return new LeadSizeD
			{
				_width = double.NegativeInfinity,
				_height = double.NegativeInfinity
			};
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x000208DC File Offset: 0x0001FCDC
		public LeadSize ToLeadSize()
		{
			if (((this._width >= 0.0) ? 0 : 1) == 0)
			{
				double height = this._height;
				int height2;
				if (height < 0.0)
				{
					height2 = (int)(height - 0.5);
				}
				else
				{
					height2 = (int)(height + 0.5);
				}
				double width = this._width;
				int width2;
				if (width < 0.0)
				{
					width2 = (int)(width - 0.5);
				}
				else
				{
					width2 = (int)(width + 0.5);
				}
				LeadSize result = new LeadSize(width2, height2);
				return result;
			}
			LeadSize result2 = new LeadSize(0, 0);
			return result2;
		}

		// Token: 0x04000BAF RID: 2991
		private static readonly string a = "Cannot modify empty LeadSizeD";

		// Token: 0x04000BB0 RID: 2992
		private static readonly string b = "Width or Height of LeadSizeD cannot be negative";

		// Token: 0x04000BB1 RID: 2993
		private static readonly LeadSizeD c = new LeadSizeD
		{
			_width = double.NegativeInfinity,
			_height = double.NegativeInfinity
		};

		// Token: 0x04000BB2 RID: 2994
		internal double _width;

		// Token: 0x04000BB3 RID: 2995
		internal double _height;
	}
}
