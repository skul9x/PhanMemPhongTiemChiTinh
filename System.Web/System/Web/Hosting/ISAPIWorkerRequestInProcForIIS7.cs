using System;
using System.Web.Management;

namespace System.Web.Hosting
{
	// Token: 0x020007CB RID: 1995
	internal class ISAPIWorkerRequestInProcForIIS7 : ISAPIWorkerRequestInProcForIIS6
	{
		// Token: 0x06005FC2 RID: 24514 RVA: 0x0014A4CE File Offset: 0x001486CE
		internal ISAPIWorkerRequestInProcForIIS7(IntPtr ecb) : base(ecb)
		{
			this._trySkipIisCustomErrors = true;
		}

		// Token: 0x17001B72 RID: 7026
		// (get) Token: 0x06005FC3 RID: 24515 RVA: 0x0014A4DE File Offset: 0x001486DE
		// (set) Token: 0x06005FC4 RID: 24516 RVA: 0x0014A4E6 File Offset: 0x001486E6
		internal override bool TrySkipIisCustomErrors
		{
			get
			{
				return this._trySkipIisCustomErrors;
			}
			set
			{
				this._trySkipIisCustomErrors = value;
			}
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x0014A4F0 File Offset: 0x001486F0
		internal override void RaiseTraceEvent(IntegratedTraceType traceType, string eventData)
		{
			if (IntPtr.Zero != this._ecb)
			{
				int flag = (traceType < IntegratedTraceType.DiagCritical) ? 4 : 2;
				if (EtwTrace.IsTraceEnabled(EtwTrace.InferVerbosity(traceType), flag))
				{
					string eventData2 = string.IsNullOrEmpty(eventData) ? string.Empty : eventData;
					UnsafeNativeMethods.EcbEmitSimpleTrace(this._ecb, (int)traceType, eventData2);
				}
			}
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x0014A548 File Offset: 0x00148748
		internal override void RaiseTraceEvent(WebBaseEvent webEvent)
		{
			if (IntPtr.Zero != this._ecb && EtwTrace.IsTraceEnabled(webEvent.InferEtwTraceVerbosity(), 1))
			{
				int webEventType;
				int fieldCount;
				string[] fieldNames;
				int[] fieldTypes;
				string[] fieldData;
				webEvent.DeconstructWebEvent(out webEventType, out fieldCount, out fieldNames, out fieldTypes, out fieldData);
				UnsafeNativeMethods.EcbEmitWebEventTrace(this._ecb, webEventType, fieldCount, fieldNames, fieldTypes, fieldData);
			}
		}
	}
}
