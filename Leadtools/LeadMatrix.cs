using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Leadtools.Internal;

namespace Leadtools
{
	// Token: 0x02000346 RID: 838
	[DataContract(Name = "LeadMatrix")]
	[TypeConverter(typeof(LeadMatrixConverter))]
	[Serializable]
	public struct LeadMatrix : IFormattable
	{
		// Token: 0x06000E3D RID: 3645 RVA: 0x00022560 File Offset: 0x00021960
		public LeadMatrix(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
		{
			this._m11 = m11;
			this._m12 = m12;
			this._m21 = m21;
			this._m22 = m22;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._type = 4U;
			this._padding = 0;
			this.a();
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000225B0 File Offset: 0x000219B0
		public static LeadMatrix Create(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
		{
			LeadMatrix result = default(LeadMatrix);
			result._m11 = m11;
			result._m12 = m12;
			result._m21 = m21;
			result._m22 = m22;
			result._offsetX = offsetX;
			result._offsetY = offsetY;
			result._type = 4U;
			result._padding = 0;
			result.a();
			return result;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00022610 File Offset: 0x00021A10
		public LeadMatrix Clone()
		{
			return new LeadMatrix
			{
				_m11 = this._m11,
				_m12 = this._m12,
				_m21 = this._m21,
				_m22 = this._m22,
				_offsetX = this._offsetX,
				_offsetY = this._offsetY,
				_type = this._type,
				_padding = 0
			};
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0002268C File Offset: 0x00021A8C
		private void a(LeadMatrix A_1)
		{
			this._m11 = A_1._m11;
			this._m12 = A_1._m12;
			this._m21 = A_1._m21;
			this._m22 = A_1._m22;
			this._offsetX = A_1._offsetX;
			this._offsetY = A_1._offsetY;
			this._type = A_1._type;
			this._padding = 0;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x000226FC File Offset: 0x00021AFC
		public static LeadMatrix Identity
		{
			get
			{
				return LeadMatrix.b;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00022710 File Offset: 0x00021B10
		[Browsable(false)]
		[XmlIgnore]
		public bool IsIdentity
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				int num;
				if (this._type != 0U && (this._m11 != 1.0 || this._m12 != 0.0 || this._m21 != 0.0 || this._m22 != 1.0 || this._offsetX != 0.0 || this._offsetY != 0.0))
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
				return (byte)num != 0;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00022794 File Offset: 0x00021B94
		[Browsable(false)]
		[XmlIgnore]
		public double Determinant
		{
			get
			{
				uint type = this._type;
				if (type <= 1U)
				{
					return 1.0;
				}
				if (type <= 3U)
				{
					return this._m22 * this._m11;
				}
				return this._m22 * this._m11 - this._m21 * this._m12;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00023A60 File Offset: 0x00022E60
		[Browsable(false)]
		[XmlIgnore]
		public bool HasInverse
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((!LeadDoubleTools.IsZero(this.Determinant)) ? 1 : 0) != 0;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000227E4 File Offset: 0x00021BE4
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x0002280C File Offset: 0x00021C0C
		[DataMember(Name = "m11", IsRequired = true, Order = 0)]
		public double M11
		{
			get
			{
				if (this._type == 0U)
				{
					return 1.0;
				}
				return this._m11;
			}
			set
			{
				uint type = this._type;
				if (type == 0U)
				{
					this._m11 = value;
					this._m12 = 0.0;
					this._m21 = 0.0;
					this._m22 = 1.0;
					this._offsetX = 0.0;
					this._offsetY = 0.0;
					this._type = 2U;
				}
				else
				{
					this._m11 = value;
					if (type != 4U)
					{
						this._type = (type | 2U);
					}
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00022894 File Offset: 0x00021C94
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x000228BC File Offset: 0x00021CBC
		[DataMember(Name = "m12", IsRequired = true, Order = 0)]
		public double M12
		{
			get
			{
				if (this._type == 0U)
				{
					return 0.0;
				}
				return this._m12;
			}
			set
			{
				if (this._type == 0U)
				{
					this._m11 = 1.0;
					this._m12 = value;
					this._m21 = 0.0;
					this._m22 = 1.0;
					this._offsetX = 0.0;
					this._offsetY = 0.0;
					this._type = 4U;
				}
				else
				{
					this._m12 = value;
					this._type = 4U;
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0002293C File Offset: 0x00021D3C
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00022964 File Offset: 0x00021D64
		[DataMember(Name = "m21", IsRequired = true, Order = 0)]
		public double M21
		{
			get
			{
				if (this._type == 0U)
				{
					return 0.0;
				}
				return this._m21;
			}
			set
			{
				if (this._type == 0U)
				{
					this._m11 = 1.0;
					this._m12 = 0.0;
					this._m21 = value;
					this._m22 = 1.0;
					this._offsetX = 0.0;
					this._offsetY = 0.0;
					this._type = 4U;
				}
				else
				{
					this._m21 = value;
					this._type = 4U;
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x000229E4 File Offset: 0x00021DE4
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00022A0C File Offset: 0x00021E0C
		[DataMember(Name = "m22", IsRequired = true, Order = 0)]
		public double M22
		{
			get
			{
				if (this._type == 0U)
				{
					return 1.0;
				}
				return this._m22;
			}
			set
			{
				uint type = this._type;
				if (type == 0U)
				{
					this._m11 = 1.0;
					this._m12 = 0.0;
					this._m21 = 0.0;
					this._m22 = value;
					this._offsetX = 0.0;
					this._offsetY = 0.0;
					this._type = 2U;
				}
				else
				{
					this._m22 = value;
					if (type != 4U)
					{
						this._type = (type | 2U);
					}
				}
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00022A94 File Offset: 0x00021E94
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00022ABC File Offset: 0x00021EBC
		[DataMember(Name = "offsetX", IsRequired = true, Order = 0)]
		public double OffsetX
		{
			get
			{
				if (this._type == 0U)
				{
					return 0.0;
				}
				return this._offsetX;
			}
			set
			{
				uint type = this._type;
				if (type == 0U)
				{
					this._m11 = 1.0;
					this._m12 = 0.0;
					this._m21 = 0.0;
					this._m22 = 1.0;
					this._offsetX = value;
					this._offsetY = 0.0;
					this._type = 1U;
				}
				else
				{
					this._offsetX = value;
					if (type != 4U)
					{
						this._type = (type | 1U);
					}
				}
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00022B44 File Offset: 0x00021F44
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00022B6C File Offset: 0x00021F6C
		[DataMember(Name = "offsetY", IsRequired = true, Order = 0)]
		public double OffsetY
		{
			get
			{
				if (this._type == 0U)
				{
					return 0.0;
				}
				return this._offsetY;
			}
			set
			{
				uint type = this._type;
				if (type == 0U)
				{
					this._m11 = 1.0;
					this._m12 = 0.0;
					this._m21 = 0.0;
					this._m22 = 1.0;
					this._offsetX = 0.0;
					this._offsetY = value;
					this._type = 1U;
				}
				else
				{
					this._offsetY = value;
					if (type != 4U)
					{
						this._type = (type | 1U);
					}
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00022BF4 File Offset: 0x00021FF4
		private bool IsDistinguishedIdentity
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((this._type == 0U) ? 1 : 0) != 0;
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00022C0C File Offset: 0x0002200C
		public void SetIdentity()
		{
			this._type = 0U;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00022C20 File Offset: 0x00022020
		public static LeadMatrix operator *(LeadMatrix trans1, LeadMatrix trans2)
		{
			return LeadMatrixUtil.MultiplyMatrix(trans1, trans2);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x00022C20 File Offset: 0x00022020
		public static LeadMatrix Multiply(LeadMatrix trans1, LeadMatrix trans2)
		{
			return LeadMatrixUtil.MultiplyMatrix(trans1, trans2);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00022C34 File Offset: 0x00022034
		public void Append(LeadMatrix matrix)
		{
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00022C58 File Offset: 0x00022058
		public void Prepend(LeadMatrix matrix)
		{
			LeadMatrix matrix2 = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(matrix, matrix2);
			this.a(leadMatrix);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00023A7C File Offset: 0x00022E7C
		public void Rotate(double angle)
		{
			double num = angle;
			if (angle > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			LeadMatrix matrix = LeadMatrix.CreateRotationAtPointRadians(num * 0.017453292519943295, 0.0, 0.0);
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00023B0C File Offset: 0x00022F0C
		public void RotatePrepend(double angle)
		{
			double num = angle;
			if (angle > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateRotationAtPointRadians(num * 0.017453292519943295, 0.0, 0.0), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00023B9C File Offset: 0x00022F9C
		public void RotateAt(double angle, double centerX, double centerY)
		{
			double num = angle;
			if (angle > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			LeadMatrix matrix = LeadMatrix.CreateRotationAtPointRadians(num * 0.017453292519943295, centerX, centerY);
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x00023C1C File Offset: 0x0002301C
		public void RotateAtPrepend(double angle, double centerX, double centerY)
		{
			double num = angle;
			if (angle > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateRotationAtPointRadians(num * 0.017453292519943295, centerX, centerY), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00022C7C File Offset: 0x0002207C
		public void Scale(double scaleX, double scaleY)
		{
			LeadMatrix matrix = LeadMatrix.CreateScaling(scaleX, scaleY);
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00022CA8 File Offset: 0x000220A8
		public void ScalePrepend(double scaleX, double scaleY)
		{
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateScaling(scaleX, scaleY), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00022CD4 File Offset: 0x000220D4
		public void ScaleAt(double scaleX, double scaleY, double centerX, double centerY)
		{
			LeadMatrix matrix = LeadMatrix.CreateScalingAtPoint(scaleX, scaleY, centerX, centerY);
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00022D00 File Offset: 0x00022100
		public void ScaleAtPrepend(double scaleX, double scaleY, double centerX, double centerY)
		{
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateScalingAtPoint(scaleX, scaleY, centerX, centerY), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00023C9C File Offset: 0x0002309C
		public void Skew(double skewX, double skewY)
		{
			double num = skewX;
			if (skewX > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			double num2 = skewY;
			if (skewY > 360.0)
			{
				do
				{
					num2 -= 360.0;
				}
				while (num2 > 360.0);
			}
			if (num2 < 0.0)
			{
				do
				{
					num2 += 360.0;
				}
				while (num2 < 0.0);
			}
			LeadMatrix matrix = LeadMatrix.CreateSkewRadians(num * 0.017453292519943295, num2 * 0.017453292519943295);
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(this.Clone(), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00023D70 File Offset: 0x00023170
		public void SkewPrepend(double skewX, double skewY)
		{
			double num = skewX;
			if (skewX > 360.0)
			{
				do
				{
					num -= 360.0;
				}
				while (num > 360.0);
			}
			if (num < 0.0)
			{
				do
				{
					num += 360.0;
				}
				while (num < 0.0);
			}
			double num2 = skewY;
			if (skewY > 360.0)
			{
				do
				{
					num2 -= 360.0;
				}
				while (num2 > 360.0);
			}
			if (num2 < 0.0)
			{
				do
				{
					num2 += 360.0;
				}
				while (num2 < 0.0);
			}
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateSkewRadians(num * 0.017453292519943295, num2 * 0.017453292519943295), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00022D2C File Offset: 0x0002212C
		public void Translate(double offsetX, double offsetY)
		{
			uint type = this._type;
			if (type == 0U)
			{
				this._m11 = 1.0;
				this._m12 = 0.0;
				this._m21 = 0.0;
				this._m22 = 1.0;
				this._offsetX = offsetX;
				this._offsetY = offsetY;
				this._type = 1U;
			}
			else if (type == 4U)
			{
				this._offsetX += offsetX;
				this._offsetY += offsetY;
			}
			else
			{
				this._offsetX += offsetX;
				this._offsetY += offsetY;
				this._type = (type | 1U);
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00022DE0 File Offset: 0x000221E0
		public void TranslatePrepend(double offsetX, double offsetY)
		{
			LeadMatrix matrix = this.Clone();
			LeadMatrix leadMatrix = LeadMatrixUtil.MultiplyMatrix(LeadMatrix.CreateTranslation(offsetX, offsetY), matrix);
			this.a(leadMatrix);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00022E0C File Offset: 0x0002220C
		public LeadPointD Transform(LeadPointD point)
		{
			return this.MultiplyPoint(point);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00022E20 File Offset: 0x00022220
		public void TransformPoints(LeadPointD[] points)
		{
			if (points != null)
			{
				int num = 0;
				if (0 < points.Length)
				{
					do
					{
						LeadPointD leadPointD = this.MultiplyPoint(points[num]);
						points[num] = leadPointD;
						num++;
					}
					while (num < points.Length);
				}
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00022E64 File Offset: 0x00022264
		public LeadRectD TransformRect(LeadRectD rect)
		{
			return LeadMatrixUtil.TransformRect(rect, this);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00023E44 File Offset: 0x00023244
		public void Invert()
		{
			double determinant = this.Determinant;
			if (LeadDoubleTools.IsZero(determinant))
			{
				throw new InvalidOperationException(LeadMatrix.c);
			}
			uint type = this._type;
			if (type != 0U)
			{
				if (type != 1U)
				{
					if (type != 2U)
					{
						if (type != 3U)
						{
							double num = 1.0 / determinant;
							double m = this._m12;
							double offsetX = this._offsetX;
							double m2 = this._m11;
							double offsetY = this._offsetY;
							double m3 = this._m21;
							double m4 = this._m22;
							this.SetMatrix(m4 * num, -(m * num), -(m3 * num), m2 * num, (m3 * offsetY - m4 * offsetX) * num, (offsetX * m - offsetY * m2) * num, 4U);
						}
						else
						{
							double num2 = 1.0 / this._m11;
							this._m11 = num2;
							double num3 = 1.0 / this._m22;
							this._m22 = num3;
							this._offsetX = -(this._offsetX * num2);
							this._offsetY = -(this._offsetY * num3);
						}
					}
					else
					{
						this._m11 = 1.0 / this._m11;
						this._m22 = 1.0 / this._m22;
					}
				}
				else
				{
					this._offsetX = -this._offsetX;
					this._offsetY = -this._offsetY;
				}
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00022E80 File Offset: 0x00022280
		internal LeadPointD MultiplyVector(LeadPointD point)
		{
			LeadPointD leadPointD = point.Clone();
			LeadPointD result = leadPointD;
			uint type = this._type;
			if (type <= 1U)
			{
				return leadPointD;
			}
			if (type <= 3U)
			{
				result._x = this._m11 * result._x;
				result._y = this._m22 * result._y;
				return result;
			}
			double num = this._m21 * result._y;
			double x = result._x;
			double num2 = this._m12 * x;
			result._x = this._m11 * x + num;
			result._y = this._m22 * result._y + num2;
			return result;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00022F24 File Offset: 0x00022324
		internal LeadPointD MultiplyPoint(LeadPointD point)
		{
			LeadPointD leadPointD = point.Clone();
			LeadPointD result = leadPointD;
			uint type = this._type;
			if (type == 0U)
			{
				return leadPointD;
			}
			if (type == 1U)
			{
				result._x = this._offsetX + result._x;
				result._y = this._offsetY + result._y;
				return result;
			}
			if (type == 2U)
			{
				result._x = this._m11 * result._x;
				result._y = this._m22 * result._y;
				return result;
			}
			if (type != 3U)
			{
				double num = this._m21 * result._y + this._offsetX;
				double x = result._x;
				double num2 = this._m12 * x + this._offsetY;
				result._x = this._m11 * x + num;
				result._y = this._m22 * result._y + num2;
				return result;
			}
			result._x = this._m11 * result._x + this._offsetX;
			result._y = this._m22 * result._y + this._offsetY;
			return result;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0002304C File Offset: 0x0002244C
		internal static LeadMatrix CreateRotationRadians(double angle)
		{
			return LeadMatrix.CreateRotationAtPointRadians(angle, 0.0, 0.0);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00023074 File Offset: 0x00022474
		internal static LeadMatrix CreateRotationAtPointRadians(double angle, double centerX, double centerY)
		{
			LeadMatrix result = default(LeadMatrix);
			double num = Math.Sin(angle);
			double num2 = Math.Cos(angle);
			result._m11 = num2;
			result._m12 = num;
			result._m21 = -num;
			result._m22 = num2;
			double num3 = 1.0 - num2;
			result._offsetX = num3 * centerX + num * centerY;
			result._offsetY = num3 * centerY - num * centerX;
			result._type = 4U;
			return result;
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x000230EC File Offset: 0x000224EC
		internal static LeadMatrix CreateScalingAtPoint(double scaleX, double scaleY, double centerX, double centerY)
		{
			return new LeadMatrix
			{
				_m11 = scaleX,
				_m12 = 0.0,
				_m21 = 0.0,
				_m22 = scaleY,
				_offsetX = centerX - scaleX * centerX,
				_offsetY = centerY - scaleY * centerY,
				_type = 3U
			};
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00023154 File Offset: 0x00022554
		internal static LeadMatrix CreateScaling(double scaleX, double scaleY)
		{
			return new LeadMatrix
			{
				_m11 = scaleX,
				_m12 = 0.0,
				_m21 = 0.0,
				_m22 = scaleY,
				_offsetX = 0.0,
				_offsetY = 0.0,
				_type = 2U
			};
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000231C4 File Offset: 0x000225C4
		internal static LeadMatrix CreateSkewRadians(double skewX, double skewY)
		{
			LeadMatrix result = default(LeadMatrix);
			double m = Math.Tan(skewX);
			result._m11 = 1.0;
			result._m12 = Math.Tan(skewY);
			result._m21 = m;
			result._m22 = 1.0;
			result._offsetX = 0.0;
			result._offsetY = 0.0;
			result._type = 4U;
			return result;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00023240 File Offset: 0x00022640
		internal static LeadMatrix CreateTranslation(double offsetX, double offsetY)
		{
			return new LeadMatrix
			{
				_m11 = 1.0,
				_m12 = 0.0,
				_m21 = 0.0,
				_m22 = 1.0,
				_offsetX = offsetX,
				_offsetY = offsetY,
				_type = 1U
			};
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x000232B0 File Offset: 0x000226B0
		private static LeadMatrix b()
		{
			return new LeadMatrix
			{
				_m11 = 1.0,
				_m12 = 0.0,
				_m21 = 0.0,
				_m22 = 1.0,
				_offsetX = 0.0,
				_offsetY = 0.0,
				_type = 0U
			};
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00023330 File Offset: 0x00022730
		internal void SetMatrix(double m11, double m12, double m21, double m22, double offsetX, double offsetY, uint type)
		{
			this._m11 = m11;
			this._m12 = m12;
			this._m21 = m21;
			this._m22 = m22;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._type = type;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00023374 File Offset: 0x00022774
		private void a()
		{
			this._type = 0U;
			if (this._m21 == 0.0 && this._m12 == 0.0)
			{
				if (this._m11 != 1.0 || this._m22 != 1.0)
				{
					this._type = 2U;
				}
				if (this._offsetX != 0.0 || this._offsetY != 0.0)
				{
					this._type |= 1U;
				}
				if ((this._type & 3U) == 0U)
				{
					this._type = 0U;
				}
			}
			else
			{
				this._type = 4U;
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000235A8 File Offset: 0x000229A8
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Equals(LeadMatrix value)
		{
			uint type = this._type;
			if (((type == 0U) ? 1 : 0) == 0)
			{
				uint type2 = value._type;
				if (((type2 == 0U) ? 1 : 0) == 0)
				{
					double num;
					if (type == 0U)
					{
						num = 1.0;
					}
					else
					{
						num = this._m11;
					}
					double num2;
					if (type2 == 0U)
					{
						num2 = 1.0;
					}
					else
					{
						num2 = value._m11;
					}
					int num6;
					if (num == num2)
					{
						double num3;
						if (type == 0U)
						{
							num3 = 0.0;
						}
						else
						{
							num3 = this._m12;
						}
						double num4;
						if (type2 == 0U)
						{
							num4 = 0.0;
						}
						else
						{
							num4 = value._m12;
						}
						if (num3 == num4)
						{
							double num5;
							if (type2 == 0U)
							{
								num5 = 0.0;
							}
							else
							{
								num5 = value._m21;
							}
							if (this.M21 == num5 && this.M22 == value.M22 && this.OffsetX == value.OffsetX && this.OffsetY == value.OffsetY)
							{
								num6 = 1;
								goto IL_E7;
							}
						}
					}
					num6 = 0;
					IL_E7:
					return (byte)num6 != 0;
				}
			}
			return ((this.IsIdentity == value.IsIdentity) ? 1 : 0) != 0;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00023570 File Offset: 0x00022970
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadMatrix))
			{
				LeadMatrix value = (LeadMatrix)obj;
				return this.Equals(value);
			}
			return false;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00023420 File Offset: 0x00022820
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadMatrix matrix1, LeadMatrix matrix2)
		{
			uint type = matrix1._type;
			if (((type == 0U) ? 1 : 0) == 0)
			{
				uint type2 = matrix2._type;
				if (((type2 == 0U) ? 1 : 0) == 0)
				{
					double num;
					if (type == 0U)
					{
						num = 1.0;
					}
					else
					{
						num = matrix1._m11;
					}
					double num2;
					if (type2 == 0U)
					{
						num2 = 1.0;
					}
					else
					{
						num2 = matrix2._m11;
					}
					int num7;
					if (num == num2)
					{
						double num3;
						if (type == 0U)
						{
							num3 = 0.0;
						}
						else
						{
							num3 = matrix1._m12;
						}
						double num4;
						if (type2 == 0U)
						{
							num4 = 0.0;
						}
						else
						{
							num4 = matrix2._m12;
						}
						if (num3 == num4)
						{
							double num5;
							if (type == 0U)
							{
								num5 = 0.0;
							}
							else
							{
								num5 = matrix1._m21;
							}
							double num6;
							if (type2 == 0U)
							{
								num6 = 0.0;
							}
							else
							{
								num6 = matrix2._m21;
							}
							if (num5 == num6 && matrix1.M22 == matrix2.M22 && matrix1.OffsetX == matrix2.OffsetX && matrix1.OffsetY == matrix2.OffsetY)
							{
								num7 = 1;
								goto IL_102;
							}
						}
					}
					num7 = 0;
					IL_102:
					return (byte)num7 != 0;
				}
			}
			return ((matrix1.IsIdentity == matrix2.IsIdentity) ? 1 : 0) != 0;
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00023544 File Offset: 0x00022944
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadMatrix matrix1, LeadMatrix matrix2)
		{
			return LeadMatrix.Equals(matrix1, matrix2);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00023558 File Offset: 0x00022958
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadMatrix matrix1, LeadMatrix matrix2)
		{
			return ((!LeadMatrix.Equals(matrix1, matrix2)) ? 1 : 0) != 0;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000236B0 File Offset: 0x00022AB0
		public sealed override int GetHashCode()
		{
			uint type = this._type;
			if (((type == 0U) ? 1 : 0) != 0)
			{
				return 0;
			}
			double num;
			if (type == 0U)
			{
				num = 1.0;
			}
			else
			{
				num = this._m11;
			}
			double num2 = num;
			double num3;
			if (type == 0U)
			{
				num3 = 0.0;
			}
			else
			{
				num3 = this._m12;
			}
			double num4 = num3;
			double num5;
			if (type == 0U)
			{
				num5 = 0.0;
			}
			else
			{
				num5 = this._m21;
			}
			double num6 = num5;
			double num7;
			if (type == 0U)
			{
				num7 = 1.0;
			}
			else
			{
				num7 = this._m22;
			}
			double num8 = num7;
			double num9;
			if (type == 0U)
			{
				num9 = 0.0;
			}
			else
			{
				num9 = this._offsetX;
			}
			double num10 = num9;
			double num11;
			if (type == 0U)
			{
				num11 = 0.0;
			}
			else
			{
				num11 = this._offsetY;
			}
			double num12 = num11;
			int num13 = num12.GetHashCode() ^ num10.GetHashCode();
			int num14 = num8.GetHashCode() ^ num13;
			int num15 = num6.GetHashCode() ^ num14;
			int num16 = num4.GetHashCode() ^ num15;
			return num2.GetHashCode() ^ num16;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000237AC File Offset: 0x00022BAC
		public static LeadMatrix Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			LeadMatrix result = default(LeadMatrix);
			if (value == "Identity")
			{
				result = LeadMatrix.b;
			}
			else
			{
				LeadMatrix leadMatrix = new LeadMatrix(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(leadTokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				result = leadMatrix;
			}
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00023870 File Offset: 0x00022C70
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00023858 File Offset: 0x00022C58
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00023840 File Offset: 0x00022C40
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00023888 File Offset: 0x00022C88
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.IsIdentity)
			{
				return "Identity";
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
				"}{0}{5:",
				format,
				"}{0}{6:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				numericListSeparator,
				this._m11,
				this._m12,
				this._m21,
				this._m22,
				this._offsetX,
				this._offsetY
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x04000BBC RID: 3004
		private static int a = 0;

		// Token: 0x04000BBD RID: 3005
		private static LeadMatrix b = LeadMatrix.b();

		// Token: 0x04000BBE RID: 3006
		private static readonly string c = "Transform is not invertible";

		// Token: 0x04000BBF RID: 3007
		internal double _m11;

		// Token: 0x04000BC0 RID: 3008
		internal double _m12;

		// Token: 0x04000BC1 RID: 3009
		internal double _m21;

		// Token: 0x04000BC2 RID: 3010
		internal double _m22;

		// Token: 0x04000BC3 RID: 3011
		internal double _offsetX;

		// Token: 0x04000BC4 RID: 3012
		internal double _offsetY;

		// Token: 0x04000BC5 RID: 3013
		internal uint _type;

		// Token: 0x04000BC6 RID: 3014
		internal int _padding;
	}
}
