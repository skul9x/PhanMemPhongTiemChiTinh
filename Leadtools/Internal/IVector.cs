using System;

namespace Leadtools.Internal
{
	// Token: 0x02000310 RID: 784
	internal interface IVector
	{
		// Token: 0x06000D5E RID: 3422
		unsafe int L_VecFree(_VECTORHANDLE* pVector);

		// Token: 0x06000D5F RID: 3423
		unsafe int L_VecConvertFromEMF(HDC__* hDC, _VECTORHANDLE* pVector, HENHMETAFILE__* hEMF);

		// Token: 0x06000D60 RID: 3424
		IntPtr Get_L_VecEvent();
	}
}
