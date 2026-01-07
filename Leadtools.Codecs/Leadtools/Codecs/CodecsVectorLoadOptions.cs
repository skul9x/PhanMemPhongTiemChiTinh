using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x0200027A RID: 634
	public class CodecsVectorLoadOptions
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x00025BC0 File Offset: 0x00024FC0
		internal CodecsVectorLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsVectorLoadOptions()
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000258A0 File Offset: 0x00024CA0
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.ViewWidth", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1644L));
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.ViewHeight", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1648L));
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.ViewMode", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1652L));
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.BitsPerPixel", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1656L));
			bool value = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1660L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.ForceBackgroundColor", value);
			RasterColor value2 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1664L)));
			CodecsOptionsSerializer.WriteOption(dic, "Vector.Load.BackgroundColor", value2);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x000259B4 File Offset: 0x00024DB4
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1644L);
			int num = CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.ViewWidth", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1644L) = num;
			int defaultValue2 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1648L);
			int num2 = CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.ViewHeight", defaultValue2);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1648L) = num2;
			CodecsVectorViewMode defaultValue3 = (CodecsVectorViewMode)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1652L));
			CodecsVectorViewMode codecsVectorViewMode = (CodecsVectorViewMode)CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.ViewMode", (int)defaultValue3);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1652L) = (int)codecsVectorViewMode;
			int defaultValue4 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1656L);
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.BitsPerPixel", defaultValue4);
			if (num3 <= 64)
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1656L) = num3;
				bool defaultValue5 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1660L) != 0;
				bool flag = CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.ForceBackgroundColor", defaultValue5);
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1660L) = (flag ? 1 : 0);
				RasterColor defaultValue6 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1664L)));
				RasterColor rasterColor = CodecsOptionsSerializer.ReadOption(dic, "Vector.Load.BackgroundColor", defaultValue6);
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1664L) = (int)rasterColor.ColorRef;
				return;
			}
			throw new ArgumentException("BitsPerPixel must be 1 to 64.", "BitsPerPixel");
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0001C0D4 File Offset: 0x0001B4D4
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0001C100 File Offset: 0x0001B500
		public unsafe int ViewWidth
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1644L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1644L) = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0001C12C File Offset: 0x0001B52C
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0001C158 File Offset: 0x0001B558
		public unsafe int ViewHeight
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1648L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1648L) = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0001C184 File Offset: 0x0001B584
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0001C1B0 File Offset: 0x0001B5B0
		public unsafe CodecsVectorViewMode ViewMode
		{
			get
			{
				return (CodecsVectorViewMode)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1652L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1652L) = (int)value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0001C1DC File Offset: 0x0001B5DC
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0001C208 File Offset: 0x0001B608
		public unsafe int BitsPerPixel
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1656L);
			}
			set
			{
				if (value <= 64)
				{
					*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1656L) = value;
					return;
				}
				throw new ArgumentException("BitsPerPixel must be 1 to 64.", "BitsPerPixel");
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0001C24C File Offset: 0x0001B64C
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0001C280 File Offset: 0x0001B680
		public unsafe bool ForceBackgroundColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1660L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1660L) = (value ? 1 : 0);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0001C2AC File Offset: 0x0001B6AC
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0001C2DC File Offset: 0x0001B6DC
		public unsafe RasterColor BackgroundColor
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1664L)));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1664L) = (int)value.ColorRef;
			}
		}

		// Token: 0x0400089A RID: 2202
		private CodecsOptions _owner;
	}
}
