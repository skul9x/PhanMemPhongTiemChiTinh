using System;

namespace Aspose.Words.Reporting
{
	// Token: 0x0200064B RID: 1611
	public interface IMailMergeDataSource
	{
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003DD8 RID: 15832
		string TableName { get; }

		// Token: 0x06003DD9 RID: 15833
		bool MoveNext();

		// Token: 0x06003DDA RID: 15834
		bool GetValue(string fieldName, out object fieldValue);
	}
}
