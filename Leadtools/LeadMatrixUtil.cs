using System;

namespace Leadtools
{
	// Token: 0x02000345 RID: 837
	internal static class LeadMatrixUtil
	{
		// Token: 0x06000E3A RID: 3642 RVA: 0x00023F9C File Offset: 0x0002339C
		internal static LeadRectD TransformRect(LeadRectD rect, LeadMatrix matrix)
		{
			LeadRectD leadRectD = rect.Clone();
			LeadRectD result = leadRectD;
			if (((rect._width >= 0.0) ? 0 : 1) != 0)
			{
				return leadRectD;
			}
			uint type = matrix._type;
			if (type == 0U)
			{
				return leadRectD;
			}
			if ((type & 2U) != 0U)
			{
				double m = matrix._m11;
				result._x *= m;
				double m2 = matrix._m22;
				result._y *= m2;
				result._width *= m;
				result._height *= m2;
				double width = result._width;
				if (width < 0.0)
				{
					result._x += width;
					result._width = -result._width;
				}
				double height = result._height;
				if (height < 0.0)
				{
					result._y += height;
					result._height = -result._height;
				}
			}
			if ((type & 1U) != 0U)
			{
				result._x = matrix._offsetX + result._x;
				result._y = matrix._offsetY + result._y;
			}
			if (type == 4U)
			{
				LeadPointD leadPointD = new LeadPointD(result._x, result._y);
				LeadPointD point = leadPointD;
				LeadPointD leadPointD2 = matrix.MultiplyPoint(point);
				LeadPointD topRight = result.TopRight;
				LeadPointD leadPointD3 = matrix.MultiplyPoint(topRight);
				LeadPointD bottomRight = result.BottomRight;
				LeadPointD leadPointD4 = matrix.MultiplyPoint(bottomRight);
				LeadPointD bottomLeft = result.BottomLeft;
				LeadPointD leadPointD5 = matrix.MultiplyPoint(bottomLeft);
				double x = leadPointD5._x;
				double x2 = leadPointD4._x;
				double x3 = leadPointD3._x;
				double x4 = leadPointD2._x;
				result._x = Math.Min(Math.Min(x4, x3), Math.Min(x2, x));
				double y = leadPointD5._y;
				double y2 = leadPointD4._y;
				double y3 = leadPointD3._y;
				double y4 = leadPointD2._y;
				result._y = Math.Min(Math.Min(y4, y3), Math.Min(y2, y));
				result._width = Math.Max(Math.Max(x4, x3), Math.Max(x2, x)) - result._x;
				result._height = Math.Max(Math.Max(y4, y3), Math.Max(y2, y)) - result._y;
			}
			return result;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0002420C File Offset: 0x0002360C
		internal static LeadMatrix MultiplyMatrix(LeadMatrix matrix1, LeadMatrix matrix2)
		{
			uint type = matrix1._type;
			uint type2 = matrix2._type;
			LeadMatrix leadMatrix = matrix1.Clone();
			LeadMatrix result = leadMatrix;
			if (type2 == 0U)
			{
				return leadMatrix;
			}
			if (type == 0U)
			{
				return matrix2.Clone();
			}
			if (type2 == 1U)
			{
				result._offsetX += matrix2._offsetX;
				result._offsetY += matrix2._offsetY;
				if (type != 4U)
				{
					result._type |= 1U;
				}
				return result;
			}
			if (type != 1U)
			{
				int num = (int)(type << 4 | type2);
				if (num == 34)
				{
					result._m11 *= matrix2._m11;
					result._m22 *= matrix2._m22;
					return result;
				}
				if (num != 35)
				{
					double m;
					double m2;
					if (num != 36)
					{
						if (num == 50)
						{
							m = matrix2._m11;
							result._m11 *= m;
							m2 = matrix2._m22;
							result._m22 *= m2;
							result._offsetX *= m;
							result._offsetY *= m2;
							return result;
						}
						if (num == 51)
						{
							m = matrix2._m11;
							result._m11 *= m;
							m2 = matrix2._m22;
							result._m22 *= m2;
							result._offsetX = result._offsetX * m + matrix2._offsetX;
							result._offsetY = result._offsetY * m2 + matrix2._offsetY;
							return result;
						}
						if (num != 52 && (num < 66 || num > 68))
						{
							return leadMatrix;
						}
					}
					m2 = matrix2._m22;
					double offsetY = matrix1._offsetY;
					double m3 = matrix2._m12;
					double offsetX = matrix1._offsetX;
					double m4 = matrix2._m21;
					m = matrix2._m11;
					double m5 = matrix1._m21;
					double m6 = matrix1._m22;
					double m7 = matrix1._m12;
					double m8 = matrix1._m11;
					return LeadMatrix.Create(m7 * m4 + m8 * m, m8 * m3 + m7 * m2, m6 * m4 + m5 * m, m5 * m3 + m6 * m2, matrix2._offsetX + (m4 * offsetY + offsetX * m), matrix2._offsetY + (offsetX * m3 + offsetY * m2));
				}
				result._m11 *= matrix2._m11;
				result._m22 *= matrix2._m22;
				result._offsetX = matrix2._offsetX;
				result._offsetY = matrix2._offsetY;
				result._type = 3U;
				return result;
			}
			else
			{
				double offsetX2 = matrix1._offsetX;
				double offsetY2 = matrix1._offsetY;
				result = matrix2.Clone();
				result._offsetX = matrix2._m21 * offsetY2 + matrix2._m11 * offsetX2 + matrix2._offsetX;
				result._offsetY = matrix2._m22 * offsetY2 + matrix2._m12 * offsetX2 + matrix2._offsetY;
				if (type2 == 4U)
				{
					result._type = 4U;
					return result;
				}
				result._type = 3U;
				return result;
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00024538 File Offset: 0x00023938
		internal static LeadMatrix PrependOffset(LeadMatrix matrix, double offsetX, double offsetY)
		{
			LeadMatrix result = matrix.Clone();
			if (result._type == 0U)
			{
				result._m11 = 1.0;
				result._m12 = 0.0;
				result._m21 = 0.0;
				result._m22 = 1.0;
				result._offsetX = offsetX;
				result._offsetY = offsetY;
				result._type = 1U;
				return result;
			}
			result._offsetX = result._m11 * offsetX + result._m21 * offsetY + result._offsetX;
			result._offsetY = result._m12 * offsetX + result._m22 * offsetY + result._offsetY;
			uint type = result._type;
			if (type != 4U)
			{
				result._type = (type | 1U);
			}
			return result;
		}
	}
}
