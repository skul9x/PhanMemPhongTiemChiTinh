using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000237 RID: 567
	public class LightCommand : RasterCommand
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x00009630 File Offset: 0x00008A30
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			_LIGHTINFO* ptr = null;
			int result;
			try
			{
				if (this.Data != null && this.Data.Length > 0)
				{
					ulong num = (ulong)((long)this.Data.Length);
					_LIGHTINFO* p = <Module>.new[]((num > 419244183493398900UL) ? ulong.MaxValue : (num * 44UL), ref <Module>.std.nothrow);
					ptr = <Module>.LT_Namespace.NewArray<struct\u0020_LIGHTINFO>(231, (char*)(&<Module>.??_C@_1DE@DOJGKGNF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAi?$AAg?$AAh?$AAt?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@), p);
					for (int i = 0; i < this.Data.Length; i++)
					{
						_LIGHTINFO* ptr2 = (long)i * 44L + ptr / sizeof(_LIGHTINFO);
						*(int*)ptr2 = 44;
						LeadPoint centerPoint = this.Data[i].CenterPoint;
						*(int*)(ptr2 + 4L / (long)sizeof(_LIGHTINFO)) = centerPoint.X;
						if (this.Data[i].CenterPoint.X < 0)
						{
							return -13;
						}
						LeadPoint centerPoint2 = this.Data[i].CenterPoint;
						*(int*)(ptr2 + 8L / (long)sizeof(_LIGHTINFO)) = centerPoint2.Y;
						if (this.Data[i].CenterPoint.Y < 0)
						{
							return -13;
						}
						*(int*)(ptr2 + 12L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Width;
						*(int*)(ptr2 + 16L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Height;
						*(int*)(ptr2 + 20L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Angle;
						if (this.Data[i].Angle < -36000 || this.Data[i].Angle > 36000)
						{
							return -13;
						}
						*(int*)(ptr2 + 24L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Brightness;
						if (this.Data[i].Brightness < 0)
						{
							return -13;
						}
						*(int*)(ptr2 + 28L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Edge;
						if (this.Data[i].Edge < 0 || this.Data[i].Edge > 100)
						{
							return -13;
						}
						RasterColor fillColor = this.Data[i].FillColor;
						RasterColor fillColor2 = this.Data[i].FillColor;
						RasterColor fillColor3 = this.Data[i].FillColor;
						uint num2 = (uint)((uint)fillColor2.G << 8);
						uint num3 = (uint)((int)fillColor3.B << 16 | (int)num2);
						*(int*)(ptr2 + 32L / (long)sizeof(_LIGHTINFO)) = (int)((uint)fillColor.R | num3);
						*(int*)(ptr2 + 36L / (long)sizeof(_LIGHTINFO)) = this.Data[i].Opacity;
						if (this.Data[i].Opacity < 0)
						{
							return -13;
						}
						*(int*)(ptr2 + 40L / (long)sizeof(_LIGHTINFO)) = (int)this.Data[i].Type;
					}
				}
				else
				{
					ptr = null;
				}
				RasterColor ambientColor = this.AmbientColor;
				RasterColor ambientColor2 = this.AmbientColor;
				RasterColor ambientColor3 = this.AmbientColor;
				uint num4 = (uint)((uint)ambientColor2.G << 8);
				uint num5 = (uint)((int)ambientColor3.B << 16 | (int)num4);
				uint num6 = (uint)ambientColor.R | num5;
				int num7;
				if (this.Data != null)
				{
					num7 = this.Data.Length;
				}
				else
				{
					num7 = 0;
				}
				result = <Module>.L_LightBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, (uint)num7, (uint)this.Bright, (uint)this.Ambient, num6, 0U);
			}
			finally
			{
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 280, (char*)(&<Module>.??_C@_1DE@DOJGKGNF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAi?$AAg?$AAh?$AAt?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete[]((void*)ptr);
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00009510 File Offset: 0x00008910
		public LightCommand(LightCommandData[] data, int bright, int ambient, RasterColor ambientColor)
		{
			this._data = data;
			this._bright = bright;
			this._ambient = ambient;
			this._ambientColor = ambientColor;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000094A8 File Offset: 0x000088A8
		public LightCommand()
		{
			this._data = new LightCommandData[1];
			LightCommandData empty = LightCommandData.Empty;
			this._data[0] = empty;
			this._bright = 100;
			this._ambient = 100;
			RasterColor ambientColor = new RasterColor(255, 255, 255);
			this._ambientColor = ambientColor;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00009540 File Offset: 0x00008940
		public override string ToString()
		{
			return "Light";
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00009554 File Offset: 0x00008954
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00009568 File Offset: 0x00008968
		public LightCommandData[] Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000957C File Offset: 0x0000897C
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00009590 File Offset: 0x00008990
		public int Bright
		{
			get
			{
				return this._bright;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("Bright", value, "Must be a value greater than or equal to zero");
				}
				this._bright = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x000095C0 File Offset: 0x000089C0
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x000095D4 File Offset: 0x000089D4
		public int Ambient
		{
			get
			{
				return this._ambient;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("Bright", value, "Must be a value greater than or equal to zero");
				}
				this._ambient = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00009604 File Offset: 0x00008A04
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0000961C File Offset: 0x00008A1C
		public RasterColor AmbientColor
		{
			get
			{
				return this._ambientColor;
			}
			set
			{
				this._ambientColor = value;
			}
		}

		// Token: 0x04000601 RID: 1537
		private LightCommandData[] _data;

		// Token: 0x04000602 RID: 1538
		private int _bright;

		// Token: 0x04000603 RID: 1539
		private int _ambient;

		// Token: 0x04000604 RID: 1540
		private RasterColor _ambientColor;
	}
}
