using System;
using System.ComponentModel;
using System.Security;
using System.Text;

namespace System
{
	// Token: 0x02000038 RID: 56
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class StringNormalizationExtensions
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00010D2B File Offset: 0x0000EF2B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsNormalized(this string value)
		{
			return value.IsNormalized(NormalizationForm.FormC);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010D34 File Offset: 0x0000EF34
		[SecurityCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsNormalized(this string value, NormalizationForm normalizationForm)
		{
			return value.IsNormalized(normalizationForm);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00010D3D File Offset: 0x0000EF3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string Normalize(this string value)
		{
			return value.Normalize(NormalizationForm.FormC);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00010D46 File Offset: 0x0000EF46
		[SecurityCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string Normalize(this string value, NormalizationForm normalizationForm)
		{
			return value.Normalize(normalizationForm);
		}
	}
}
