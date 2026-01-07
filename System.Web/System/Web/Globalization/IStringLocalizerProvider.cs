using System;
using System.Globalization;

namespace System.Web.Globalization
{
	// Token: 0x02000694 RID: 1684
	public interface IStringLocalizerProvider
	{
		// Token: 0x06005126 RID: 20774
		string GetLocalizedString(CultureInfo culture, string name, params object[] arguments);
	}
}
