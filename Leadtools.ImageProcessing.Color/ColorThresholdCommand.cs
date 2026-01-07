using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000235 RID: 565
	public class ColorThresholdCommand : RasterCommand
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x00007D8C File Offset: 0x0000718C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			_COMPDATA* ptr = null;
			int result;
			try
			{
				if (this.Components == null || this.Components.Length != 3)
				{
					throw new InvalidOperationException("Components must be an array of 3 items");
				}
				_COMPDATA* p = <Module>.new[](48UL, ref <Module>.std.nothrow);
				ptr = <Module>.LT_Namespace.NewArray<struct\u0020_COMPDATA>(133, (char*)(&<Module>.??_C@_1EG@JLICJPIF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAT?$AAh?$AAr?$AAe?$AAs?$AAh?$AAo?$AAl?$AAd?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc@), p);
				for (int i = 0; i < 3; i++)
				{
					_COMPDATA* ptr2 = (long)i * 16L + ptr / sizeof(_COMPDATA);
					*(int*)(ptr2 + 8L / (long)sizeof(_COMPDATA)) = this.Components[i].MaximumRange;
					*(int*)(ptr2 + 4L / (long)sizeof(_COMPDATA)) = this.Components[i].MinimumRange;
					*(int*)(ptr2 + 12L / (long)sizeof(_COMPDATA)) = (int)this.Components[i].Flags;
					*(int*)ptr2 = 16;
				}
				result = <Module>.L_ColorThresholdBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.ColorSpace, ptr, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 156, (char*)(&<Module>.??_C@_1EG@JLICJPIF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAT?$AAh?$AAr?$AAe?$AAs?$AAh?$AAo?$AAl?$AAd?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc@));
				}
				<Module>.delete[]((void*)ptr);
			}
			return result;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00007D04 File Offset: 0x00007104
		public ColorThresholdCommand(ColorThresholdCommandType type, ColorThresholdCommandComponent[] components)
		{
			this._colorSpace = type;
			this._componentData = components;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00007CE4 File Offset: 0x000070E4
		public ColorThresholdCommand()
		{
			this._componentData = new ColorThresholdCommandComponent[3];
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00007D28 File Offset: 0x00007128
		public override string ToString()
		{
			return "Color Threshold";
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00007D3C File Offset: 0x0000713C
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00007D50 File Offset: 0x00007150
		public ColorThresholdCommandType ColorSpace
		{
			get
			{
				return this._colorSpace;
			}
			set
			{
				this._colorSpace = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00007D64 File Offset: 0x00007164
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00007D78 File Offset: 0x00007178
		public ColorThresholdCommandComponent[] Components
		{
			get
			{
				return this._componentData;
			}
			set
			{
				this._componentData = value;
			}
		}

		// Token: 0x0400056F RID: 1391
		private ColorThresholdCommandComponent[] _componentData;

		// Token: 0x04000570 RID: 1392
		private ColorThresholdCommandType _colorSpace;
	}
}
