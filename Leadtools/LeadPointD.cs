using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	// Token: 0x0200033C RID: 828
	[TypeConverter(typeof(LeadPointDConverter))]
	[DataContract(Name = "LeadPointD")]
	[Serializable]
	public struct LeadPointD : IFormattable
	{
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0001FFF4 File Offset: 0x0001F3F4
		public static LeadPointD Empty
		{
			get
			{
				return LeadPointD.b;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0002460C File Offset: 0x00023A0C
		[Browsable(false)]
		[XmlIgnore]
		public bool IsEmpty
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				int num;
				if (double.IsNaN(this._x) && double.IsNaN(this._y))
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
				return (byte)num != 0;
			}
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x00020008 File Offset: 0x0001F408
		public LeadPointD(double x, double y)
		{
			this._x = x;
			this._y = y;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00020024 File Offset: 0x0001F424
		public static LeadPointD Create(double x, double y)
		{
			return new LeadPointD
			{
				_x = x,
				_y = y
			};
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0002004C File Offset: 0x0001F44C
		public LeadPointD Clone()
		{
			int num;
			if (double.IsNaN(this._x) && double.IsNaN(this._y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			if ((byte)num != 0)
			{
				return LeadPointD.b;
			}
			return new LeadPointD
			{
				_x = this._x,
				_y = this._y
			};
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000200A8 File Offset: 0x0001F4A8
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x000200BC File Offset: 0x0001F4BC
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				int num;
				if (double.IsNaN(this._x) && double.IsNaN(this._y))
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
				if ((byte)num != 0)
				{
					throw new InvalidOperationException(LeadPointD.a);
				}
				this._x = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00020100 File Offset: 0x0001F500
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x00020114 File Offset: 0x0001F514
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				int num;
				if (double.IsNaN(this._x) && double.IsNaN(this._y))
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
				if ((byte)num != 0)
				{
					throw new InvalidOperationException(LeadPointD.a);
				}
				this._y = value;
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0002469C File Offset: 0x00023A9C
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Equals(LeadPointD value)
		{
			double x = value._x;
			double x2 = this._x;
			int num;
			if (LeadDoubleTools.AreClose(x2, x))
			{
				double y = value._y;
				double y2 = this._y;
				if (LeadDoubleTools.AreClose(y2, y))
				{
					num = 1;
					goto IL_38;
				}
			}
			num = 0;
			IL_38:
			return (byte)num != 0;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00020184 File Offset: 0x0001F584
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadPointD))
			{
				LeadPointD value = (LeadPointD)obj;
				return this.Equals(value);
			}
			return false;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0002463C File Offset: 0x00023A3C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadPointD point1, LeadPointD point2)
		{
			int num;
			if (double.IsNaN(point1._x) && double.IsNaN(point1._y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			if ((byte)num != 0)
			{
				int num2;
				if (double.IsNaN(point2._x) && double.IsNaN(point2._y))
				{
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
				return (byte)num2 != 0;
			}
			return LeadDoubleTools.AreClosePoints(point1, point2);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00020158 File Offset: 0x0001F558
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadPointD point1, LeadPointD point2)
		{
			return LeadPointD.Equals(point1, point2);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002016C File Offset: 0x0001F56C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadPointD point1, LeadPointD point2)
		{
			return ((!LeadPointD.Equals(point1, point2)) ? 1 : 0) != 0;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x000201BC File Offset: 0x0001F5BC
		public sealed override int GetHashCode()
		{
			double x = this._x;
			double y = this._y;
			return y.GetHashCode() ^ x.GetHashCode();
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000201E8 File Offset: 0x0001F5E8
		public static LeadPointD Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			double y = Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS);
			LeadPointD result;
			result._x = Convert.ToDouble(value, invariantEnglishUS);
			result._y = y;
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00020268 File Offset: 0x0001F668
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00020250 File Offset: 0x0001F650
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00020238 File Offset: 0x0001F638
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00020280 File Offset: 0x0001F680
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			int num;
			if (double.IsNaN(this._x) && double.IsNaN(this._y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			if ((byte)num != 0)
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
				this._x,
				this._y
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00020320 File Offset: 0x0001F720
		public void Offset(double offsetX, double offsetY)
		{
			this._x += offsetX;
			this._y += offsetY;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0002474C File Offset: 0x00023B4C
		public static LeadPointD operator *(LeadPointD point, LeadMatrix matrix)
		{
			return matrix.MultiplyPoint(point);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0002474C File Offset: 0x00023B4C
		public static LeadPointD Multiply(LeadPointD point, LeadMatrix matrix)
		{
			return matrix.MultiplyPoint(point);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0002471C File Offset: 0x00023B1C
		public static explicit operator LeadSizeD(LeadPointD point)
		{
			LeadSizeD result = new LeadSizeD(Math.Abs(point._x), Math.Abs(point._y));
			return result;
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x000246E4 File Offset: 0x00023AE4
		private static LeadPointD a()
		{
			return new LeadPointD
			{
				_x = double.NaN,
				_y = double.NaN
			};
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0002034C File Offset: 0x0001F74C
		public LeadPoint ToLeadPoint()
		{
			int num;
			if (double.IsNaN(this._x) && double.IsNaN(this._y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			if ((byte)num == 0)
			{
				double y = this._y;
				int y2;
				if (y < 0.0)
				{
					y2 = (int)(y - 0.5);
				}
				else
				{
					y2 = (int)(y + 0.5);
				}
				double x = this._x;
				int x2;
				if (x < 0.0)
				{
					x2 = (int)(x - 0.5);
				}
				else
				{
					x2 = (int)(x + 0.5);
				}
				LeadPoint result = new LeadPoint(x2, y2);
				return result;
			}
			LeadPoint result2 = new LeadPoint(0, 0);
			return result2;
		}

		// Token: 0x04000BAB RID: 2987
		private static readonly string a = "Cannot modify empty LeadPointD";

		// Token: 0x04000BAC RID: 2988
		internal double _x;

		// Token: 0x04000BAD RID: 2989
		internal double _y;

		// Token: 0x04000BAE RID: 2990
		private static readonly LeadPointD b = new LeadPointD
		{
			_x = double.NaN,
			_y = double.NaN
		};
	}
}
