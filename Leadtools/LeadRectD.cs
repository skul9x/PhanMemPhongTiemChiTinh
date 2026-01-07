using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	// Token: 0x02000340 RID: 832
	[TypeConverter(typeof(LeadRectDConverter))]
	[DataContract(Name = "LeadRectD")]
	[Serializable]
	public struct LeadRectD : IFormattable
	{
		// Token: 0x06000DD0 RID: 3536 RVA: 0x00020BE0 File Offset: 0x0001FFE0
		public LeadRectD(LeadSizeD size)
		{
			if (((size._width >= 0.0) ? 0 : 1) != 0)
			{
				LeadRectD leadRectD = LeadRectD.c;
				this._x = leadRectD._x;
				this._y = leadRectD._y;
				this._width = leadRectD._width;
				this._height = leadRectD._height;
			}
			else
			{
				this._y = 0.0;
				this._x = 0.0;
				this._width = size._width;
				this._height = size._height;
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00020B44 File Offset: 0x0001FF44
		public LeadRectD(LeadPointD point1, LeadPointD point2)
		{
			this._x = Math.Min(point1._x, point2._x);
			this._y = Math.Min(point1._y, point2._y);
			this._width = Math.Max(Math.Max(point1._x, point2._x) - this._x, 0.0);
			this._height = Math.Max(Math.Max(point1._y, point2._y) - this._y, 0.0);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00020AF4 File Offset: 0x0001FEF4
		public LeadRectD(double x, double y, double width, double height)
		{
			if (width >= 0.0 && height >= 0.0)
			{
				this._x = x;
				this._y = y;
				this._width = width;
				this._height = height;
				return;
			}
			throw new ArgumentException(LeadRectD.b);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00020A5C File Offset: 0x0001FE5C
		public LeadRectD(LeadPointD location, LeadSizeD size)
		{
			if (((size._width >= 0.0) ? 0 : 1) != 0)
			{
				LeadRectD leadRectD = LeadRectD.c;
				this._x = leadRectD._x;
				this._y = leadRectD._y;
				this._width = leadRectD._width;
				this._height = leadRectD._height;
			}
			else
			{
				this._x = location._x;
				this._y = location._y;
				this._width = size._width;
				this._height = size._height;
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00020C7C File Offset: 0x0002007C
		public static LeadRectD Create(double x, double y, double width, double height)
		{
			if (width >= 0.0 && height >= 0.0)
			{
				return new LeadRectD
				{
					_x = x,
					_y = y,
					_width = width,
					_height = height
				};
			}
			throw new ArgumentException(LeadRectD.b);
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00020CD8 File Offset: 0x000200D8
		public static LeadRectD FromLTRB(double left, double top, double right, double bottom)
		{
			double x;
			double num;
			if (right >= left)
			{
				x = left;
				num = right - left;
			}
			else
			{
				x = right;
				num = left - right;
			}
			double y;
			double num2;
			if (bottom >= top)
			{
				y = top;
				num2 = bottom - top;
			}
			else
			{
				y = bottom;
				num2 = top - bottom;
			}
			if (num >= 0.0 && num2 >= 0.0)
			{
				LeadRectD result;
				result._x = x;
				result._y = y;
				result._width = num;
				result._height = num2;
				return result;
			}
			throw new ArgumentException(LeadRectD.b);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00020D54 File Offset: 0x00020154
		public LeadRectD Clone()
		{
			return new LeadRectD
			{
				_x = this._x,
				_y = this._y,
				_width = this._width,
				_height = this._height
			};
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00020DA0 File Offset: 0x000201A0
		private void a(LeadRectD A_1)
		{
			this._x = A_1._x;
			this._y = A_1._y;
			this._width = A_1._width;
			this._height = A_1._height;
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00020DE4 File Offset: 0x000201E4
		public static LeadRectD Empty
		{
			get
			{
				return LeadRectD.c;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00024764 File Offset: 0x00023B64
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00020DF8 File Offset: 0x000201F8
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x00020E1C File Offset: 0x0002021C
		[XmlIgnore]
		[Browsable(false)]
		public LeadPointD Location
		{
			get
			{
				LeadPointD result = new LeadPointD(this._x, this._y);
				return result;
			}
			set
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					throw new InvalidOperationException(LeadRectD.a);
				}
				this._x = value._x;
				this._y = value._y;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00020E68 File Offset: 0x00020268
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x00020EA8 File Offset: 0x000202A8
		[Browsable(false)]
		[XmlIgnore]
		public LeadSizeD Size
		{
			get
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					return LeadSizeD.Empty;
				}
				LeadSizeD result = new LeadSizeD(this._width, this._height);
				return result;
			}
			set
			{
				if (((value._width >= 0.0) ? 0 : 1) != 0)
				{
					LeadRectD leadRectD = LeadRectD.c;
					this._x = leadRectD._x;
					this._y = leadRectD._y;
					this._width = leadRectD._width;
					this._height = leadRectD._height;
				}
				else
				{
					if (((this._width >= 0.0) ? 0 : 1) != 0)
					{
						throw new InvalidOperationException(LeadRectD.a);
					}
					this._width = value._width;
					this._height = value._height;
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00021094 File Offset: 0x00020494
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00020F48 File Offset: 0x00020348
		[DataMember(Name = "x", IsRequired = true, Order = 0)]
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					throw new InvalidOperationException(LeadRectD.a);
				}
				this._x = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00020F80 File Offset: 0x00020380
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x00020F94 File Offset: 0x00020394
		[DataMember(Name = "y", IsRequired = true, Order = 1)]
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					throw new InvalidOperationException(LeadRectD.a);
				}
				this._y = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00020FCC File Offset: 0x000203CC
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x00020FE0 File Offset: 0x000203E0
		[DataMember(Name = "width", IsRequired = true, Order = 2)]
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
					throw new InvalidOperationException(LeadRectD.a);
				}
				if (value < 0.0)
				{
					throw new ArgumentException(LeadRectD.b);
				}
				this._width = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00021030 File Offset: 0x00020430
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00021044 File Offset: 0x00020444
		[DataMember(Name = "height", IsRequired = true, Order = 3)]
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
					throw new InvalidOperationException(LeadRectD.a);
				}
				if (value < 0.0)
				{
					throw new ArgumentException(LeadRectD.b);
				}
				this._height = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00021094 File Offset: 0x00020494
		[Browsable(false)]
		[XmlIgnore]
		public double Left
		{
			get
			{
				return this._x;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00020F80 File Offset: 0x00020380
		[Browsable(false)]
		[XmlIgnore]
		public double Top
		{
			get
			{
				return this._y;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000210A8 File Offset: 0x000204A8
		[XmlIgnore]
		[Browsable(false)]
		public double Right
		{
			get
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					return double.NegativeInfinity;
				}
				return this._width + this._x;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x000210E4 File Offset: 0x000204E4
		[XmlIgnore]
		[Browsable(false)]
		public double Bottom
		{
			get
			{
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					return double.NegativeInfinity;
				}
				return this._height + this._y;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00020DF8 File Offset: 0x000201F8
		[XmlIgnore]
		[Browsable(false)]
		public LeadPointD TopLeft
		{
			get
			{
				LeadPointD result = new LeadPointD(this._x, this._y);
				return result;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00021120 File Offset: 0x00020520
		[XmlIgnore]
		[Browsable(false)]
		public LeadPointD TopRight
		{
			get
			{
				double y = this._y;
				double x;
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					x = double.NegativeInfinity;
				}
				else
				{
					x = this._width + this._x;
				}
				LeadPointD result = new LeadPointD(x, y);
				return result;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00021170 File Offset: 0x00020570
		[XmlIgnore]
		[Browsable(false)]
		public LeadPointD BottomLeft
		{
			get
			{
				double y;
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					y = double.NegativeInfinity;
				}
				else
				{
					y = this._height + this._y;
				}
				LeadPointD result = new LeadPointD(this._x, y);
				return result;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x000211C0 File Offset: 0x000205C0
		[XmlIgnore]
		[Browsable(false)]
		public LeadPointD BottomRight
		{
			get
			{
				double width = this._width;
				double y;
				if (((width >= 0.0) ? 0 : 1) != 0)
				{
					y = double.NegativeInfinity;
				}
				else
				{
					y = this._height + this._y;
				}
				double x;
				if (((width >= 0.0) ? 0 : 1) != 0)
				{
					x = double.NegativeInfinity;
				}
				else
				{
					x = this._width + this._x;
				}
				LeadPointD result = new LeadPointD(x, y);
				return result;
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x000247D0 File Offset: 0x00023BD0
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Equals(LeadRectD value)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				return ((value._width >= 0.0) ? 0 : 1) != 0;
			}
			double x = value._x;
			double x2 = this._x;
			int num;
			if (LeadDoubleTools.AreClose(x2, x))
			{
				double y = value._y;
				double y2 = this._y;
				if (LeadDoubleTools.AreClose(y2, y))
				{
					double width = value._width;
					double width2 = this._width;
					if (LeadDoubleTools.AreClose(width2, width))
					{
						double height = value._height;
						double height2 = this._height;
						if (LeadDoubleTools.AreClose(height2, height))
						{
							num = 1;
							goto IL_A0;
						}
					}
				}
			}
			num = 0;
			IL_A0:
			return (byte)num != 0;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00021264 File Offset: 0x00020664
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadRectD))
			{
				LeadRectD value = (LeadRectD)obj;
				return this.Equals(value);
			}
			return false;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00024788 File Offset: 0x00023B88
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadRectD rect1, LeadRectD rect2)
		{
			if (((rect1._width >= 0.0) ? 0 : 1) != 0)
			{
				return ((rect2._width >= 0.0) ? 0 : 1) != 0;
			}
			return LeadDoubleTools.AreCloseRects(rect1, rect2);
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00021238 File Offset: 0x00020638
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadRectD rect1, LeadRectD rect2)
		{
			return LeadRectD.Equals(rect1, rect2);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0002124C File Offset: 0x0002064C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadRectD rect1, LeadRectD rect2)
		{
			return ((!LeadRectD.Equals(rect1, rect2)) ? 1 : 0) != 0;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0002129C File Offset: 0x0002069C
		public sealed override int GetHashCode()
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				return 0;
			}
			double x = this._x;
			double y = this._y;
			double width = this._width;
			double height = this._height;
			int num = height.GetHashCode() ^ width.GetHashCode();
			int num2 = y.GetHashCode() ^ num;
			return x.GetHashCode() ^ num2;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00021304 File Offset: 0x00020704
		public static LeadRectD Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			LeadRectD result = default(LeadRectD);
			if (value == "Empty")
			{
				result = LeadRectD.c;
			}
			else
			{
				LeadRectD leadRectD = new LeadRectD(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				result = leadRectD;
			}
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x000213B0 File Offset: 0x000207B0
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00021398 File Offset: 0x00020798
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00021380 File Offset: 0x00020780
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000213C8 File Offset: 0x000207C8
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
				"}{0}{3:",
				format,
				"}{0}{4:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._width,
				this._height
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00021490 File Offset: 0x00020890
		[return: MarshalAs(UnmanagedType.U1)]
		public bool ContainsPoint(LeadPointD point)
		{
			double y = point._y;
			double x = point._x;
			int num;
			if (((this._width >= 0.0) ? 0 : 1) == 0 && this.a(x, y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x000214D8 File Offset: 0x000208D8
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Contains(double x, double y)
		{
			int num;
			if (((this._width >= 0.0) ? 0 : 1) == 0 && this.a(x, y))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00021510 File Offset: 0x00020910
		[return: MarshalAs(UnmanagedType.U1)]
		public bool ContainsRect(LeadRectD rect)
		{
			int num;
			if (((this._width >= 0.0) ? 0 : 1) == 0 && ((rect._width >= 0.0) ? 0 : 1) == 0)
			{
				double x = this._x;
				double x2 = rect._x;
				if (x <= x2)
				{
					double y = this._y;
					double y2 = rect._y;
					if (y <= y2 && this._width + x >= rect._width + x2 && this._height + y >= rect._height + y2)
					{
						num = 1;
						goto IL_86;
					}
				}
			}
			num = 0;
			IL_86:
			return (byte)num != 0;
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x000215A8 File Offset: 0x000209A8
		[return: MarshalAs(UnmanagedType.U1)]
		public bool IntersectsWith(LeadRectD rect)
		{
			int num;
			if (((this._width >= 0.0) ? 0 : 1) == 0 && ((rect._width >= 0.0) ? 0 : 1) == 0 && rect._x <= this.Right && rect.Right >= this._x && rect._y <= this.Bottom && rect.Bottom >= this._y)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0002162C File Offset: 0x00020A2C
		public void Intersect(LeadRectD rect)
		{
			if (!this.IntersectsWith(rect))
			{
				LeadRectD leadRectD = LeadRectD.c;
				this._x = leadRectD._x;
				this._y = leadRectD._y;
				this._width = leadRectD._width;
				this._height = leadRectD._height;
			}
			else
			{
				double x = rect._x;
				double x2 = this._x;
				double num = Math.Max(x2, x);
				double y = rect._y;
				double y2 = this._y;
				double num2 = Math.Max(y2, y);
				double val;
				if (((rect._width >= 0.0) ? 0 : 1) != 0)
				{
					val = double.NegativeInfinity;
				}
				else
				{
					val = rect._x + rect._width;
				}
				double val2;
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					val2 = double.NegativeInfinity;
				}
				else
				{
					val2 = this._x + this._width;
				}
				this._width = Math.Max(Math.Min(val2, val) - num, 0.0);
				double val3;
				if (((rect._width >= 0.0) ? 0 : 1) != 0)
				{
					val3 = double.NegativeInfinity;
				}
				else
				{
					val3 = rect._y + rect._height;
				}
				double val4;
				if (((this._width >= 0.0) ? 0 : 1) != 0)
				{
					val4 = double.NegativeInfinity;
				}
				else
				{
					val4 = this._y + this._height;
				}
				this._height = Math.Max(Math.Min(val4, val3) - num2, 0.0);
				this._x = num;
				this._y = num2;
			}
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x000217D4 File Offset: 0x00020BD4
		public static LeadRectD IntersectRects(LeadRectD rect1, LeadRectD rect2)
		{
			rect1.Intersect(rect2);
			return rect1;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x000219A4 File Offset: 0x00020DA4
		public static LeadRectD Union(LeadRectD rect, LeadPointD point)
		{
			LeadRectD rect2 = new LeadRectD(point, point);
			rect.Union(rect2);
			return rect;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00021984 File Offset: 0x00020D84
		public void Union(LeadPointD point)
		{
			LeadRectD rect = new LeadRectD(point, point);
			this.Union(rect);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x000217EC File Offset: 0x00020BEC
		public void Union(LeadRectD rect)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				LeadRectD leadRectD = rect;
				this._x = leadRectD._x;
				this._y = leadRectD._y;
				this._width = leadRectD._width;
				this._height = leadRectD._height;
			}
			else if (((rect._width >= 0.0) ? 0 : 1) == 0)
			{
				double x = rect._x;
				double x2 = this._x;
				double num = Math.Min(x2, x);
				double y = rect._y;
				double y2 = this._y;
				double num2 = Math.Min(y2, y);
				if (rect._width != double.PositiveInfinity && this._width != double.PositiveInfinity)
				{
					double num3 = Math.Max(this.Right, rect.Right);
					this._width = Math.Max(num3 - num, 0.0);
				}
				else
				{
					this._width = double.PositiveInfinity;
				}
				if (rect._height != double.PositiveInfinity && this._height != double.PositiveInfinity)
				{
					double num4 = Math.Max(this.Bottom, rect.Bottom);
					this._height = Math.Max(num4 - num2, 0.0);
				}
				else
				{
					this._height = double.PositiveInfinity;
				}
				this._x = num;
				this._y = num2;
			}
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0002196C File Offset: 0x00020D6C
		public static LeadRectD UnionRects(LeadRectD rect1, LeadRectD rect2)
		{
			rect1.Union(rect2);
			return rect1;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x000219C4 File Offset: 0x00020DC4
		public void Offset(double offsetX, double offsetY)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				throw new InvalidOperationException(LeadRectD.a);
			}
			this._x += offsetX;
			this._y += offsetY;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00021A10 File Offset: 0x00020E10
		public static LeadRectD OffsetRect(LeadRectD rect, double offsetX, double offsetY)
		{
			rect.Offset(offsetX, offsetY);
			return rect;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00021A28 File Offset: 0x00020E28
		public void InflateSize(LeadSizeD size)
		{
			this.Inflate(size._width, size._height);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00021A4C File Offset: 0x00020E4C
		public void Inflate(double width, double height)
		{
			if (((this._width >= 0.0) ? 0 : 1) != 0)
			{
				throw new InvalidOperationException(LeadRectD.a);
			}
			this._x -= width;
			this._y -= height;
			double num = this._width + width + width;
			this._width = num;
			double num2 = this._height + height + height;
			this._height = num2;
			if (num < 0.0 || num2 < 0.0)
			{
				this.a(LeadRectD.c);
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00021AE0 File Offset: 0x00020EE0
		public static LeadRectD InflateRects(LeadRectD rect, LeadSizeD size)
		{
			rect.Inflate(size._width, size._height);
			return rect;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00021B04 File Offset: 0x00020F04
		public static LeadRectD InflateRect(LeadRectD rect, double width, double height)
		{
			rect.Inflate(width, height);
			return rect;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00024880 File Offset: 0x00023C80
		public static LeadRectD TransformRect(LeadRectD rect, LeadMatrix matrix)
		{
			return LeadMatrixUtil.TransformRect(rect, matrix);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00024894 File Offset: 0x00023C94
		public void Transform(LeadMatrix matrix)
		{
			LeadRectD leadRectD = LeadMatrixUtil.TransformRect(this.Clone(), matrix);
			this._x = leadRectD._x;
			this._y = leadRectD._y;
			this._width = leadRectD._width;
			this._height = leadRectD._height;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00021B1C File Offset: 0x00020F1C
		public void Scale(double scaleX, double scaleY)
		{
			if (((this._width >= 0.0) ? 0 : 1) == 0)
			{
				double num = this._x * scaleX;
				this._x = num;
				double num2 = this._y * scaleY;
				this._y = num2;
				double num3 = this._width * scaleX;
				this._width = num3;
				double num4 = this._height * scaleY;
				this._height = num4;
				if (scaleX < 0.0)
				{
					this._x = num3 + num;
					this._width = num3 * -1.0;
				}
				if (scaleY < 0.0)
				{
					this._y = num4 + num2;
					this._height = num4 * -1.0;
				}
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00021BD0 File Offset: 0x00020FD0
		[return: MarshalAs(UnmanagedType.U1)]
		private bool a(double A_1, double A_2)
		{
			double x = this._x;
			int num;
			if (A_1 >= x && A_1 - this._width <= x)
			{
				double y = this._y;
				if (A_2 >= y && A_2 - this._height <= y)
				{
					num = 1;
					goto IL_32;
				}
			}
			num = 0;
			IL_32:
			return (byte)num != 0;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00021C14 File Offset: 0x00021014
		private static LeadRectD a()
		{
			return new LeadRectD
			{
				_x = double.PositiveInfinity,
				_y = double.PositiveInfinity,
				_width = double.NegativeInfinity,
				_height = double.NegativeInfinity
			};
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x00021C6C File Offset: 0x0002106C
		public LeadRect ToLeadRect()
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
				double y = this._y;
				int top;
				if (y < 0.0)
				{
					top = (int)(y - 0.5);
				}
				else
				{
					top = (int)(y + 0.5);
				}
				double x = this._x;
				int left;
				if (x < 0.0)
				{
					left = (int)(x - 0.5);
				}
				else
				{
					left = (int)(x + 0.5);
				}
				LeadRect result = new LeadRect(left, top, width2, height2);
				return result;
			}
			LeadRect result2 = new LeadRect(0, 0, 0, 0);
			return result2;
		}

		// Token: 0x04000BB4 RID: 2996
		private static readonly string a = "Cannot modify empty LeadRectD";

		// Token: 0x04000BB5 RID: 2997
		private static readonly string b = "Width or Height of LeadRectD cannot be negative";

		// Token: 0x04000BB6 RID: 2998
		private static readonly LeadRectD c = new LeadRectD
		{
			_x = double.PositiveInfinity,
			_y = double.PositiveInfinity,
			_width = double.NegativeInfinity,
			_height = double.NegativeInfinity
		};

		// Token: 0x04000BB7 RID: 2999
		internal double _x;

		// Token: 0x04000BB8 RID: 3000
		internal double _y;

		// Token: 0x04000BB9 RID: 3001
		internal double _width;

		// Token: 0x04000BBA RID: 3002
		internal double _height;
	}
}
