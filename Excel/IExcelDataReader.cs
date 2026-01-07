using System;
using System.Data;
using System.IO;

namespace Excel
{
	// Token: 0x0200003F RID: 63
	public interface IExcelDataReader : IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x06000155 RID: 341
		void Initialize(Stream fileStream);

		// Token: 0x06000156 RID: 342
		DataSet AsDataSet();

		// Token: 0x06000157 RID: 343
		DataSet AsDataSet(bool convertOADateTime);

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000158 RID: 344
		bool IsValid { get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000159 RID: 345
		string ExceptionMessage { get; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600015A RID: 346
		string Name { get; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600015B RID: 347
		int ResultsCount { get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600015C RID: 348
		// (set) Token: 0x0600015D RID: 349
		bool IsFirstRowAsColumnNames { get; set; }
	}
}
