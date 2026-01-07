using System;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000233 RID: 563
	internal class TdsParameterSetter : SmiTypedGetterSetter
	{
		// Token: 0x060022DE RID: 8926 RVA: 0x000F1798 File Offset: 0x000F0B98
		internal TdsParameterSetter(TdsParserStateObject stateObj, SmiMetaData md)
		{
			this._target = new TdsRecordBufferSetter(stateObj, md);
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x000F17B8 File Offset: 0x000F0BB8
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x000F17C8 File Offset: 0x000F0BC8
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000F17D8 File Offset: 0x000F0BD8
		internal override SmiTypedGetterSetter GetTypedGetterSetter(SmiEventSink sink, int ordinal)
		{
			return this._target;
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000F17EC File Offset: 0x000F0BEC
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._target.EndElements(sink);
		}

		// Token: 0x0400152A RID: 5418
		private TdsRecordBufferSetter _target;
	}
}
