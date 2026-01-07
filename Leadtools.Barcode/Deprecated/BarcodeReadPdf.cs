using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x02000200 RID: 512
	public class BarcodeReadPdf
	{
		// Token: 0x06000344 RID: 836 RVA: 0x00006868 File Offset: 0x00005C68
		internal unsafe BarcodeReadPdf(IntPtr value)
		{
			IntPtr intPtr = value;
			_tagBarCodeReadPDF* ptr = (_tagBarCodeReadPDF*)intPtr.ToPointer();
			this._nDirection = *(int*)(ptr + 4L / (long)sizeof(_tagBarCodeReadPDF));
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000684C File Offset: 0x00005C4C
		public BarcodeReadPdf()
		{
			this._nDirection = 0;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00006894 File Offset: 0x00005C94
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBarCodeReadPDF* ptr = (_tagBarCodeReadPDF*)value.ToPointer();
			this._nDirection = *(int*)(ptr + 4L / (long)sizeof(_tagBarCodeReadPDF));
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000068B8 File Offset: 0x00005CB8
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBarCodeReadPDF* ptr = (_tagBarCodeReadPDF*)value.ToPointer();
			*(int*)ptr = 8;
			*(int*)(ptr + 4L / (long)sizeof(_tagBarCodeReadPDF)) = this._nDirection;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00005D50 File Offset: 0x00005150
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00005D64 File Offset: 0x00005164
		public BarcodeDirectionFlags Direction
		{
			get
			{
				return (BarcodeDirectionFlags)this._nDirection;
			}
			set
			{
				this._nDirection = (int)value;
			}
		}

		// Token: 0x040005FF RID: 1535
		private int _nDirection;
	}
}
