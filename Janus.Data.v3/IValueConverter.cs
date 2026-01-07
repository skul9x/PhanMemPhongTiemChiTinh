using System;

namespace Janus.Data
{
	// Token: 0x02000064 RID: 100
	public interface IValueConverter
	{
		// Token: 0x060007A8 RID: 1960
		string FormatValue(object value);

		// Token: 0x060007A9 RID: 1961
		object ParseText(string text);
	}
}
