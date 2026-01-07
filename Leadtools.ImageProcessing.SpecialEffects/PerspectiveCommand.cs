using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000240 RID: 576
	public class PerspectiveCommand : RasterCommand
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x0000A410 File Offset: 0x00009810
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			tagPOINT* ptr = 0L;
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				tagPOINT* p = <Module>.new[](32UL, ref <Module>.std.nothrow);
				ptr = <Module>.LT_Namespace.NewArray<struct\u0020tagPOINT>(64, (char*)(&<Module>.??_C@_1EA@OKMKFECP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAe?$AAr?$AAs?$AAp?$AAe?$AAc?$AAt?$AAi?$AAv?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@), p);
				if (ptr == null)
				{
					throw new OutOfMemoryException();
				}
				LeadPoint[] cornerPoints = this._cornerPoints;
				int num4;
				if (cornerPoints == null)
				{
					num4 = 0;
				}
				else
				{
					num4 = cornerPoints.Length;
				}
				if (num4 != 4)
				{
					result = -13;
				}
				else
				{
					for (int i = 0; i < 4; i++)
					{
						tagPOINT* ptr2 = (long)i * 8L + ptr;
						*ptr2 = this._cornerPoints[i].X;
						*(ptr2 + 4L) = this._cornerPoints[i].Y;
					}
					result = <Module>.L_PerspectiveBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, num3, (uint)this.Type);
				}
			}
			finally
			{
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, ptr, 82, (char*)(&<Module>.??_C@_1EA@OKMKFECP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAe?$AAr?$AAs?$AAp?$AAe?$AAc?$AAt?$AAi?$AAv?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete[](ptr);
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0000A358 File Offset: 0x00009758
		public PerspectiveCommand(LeadPoint[] cornerPoints, RasterColor fillColor, PerspectiveCommandType type)
		{
			this._cornerPoints = cornerPoints;
			this._type = type;
			this._fillColor = fillColor;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0000A324 File Offset: 0x00009724
		public PerspectiveCommand()
		{
			this._type = PerspectiveCommandType.Color;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._cornerPoints = null;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0000A380 File Offset: 0x00009780
		public override string ToString()
		{
			return "Perspective Image";
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000A394 File Offset: 0x00009794
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000A3AC File Offset: 0x000097AC
		public RasterColor FillColor
		{
			get
			{
				return this._fillColor;
			}
			set
			{
				this._fillColor = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000A3C0 File Offset: 0x000097C0
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0000A3D4 File Offset: 0x000097D4
		public PerspectiveCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0000A3E8 File Offset: 0x000097E8
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0000A3FC File Offset: 0x000097FC
		public LeadPoint[] CornerPoints
		{
			get
			{
				return this._cornerPoints;
			}
			set
			{
				this._cornerPoints = value;
			}
		}

		// Token: 0x04000636 RID: 1590
		private PerspectiveCommandType _type;

		// Token: 0x04000637 RID: 1591
		private RasterColor _fillColor;

		// Token: 0x04000638 RID: 1592
		private LeadPoint[] _cornerPoints;
	}
}
