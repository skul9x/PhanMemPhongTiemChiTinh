using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x02000217 RID: 535
	public class CodecsLoadSvgOptions
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00006E98 File Offset: 0x00006298
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00006EAC File Offset: 0x000062AC
		public bool AllowPolylineText
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._allowPolylineText;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._allowPolylineText = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00006EC0 File Offset: 0x000062C0
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00006ED4 File Offset: 0x000062D4
		public bool DropShapes
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._dropShapes;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._dropShapes = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00006EE8 File Offset: 0x000062E8
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00006EFC File Offset: 0x000062FC
		public bool DropImages
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._dropImages;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._dropImages = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00006F10 File Offset: 0x00006310
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00006F24 File Offset: 0x00006324
		public bool DropText
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._dropText;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._dropText = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00006F38 File Offset: 0x00006338
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00006F4C File Offset: 0x0000634C
		public bool ForConversion
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._forConversion;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._forConversion = value;
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00006F60 File Offset: 0x00006360
		internal unsafe void ToUnmanaged(_LOADSVGOPTIONS* unmanaged)
		{
			*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = 0;
			if (this._allowPolylineText)
			{
				*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = 1;
			}
			if (this._dropShapes)
			{
				*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = (*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) | 2);
			}
			if (this._dropImages)
			{
				*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = (*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) | 4);
			}
			if (this._dropText)
			{
				*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = (*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) | 8);
			}
			if (this._forConversion)
			{
				*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) = (*(int*)(unmanaged + 4L / (long)sizeof(_LOADSVGOPTIONS)) | 16);
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00006FF0 File Offset: 0x000063F0
		public CodecsLoadSvgOptions Clone()
		{
			return new CodecsLoadSvgOptions
			{
				_allowPolylineText = this._allowPolylineText,
				_dropShapes = this._dropShapes,
				_dropImages = this._dropImages,
				_dropText = this._dropText,
				_forConversion = this._forConversion
			};
		}

		// Token: 0x0400078A RID: 1930
		private bool _allowPolylineText;

		// Token: 0x0400078B RID: 1931
		private bool _dropShapes;

		// Token: 0x0400078C RID: 1932
		private bool _dropImages;

		// Token: 0x0400078D RID: 1933
		private bool _dropText;

		// Token: 0x0400078E RID: 1934
		private bool _forConversion;
	}
}
